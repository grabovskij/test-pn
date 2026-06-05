using System.Text.Json;
using PnMaterials.Contracts;

namespace PnMaterials.WebApi.Tests;

public class ApiResponseTests
{
    [Fact]
    public void Ok_SetsSuccessTrueAndData()
    {
        var response = ApiResponse<string>.Ok("test-data");

        Assert.True(response.Success);
        Assert.Equal("test-data", response.Data);
        Assert.Null(response.Error);
    }

    [Fact]
    public void Fail_SetsSuccessFalseAndError()
    {
        var error = new ApiError
        {
            Code = ErrorCodes.NotFound,
            Message = "Сущность не найдена"
        };

        var response = ApiResponse<string>.Fail(error);

        Assert.False(response.Success);
        Assert.Null(response.Data);
        Assert.NotNull(response.Error);
        Assert.Equal(ErrorCodes.NotFound, response.Error.Code);
        Assert.Equal("Сущность не найдена", response.Error.Message);
        Assert.Null(response.Error.ValidationErrors);
    }

    [Fact]
    public void Fail_ValidationError_SerializesToExpectedJson()
    {
        var error = new ApiError
        {
            Code = ErrorCodes.ValidationError,
            Message = "Наименование группы обязательно",
            ValidationErrors =
            [
                new ValidationFailure
                {
                    Field = "name",
                    Message = "Наименование группы обязательно"
                }
            ]
        };

        var response = ApiResponse<object>.Fail(error);

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never
        };

        var json = JsonSerializer.Serialize(response, options);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        // Верхний уровень
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, root.GetProperty("data").ValueKind);

        // error
        var errorEl = root.GetProperty("error");
        Assert.Equal("validation_error", errorEl.GetProperty("code").GetString());
        Assert.Equal("Наименование группы обязательно", errorEl.GetProperty("message").GetString());

        // validationErrors
        var validationErrors = errorEl.GetProperty("validationErrors");
        Assert.Equal(JsonValueKind.Array, validationErrors.ValueKind);
        Assert.Equal(1, validationErrors.GetArrayLength());

        var firstError = validationErrors[0];
        Assert.Equal("name", firstError.GetProperty("field").GetString());
        Assert.Equal("Наименование группы обязательно", firstError.GetProperty("message").GetString());
    }
}
