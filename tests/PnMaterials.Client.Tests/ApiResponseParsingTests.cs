using System.Text.Json;
using System.Text.Json.Serialization;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Tests;

/// <summary>
/// Тесты разбора ApiResponse из JSON — воспроизводят логику клиентского ApiClientBase.
/// JsonSerializerOptions совпадают с настройками клиента (camelCase, enum как строка).
/// </summary>
public class ApiResponseParsingTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        PropertyNameCaseInsensitive = true
    };

    [Fact]
    public void SuccessResponse_ParsedCorrectly_DataIsSet()
    {
        // Arrange: JSON как его вернёт сервер при успешном запросе группы
        const string json = """
        {
            "success": true,
            "data": {
                "id": "a1b2c3d4-0000-0000-0000-000000000001",
                "name": "Крепёж",
                "description": "Болты, гайки, шайбы"
            },
            "error": null
        }
        """;

        // Act
        var response = JsonSerializer.Deserialize<ApiResponse<MaterialGroupDto>>(json, JsonOptions);

        // Assert
        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.Null(response.Error);
        Assert.NotNull(response.Data);
        Assert.Equal("Крепёж", response.Data.Name);
        Assert.Equal("Болты, гайки, шайбы", response.Data.Description);
        Assert.Equal(Guid.Parse("a1b2c3d4-0000-0000-0000-000000000001"), response.Data.Id);
    }

    [Fact]
    public void ErrorResponse_ValidationError_ParsedWithValidationErrors()
    {
        // Arrange: JSON ошибки валидации, как его вернёт middleware
        const string json = """
        {
            "success": false,
            "data": null,
            "error": {
                "code": "validation_error",
                "message": "Наименование группы обязательно",
                "validationErrors": [
                    { "field": "name", "message": "Наименование группы обязательно" }
                ]
            }
        }
        """;

        // Act
        var response = JsonSerializer.Deserialize<ApiResponse<MaterialGroupDto>>(json, JsonOptions);

        // Assert
        Assert.NotNull(response);
        Assert.False(response.Success);
        Assert.Null(response.Data);
        Assert.NotNull(response.Error);
        Assert.Equal(ErrorCodes.ValidationError, response.Error.Code);
        Assert.Equal("Наименование группы обязательно", response.Error.Message);
        Assert.NotNull(response.Error.ValidationErrors);
        Assert.Single(response.Error.ValidationErrors);
        Assert.Equal("name", response.Error.ValidationErrors[0].Field);
        Assert.Equal("Наименование группы обязательно", response.Error.ValidationErrors[0].Message);
    }

    [Fact]
    public void ErrorResponse_NotFound_ParsedWithoutValidationErrors()
    {
        // Arrange: JSON ответа «не найдено»
        const string json = """
        {
            "success": false,
            "data": null,
            "error": {
                "code": "not_found",
                "message": "Группа материалов не найдена",
                "validationErrors": null
            }
        }
        """;

        // Act
        var response = JsonSerializer.Deserialize<ApiResponse<MaterialGroupDto>>(json, JsonOptions);

        // Assert
        Assert.NotNull(response);
        Assert.False(response.Success);
        Assert.NotNull(response.Error);
        Assert.Equal(ErrorCodes.NotFound, response.Error.Code);
        Assert.Null(response.Error.ValidationErrors);
    }

    [Fact]
    public void ErrorResponse_InvalidStatusTransition_ParsedCorrectly()
    {
        // Arrange: JSON ответа «недопустимый переход статуса»
        const string json = """
        {
            "success": false,
            "data": null,
            "error": {
                "code": "invalid_status_transition",
                "message": "Переход из Created в Purchased недопустим",
                "validationErrors": null
            }
        }
        """;

        // Act
        var response = JsonSerializer.Deserialize<ApiResponse<PurchaseRequestDto>>(json, JsonOptions);

        // Assert
        Assert.NotNull(response);
        Assert.False(response.Success);
        Assert.NotNull(response.Error);
        Assert.Equal(ErrorCodes.InvalidStatusTransition, response.Error.Code);
    }

    [Fact]
    public void SuccessResponse_List_ParsedCorrectly()
    {
        // Arrange: JSON списка групп
        const string json = """
        {
            "success": true,
            "data": [
                { "id": "a1b2c3d4-0000-0000-0000-000000000001", "name": "Крепёж", "description": "Болты" },
                { "id": "a1b2c3d4-0000-0000-0000-000000000002", "name": "Кабель", "description": "Провода" }
            ],
            "error": null
        }
        """;

        // Act
        var response = JsonSerializer.Deserialize<ApiResponse<IReadOnlyList<MaterialGroupDto>>>(json, JsonOptions);

        // Assert
        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.Equal(2, response.Data.Count);
        Assert.Equal("Крепёж", response.Data[0].Name);
        Assert.Equal("Кабель", response.Data[1].Name);
    }

    [Fact]
    public void ErrorResponse_InternalError_NoStackTraceInBody()
    {
        // Arrange: JSON внутренней ошибки сервера (без stacktrace)
        const string json = """
        {
            "success": false,
            "data": null,
            "error": {
                "code": "internal_error",
                "message": "Внутренняя ошибка сервера",
                "validationErrors": null
            }
        }
        """;

        // Act
        var response = JsonSerializer.Deserialize<ApiResponse<object>>(json, JsonOptions);

        // Assert
        Assert.NotNull(response);
        Assert.False(response.Success);
        Assert.NotNull(response.Error);
        Assert.Equal(ErrorCodes.InternalError, response.Error.Code);
        Assert.DoesNotContain("StackTrace", response.Error.Message);
        Assert.DoesNotContain("Exception", response.Error.Message);
    }
}
