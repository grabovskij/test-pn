using NSubstitute;
using PnMaterials.Client.Services.Api;
using PnMaterials.Client.ViewModels;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Tests;

public class MaterialGroupCardViewModelTests
{
    private readonly IMaterialGroupApiClient _apiClient = Substitute.For<IMaterialGroupApiClient>();

    private MaterialGroupCardViewModel CreateViewModel() => new(_apiClient);

    // --- Переключение режима ---

    [Fact]
    public async Task Initialize_ExistingGroup_StartsInViewMode()
    {
        var groupId = Guid.NewGuid();
        _apiClient.GetByIdAsync(groupId).Returns(
            Result<MaterialGroupDto>.Success(new() { Id = groupId, Name = "Тест", Description = "Описание" }));

        var vm = CreateViewModel();
        await vm.InitializeAsync(groupId);

        Assert.False(vm.IsEditing);
        Assert.True(vm.IsViewMode);
    }

    [Fact]
    public async Task Initialize_NewGroup_StartsInEditMode()
    {
        var vm = CreateViewModel();
        await vm.InitializeAsync();

        Assert.True(vm.IsEditing);
        Assert.False(vm.IsViewMode);
    }

    [Fact]
    public async Task ToggleEditMode_ChangesIsEditingFlag()
    {
        var groupId = Guid.NewGuid();
        _apiClient.GetByIdAsync(groupId).Returns(
            Result<MaterialGroupDto>.Success(new() { Id = groupId, Name = "Тест", Description = "Описание" }));

        var vm = CreateViewModel();
        await vm.InitializeAsync(groupId);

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
        await vm.InitializeAsync(); // новая группа, IsEditing = true

        vm.Name = "";
        vm.Description = "";

        _apiClient.CreateAsync(Arg.Any<CreateMaterialGroupDto>()).Returns(
            Result<MaterialGroupDto>.Failure(new ApiError
            {
                Code = ErrorCodes.ValidationError,
                Message = "Ошибка валидации",
                ValidationErrors = new List<ValidationFailure>
                {
                    new() { Field = "name", Message = "Наименование группы обязательно" },
                    new() { Field = "description", Message = "Описание группы обязательно" },
                }
            }));

        await vm.SaveCommand.ExecuteAsync();

        // Режим редактирования не закрыт
        Assert.True(vm.IsEditing);

        // Ошибки по полям отображены
        Assert.Equal("Наименование группы обязательно", vm.NameError);
        Assert.Equal("Описание группы обязательно", vm.DescriptionError);
        Assert.True(vm.HasNameError);
        Assert.True(vm.HasDescriptionError);

        // Общее сообщение об ошибке
        Assert.Equal("Ошибка валидации", vm.ErrorMessage);
    }

    [Fact]
    public async Task Save_Success_ClearsErrors_AndExitsEditMode()
    {
        var vm = CreateViewModel();
        await vm.InitializeAsync(); // новая группа

        vm.Name = "Новая группа";
        vm.Description = "Описание группы";

        var createdId = Guid.NewGuid();
        _apiClient.CreateAsync(Arg.Any<CreateMaterialGroupDto>()).Returns(
            Result<MaterialGroupDto>.Success(new()
            {
                Id = createdId,
                Name = "Новая группа",
                Description = "Описание группы"
            }));

        await vm.SaveCommand.ExecuteAsync();

        Assert.False(vm.IsEditing);
        Assert.Null(vm.NameError);
        Assert.Null(vm.DescriptionError);
        Assert.Null(vm.ErrorMessage);
    }

    // --- «Обновить» вызывает повторную загрузку ---

    [Fact]
    public async Task Refresh_ReloadsDataFromServer()
    {
        var groupId = Guid.NewGuid();

        _apiClient.GetByIdAsync(groupId).Returns(
            Result<MaterialGroupDto>.Success(new() { Id = groupId, Name = "Старое", Description = "Старое описание" }),
            Result<MaterialGroupDto>.Success(new() { Id = groupId, Name = "Новое", Description = "Новое описание" }));

        var vm = CreateViewModel();
        await vm.InitializeAsync(groupId);

        Assert.Equal("Старое", vm.Name);

        await vm.RefreshCommand.ExecuteAsync();

        Assert.Equal("Новое", vm.Name);
        Assert.Equal("Новое описание", vm.Description);

        // GetByIdAsync вызван дважды: InitializeAsync + RefreshCommand
        await _apiClient.Received(2).GetByIdAsync(groupId);
    }

    // --- Загрузка данных ---

    [Fact]
    public async Task Initialize_LoadsFieldsFromDto()
    {
        var groupId = Guid.NewGuid();
        _apiClient.GetByIdAsync(groupId).Returns(
            Result<MaterialGroupDto>.Success(new()
            {
                Id = groupId,
                Name = "Электротехнические",
                Description = "Кабели и провода"
            }));

        var vm = CreateViewModel();
        await vm.InitializeAsync(groupId);

        Assert.Equal("Электротехнические", vm.Name);
        Assert.Equal("Кабели и провода", vm.Description);
        Assert.Equal("Электротехнические", vm.Title);
    }

    // --- Обновление существующей группы ---

    [Fact]
    public async Task Save_ExistingGroup_CallsUpdateAsync()
    {
        var groupId = Guid.NewGuid();
        _apiClient.GetByIdAsync(groupId).Returns(
            Result<MaterialGroupDto>.Success(new() { Id = groupId, Name = "Тест", Description = "Описание" }));
        _apiClient.UpdateAsync(groupId, Arg.Any<UpdateMaterialGroupDto>()).Returns(
            Result<MaterialGroupDto>.Success(new() { Id = groupId, Name = "Обновлённое", Description = "Новое" }));

        var vm = CreateViewModel();
        await vm.InitializeAsync(groupId);

        await vm.ToggleEditModeCommand.ExecuteAsync();
        vm.Name = "Обновлённое";
        vm.Description = "Новое";

        await vm.SaveCommand.ExecuteAsync();

        await _apiClient.Received(1).UpdateAsync(groupId, Arg.Any<UpdateMaterialGroupDto>());
        Assert.False(vm.IsEditing);
        Assert.Equal("Обновлённое", vm.Name);
    }
}
