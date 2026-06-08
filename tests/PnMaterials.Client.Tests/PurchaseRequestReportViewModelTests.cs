using NSubstitute;
using PnMaterials.Client.Services.Api;
using PnMaterials.Client.ViewModels;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Tests;

public class PurchaseRequestReportViewModelTests
{
    private readonly IPurchaseRequestApiClient _apiClient = Substitute.For<IPurchaseRequestApiClient>();

    private PurchaseRequestReportViewModel CreateViewModel() => new(_apiClient);

    [Fact]
    public async Task Search_WithResults_PopulatesResultsCollection()
    {
        var rows = new List<PurchaseRequestReportRowDto>
        {
            new() { Number = "5000000001", DeliveryDate = new DateTime(2026, 7, 1), Status = "Created" },
            new() { Number = "5000000002", DeliveryDate = new DateTime(2026, 8, 1), Status = "InProgress" },
        };

        _apiClient.GetReportAsync(Arg.Any<PurchaseRequestFilterDto>())
            .Returns(Result<IReadOnlyList<PurchaseRequestReportRowDto>>.Success(rows));

        var vm = CreateViewModel();
        await vm.SearchCommand.ExecuteAsync();

        Assert.Equal(2, vm.Results.Count);
        Assert.Equal("5000000001", vm.Results[0].Number);
        Assert.Equal("5000000002", vm.Results[1].Number);
        Assert.False(vm.ShowNoResults);
    }

    [Fact]
    public async Task Search_NoResults_ShowsNoResultsMessage()
    {
        _apiClient.GetReportAsync(Arg.Any<PurchaseRequestFilterDto>())
            .Returns(Result<IReadOnlyList<PurchaseRequestReportRowDto>>.Success(
                Array.Empty<PurchaseRequestReportRowDto>()));

        var vm = CreateViewModel();
        await vm.SearchCommand.ExecuteAsync();

        Assert.Empty(vm.Results);
        Assert.True(vm.ShowNoResults);
        Assert.True(vm.HasSearched);
    }

    [Fact]
    public async Task Search_ApiError_ShowsErrorMessage()
    {
        _apiClient.GetReportAsync(Arg.Any<PurchaseRequestFilterDto>())
            .Returns(Result<IReadOnlyList<PurchaseRequestReportRowDto>>.Failure(
                new ApiError { Code = ErrorCodes.InternalError, Message = "Ошибка сервера" }));

        var vm = CreateViewModel();
        await vm.SearchCommand.ExecuteAsync();

        Assert.True(vm.HasError);
        Assert.Equal("Ошибка сервера", vm.ErrorMessage);
        Assert.False(vm.ShowNoResults);
    }

    [Fact]
    public async Task Search_PassesFilterToApi()
    {
        _apiClient.GetReportAsync(Arg.Any<PurchaseRequestFilterDto>())
            .Returns(Result<IReadOnlyList<PurchaseRequestReportRowDto>>.Success(
                Array.Empty<PurchaseRequestReportRowDto>()));

        var vm = CreateViewModel();
        vm.NumbersText = "5000000001, 5000000002";
        vm.MaterialCodesText = "10000001";
        vm.MaterialNamePattern = "Кабель*";
        vm.SelectedStatusIndex = 2; // InProgress
        vm.IsStatusNotEqual = true;

        await vm.SearchCommand.ExecuteAsync();

        await _apiClient.Received(1).GetReportAsync(Arg.Is<PurchaseRequestFilterDto>(f =>
            f.Numbers != null && f.Numbers.Count == 2 &&
            f.MaterialCodes != null && f.MaterialCodes.Count == 1 &&
            f.MaterialNamePattern == "Кабель*" &&
            f.Status == "InProgress" &&
            f.StatusNotEqual == true));
    }

    [Fact]
    public async Task Search_DisplaysStatusAbbreviation()
    {
        var rows = new List<PurchaseRequestReportRowDto>
        {
            new() { Number = "5000000001", DeliveryDate = new DateTime(2026, 7, 1), Status = "Created" },
        };

        _apiClient.GetReportAsync(Arg.Any<PurchaseRequestFilterDto>())
            .Returns(Result<IReadOnlyList<PurchaseRequestReportRowDto>>.Success(rows));

        var vm = CreateViewModel();
        await vm.SearchCommand.ExecuteAsync();

        Assert.Equal("СЗДН", vm.Results[0].StatusDisplay);
        Assert.Equal("01.07.2026", vm.Results[0].DeliveryDateDisplay);
    }
}
