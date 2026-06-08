using NSubstitute;
using PnMaterials.Client.Services.Api;
using PnMaterials.Client.ViewModels;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Tests;

public class PurchaseRequestCardViewModelTests
{
    private readonly IPurchaseRequestApiClient _apiClient = Substitute.For<IPurchaseRequestApiClient>();

    private PurchaseRequestCardViewModel CreateViewModel() => new(_apiClient);

    private static PurchaseRequestDto MakeDto(string status = "Created") => new()
    {
        Number = "5000000001",
        CreatedAt = new DateTime(2026, 1, 15, 10, 30, 0),
        DeliveryDate = DateTime.Today.AddMonths(1),
        Status = status,
        Items = new List<PurchaseRequestItemDto>
        {
            new() { MaterialCode = "10000001", MaterialName = "Кабель ВВГнг 3x2.5", Unit = "Meter", Quantity = 100, Note = "Тест" }
        }
    };

    // --- Подпись контекстной кнопки ---

    [Fact]
    public async Task ForwardButtonLabel_StatusCreated_НаправитьВЗакупку()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Created")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        Assert.Equal("Направить в закупку", vm.ForwardButtonLabel);
    }

    [Fact]
    public async Task ForwardButtonLabel_StatusInProgress_Закуплено()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("InProgress")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        Assert.Equal("Закуплено", vm.ForwardButtonLabel);
    }

    // --- Набор доступных действий для каждого статуса ---

    [Fact]
    public async Task AvailableActions_Created_ForwardAndDelete()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Created")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        Assert.True(vm.IsForwardAvailable);
        Assert.True(vm.IsDeleteAvailable);
        Assert.False(vm.IsReturnToWorkAvailable);
        Assert.False(vm.IsRestoreAvailable);
    }

    [Fact]
    public async Task AvailableActions_InProgress_ForwardAndDelete()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("InProgress")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        Assert.True(vm.IsForwardAvailable);
        Assert.True(vm.IsDeleteAvailable);
        Assert.False(vm.IsReturnToWorkAvailable);
        Assert.False(vm.IsRestoreAvailable);
    }

    [Fact]
    public async Task AvailableActions_Purchased_ReturnToWorkAndDelete()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Purchased")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        Assert.False(vm.IsForwardAvailable);
        Assert.True(vm.IsDeleteAvailable);
        Assert.True(vm.IsReturnToWorkAvailable);
        Assert.False(vm.IsRestoreAvailable);
    }

    [Fact]
    public async Task AvailableActions_Deleted_RestoreOnly()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Deleted")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        Assert.False(vm.IsForwardAvailable);
        Assert.False(vm.IsDeleteAvailable);
        Assert.False(vm.IsReturnToWorkAvailable);
        Assert.True(vm.IsRestoreAvailable);
    }

    // --- Выполнение допустимого перехода вызывает API и обновляет ViewModel ---

    [Fact]
    public async Task ForwardCommand_Created_CallsChangeStatusToInProgress_AndUpdatesViewModel()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Created")));
        _apiClient.ChangeStatusAsync("5000000001", Arg.Any<ChangeStatusDto>()).Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("InProgress")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        await vm.ForwardCommand.ExecuteAsync();

        await _apiClient.Received(1).ChangeStatusAsync(
            "5000000001", Arg.Is<ChangeStatusDto>(d => d.Status == "InProgress"));
        Assert.Equal("InProgress", vm.Status);
        // После перехода подпись кнопки обновилась
        Assert.Equal("Закуплено", vm.ForwardButtonLabel);
    }

    [Fact]
    public async Task ForwardCommand_InProgress_CallsChangeStatusToPurchased()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("InProgress")));
        _apiClient.ChangeStatusAsync("5000000001", Arg.Any<ChangeStatusDto>()).Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Purchased")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        await vm.ForwardCommand.ExecuteAsync();

        await _apiClient.Received(1).ChangeStatusAsync(
            "5000000001", Arg.Is<ChangeStatusDto>(d => d.Status == "Purchased"));
        Assert.Equal("Purchased", vm.Status);
        // Кнопка «вперёд» более недоступна
        Assert.False(vm.IsForwardAvailable);
    }

    [Fact]
    public async Task DeleteCommand_CallsChangeStatusToDeleted()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Created")));
        _apiClient.ChangeStatusAsync("5000000001", Arg.Any<ChangeStatusDto>()).Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Deleted")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        await vm.DeleteStatusCommand.ExecuteAsync();

        await _apiClient.Received(1).ChangeStatusAsync(
            "5000000001", Arg.Is<ChangeStatusDto>(d => d.Status == "Deleted"));
        Assert.Equal("Deleted", vm.Status);
        // После удаления доступно только восстановление
        Assert.False(vm.IsDeleteAvailable);
        Assert.True(vm.IsRestoreAvailable);
    }

    [Fact]
    public async Task RestoreCommand_Deleted_CallsChangeStatusToCreated()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Deleted")));
        _apiClient.ChangeStatusAsync("5000000001", Arg.Any<ChangeStatusDto>()).Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Created")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        await vm.RestoreCommand.ExecuteAsync();

        await _apiClient.Received(1).ChangeStatusAsync(
            "5000000001", Arg.Is<ChangeStatusDto>(d => d.Status == "Created"));
        Assert.Equal("Created", vm.Status);
    }

    // --- Недопустимый переход: действие в UI недоступно ---

    [Fact]
    public async Task ForwardCommand_Purchased_CannotExecute()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Purchased")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        Assert.False(vm.ForwardCommand.CanExecute(null));
    }

    [Fact]
    public async Task DeleteCommand_Deleted_CannotExecute()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Deleted")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        Assert.False(vm.DeleteStatusCommand.CanExecute(null));
    }

    // --- Загрузка данных ---

    [Fact]
    public async Task Initialize_LoadsFieldsFromDto()
    {
        var dto = MakeDto("Created");
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(dto));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        Assert.Equal("5000000001", vm.Number);
        Assert.Equal(dto.DeliveryDate, vm.DeliveryDate);
        Assert.Equal("Created", vm.Status);
        Assert.Equal("СЗДН — Создана, но не передана в отдел снабжения", vm.StatusDisplay);
        Assert.Single(vm.Items);
        Assert.Contains("5000000001", vm.Title);
    }

    // --- Валидация даты поставки ---

    [Fact]
    public async Task Save_PastDeliveryDate_ShowsError_AndStaysInEditMode()
    {
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(MakeDto("Created")));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        await vm.ToggleEditModeCommand.ExecuteAsync();
        vm.DeliveryDate = DateTime.Today.AddDays(-1);

        await vm.SaveCommand.ExecuteAsync();

        Assert.True(vm.IsEditing);
        Assert.Equal("Дата поставки не может быть в прошлом", vm.DeliveryDateError);
        Assert.True(vm.HasDeliveryDateError);
    }

    // --- Создание заявки из карточки материала (F3) ---

    [Fact]
    public async Task InitializeNewWithMaterial_PreFillsFirstEditableItem()
    {
        var vm = CreateViewModel();
        await vm.InitializeNewWithMaterialAsync("10000001", "Кабель ВВГнг 3x2.5", "Meter");

        Assert.True(vm.IsNew);
        Assert.True(vm.IsEditing);
        Assert.Single(vm.EditableItems);

        var item = vm.EditableItems[0];
        Assert.Equal("10000001", item.MaterialCode);
        Assert.Equal("Кабель ВВГнг 3x2.5", item.MaterialName);
        Assert.Equal("Meter", item.Unit);
        Assert.Equal(0m, item.Quantity);
        Assert.Null(item.Note);
    }

    [Fact]
    public async Task Save_ValidDeliveryDate_CallsUpdateAndExitsEditMode()
    {
        var dto = MakeDto("Created");
        _apiClient.GetByNumberAsync("5000000001").Returns(
            Result<PurchaseRequestDto>.Success(dto));

        var newDate = DateTime.Today.AddMonths(2);
        var updatedDto = new PurchaseRequestDto
        {
            Number = "5000000001",
            CreatedAt = dto.CreatedAt,
            DeliveryDate = newDate,
            Status = "Created",
            Items = dto.Items,
        };
        _apiClient.UpdateAsync("5000000001", Arg.Any<UpdatePurchaseRequestDto>()).Returns(
            Result<PurchaseRequestDto>.Success(updatedDto));

        var vm = CreateViewModel();
        await vm.InitializeAsync("5000000001");

        await vm.ToggleEditModeCommand.ExecuteAsync();
        vm.DeliveryDate = newDate;

        await vm.SaveCommand.ExecuteAsync();

        Assert.False(vm.IsEditing);
        Assert.Null(vm.DeliveryDateError);
        Assert.Equal(newDate, vm.DeliveryDate);
        await _apiClient.Received(1).UpdateAsync("5000000001", Arg.Any<UpdatePurchaseRequestDto>());
    }
}
