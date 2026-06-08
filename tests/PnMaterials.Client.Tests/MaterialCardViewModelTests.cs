using NSubstitute;
using PnMaterials.Client.Services.Api;
using PnMaterials.Client.ViewModels;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Tests;

public class MaterialCardViewModelTests
{
    private readonly IMaterialApiClient _apiClient = Substitute.For<IMaterialApiClient>();
    private readonly IMaterialGroupApiClient _groupApiClient = Substitute.For<IMaterialGroupApiClient>();

    public MaterialCardViewModelTests()
    {
        // По умолчанию загрузка групп возвращает пустой список
        _groupApiClient.GetAllAsync().Returns(
            Result<IReadOnlyList<MaterialGroupDto>>.Success(Array.Empty<MaterialGroupDto>()));
    }

    private MaterialCardViewModel CreateViewModel() => new(_apiClient, _groupApiClient);

    // --- Переключение режима ---

    [Fact]
    public async Task Initialize_ExistingMaterial_StartsInViewMode()
    {
        _apiClient.GetByCodeAsync("10000001").Returns(
            Result<MaterialDto>.Success(new()
            {
                Code = "10000001", Name = "Кабель", Description = "Описание",
                Unit = "Meter", GroupId = Guid.NewGuid()
            }));

        var vm = CreateViewModel();
        await vm.InitializeAsync("10000001");

        Assert.False(vm.IsEditing);
        Assert.True(vm.IsViewMode);
    }

    [Fact]
    public async Task Initialize_NewMaterial_StartsInEditMode()
    {
        var vm = CreateViewModel();
        await vm.InitializeAsync();

        Assert.True(vm.IsEditing);
        Assert.False(vm.IsViewMode);
        Assert.True(vm.IsNew);
    }

    [Fact]
    public async Task ToggleEditMode_ChangesIsEditingFlag()
    {
        _apiClient.GetByCodeAsync("10000001").Returns(
            Result<MaterialDto>.Success(new()
            {
                Code = "10000001", Name = "Кабель", Description = "Описание",
                Unit = "Meter", GroupId = Guid.NewGuid()
            }));

        var vm = CreateViewModel();
        await vm.InitializeAsync("10000001");

        Assert.False(vm.IsEditing);

        await vm.ToggleEditModeCommand.ExecuteAsync();
        Assert.True(vm.IsEditing);

        await vm.ToggleEditModeCommand.ExecuteAsync();
        Assert.False(vm.IsEditing);
    }

    // --- Серверная ошибка валидации ---

    [Fact]
    public async Task Save_ValidationError_DisplaysPerFieldErrors_AndStaysInEditMode()
    {
        var vm = CreateViewModel();
        await vm.InitializeAsync(); // новый материал, IsEditing = true

        vm.Name = "";

        _apiClient.CreateAsync(Arg.Any<CreateMaterialDto>()).Returns(
            Result<MaterialDto>.Failure(new ApiError
            {
                Code = ErrorCodes.ValidationError,
                Message = "Ошибка валидации",
                ValidationErrors = new List<ValidationFailure>
                {
                    new() { Field = "name", Message = "Наименование обязательно" },
                    new() { Field = "description", Message = "Описание слишком длинное" },
                }
            }));

        await vm.SaveCommand.ExecuteAsync();

        Assert.True(vm.IsEditing);
        Assert.Equal("Наименование обязательно", vm.NameError);
        Assert.Equal("Описание слишком длинное", vm.DescriptionError);
        Assert.True(vm.HasNameError);
        Assert.True(vm.HasDescriptionError);
        Assert.Equal("Ошибка валидации", vm.ErrorMessage);
    }

    // --- Создание: IsNew → false, Code заполнен ---

    [Fact]
    public async Task Save_Create_Success_SetsCodeAndExitsEditMode()
    {
        var vm = CreateViewModel();
        await vm.InitializeAsync();

        Assert.True(vm.IsNew);
        Assert.Equal(string.Empty, vm.Code);

        vm.Name = "Новый материал";
        vm.Description = "Описание";

        _apiClient.CreateAsync(Arg.Any<CreateMaterialDto>()).Returns(
            Result<MaterialDto>.Success(new()
            {
                Code = "10000099",
                Name = "Новый материал",
                Description = "Описание",
                Unit = "Piece",
                GroupId = Guid.Empty,
            }));

        await vm.SaveCommand.ExecuteAsync();

        Assert.False(vm.IsEditing);
        Assert.False(vm.IsNew);
        Assert.Equal("10000099", vm.Code);
        Assert.Null(vm.ErrorMessage);
    }

    // --- Сохранение с валидными данными вызывает API и выходит из edit mode ---

    [Fact]
    public async Task Save_Update_Success_CallsUpdateAsync()
    {
        var groupId = Guid.NewGuid();
        _apiClient.GetByCodeAsync("10000001").Returns(
            Result<MaterialDto>.Success(new()
            {
                Code = "10000001", Name = "Кабель", Description = "Описание",
                Unit = "Meter", GroupId = groupId
            }));
        _apiClient.UpdateAsync("10000001", Arg.Any<UpdateMaterialDto>()).Returns(
            Result<MaterialDto>.Success(new()
            {
                Code = "10000001", Name = "Обновлённый", Description = "Новое",
                Unit = "Kilogram", GroupId = groupId
            }));

        var vm = CreateViewModel();
        await vm.InitializeAsync("10000001");

        await vm.ToggleEditModeCommand.ExecuteAsync();
        vm.Name = "Обновлённый";
        vm.Description = "Новое";

        await vm.SaveCommand.ExecuteAsync();

        await _apiClient.Received(1).UpdateAsync("10000001", Arg.Any<UpdateMaterialDto>());
        Assert.False(vm.IsEditing);
        Assert.Equal("Обновлённый", vm.Name);
    }

    // --- Загрузка данных ---

    [Fact]
    public async Task Initialize_LoadsFieldsFromDto()
    {
        var groupId = Guid.NewGuid();
        _groupApiClient.GetAllAsync().Returns(
            Result<IReadOnlyList<MaterialGroupDto>>.Success(new List<MaterialGroupDto>
            {
                new() { Id = groupId, Name = "Электротехнические", Description = "Кабели" }
            }));

        _apiClient.GetByCodeAsync("10000001").Returns(
            Result<MaterialDto>.Success(new()
            {
                Code = "10000001",
                Name = "Кабель ВВГнг",
                Description = "Силовой кабель",
                Unit = "Meter",
                GroupId = groupId,
            }));

        var vm = CreateViewModel();
        await vm.InitializeAsync("10000001");

        Assert.Equal("10000001", vm.Code);
        Assert.Equal("Кабель ВВГнг", vm.Name);
        Assert.Equal("Силовой кабель", vm.Description);
        Assert.NotNull(vm.SelectedUnit);
        Assert.Equal("Meter", vm.SelectedUnit!.Value);
        Assert.Equal("метр", vm.SelectedUnit.DisplayName);
        Assert.NotNull(vm.SelectedGroup);
        Assert.Equal(groupId, vm.SelectedGroup!.Id);
        Assert.Equal("10000001 — Кабель ВВГнг", vm.Title);
    }

    // --- «Обновить» вызывает повторную загрузку ---

    [Fact]
    public async Task Refresh_ReloadsDataFromServer()
    {
        _apiClient.GetByCodeAsync("10000001").Returns(
            Result<MaterialDto>.Success(new()
            {
                Code = "10000001", Name = "Старое", Description = "Описание",
                Unit = "Meter", GroupId = Guid.NewGuid()
            }),
            Result<MaterialDto>.Success(new()
            {
                Code = "10000001", Name = "Новое", Description = "Новое описание",
                Unit = "Kilogram", GroupId = Guid.NewGuid()
            }));

        var vm = CreateViewModel();
        await vm.InitializeAsync("10000001");

        Assert.Equal("Старое", vm.Name);

        await vm.RefreshCommand.ExecuteAsync();

        Assert.Equal("Новое", vm.Name);
        Assert.Equal("Новое описание", vm.Description);

        await _apiClient.Received(2).GetByCodeAsync("10000001");
    }
}
