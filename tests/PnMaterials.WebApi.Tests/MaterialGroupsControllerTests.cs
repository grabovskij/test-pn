using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.WebApi.Tests;

public class MaterialGroupsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public MaterialGroupsControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_ValidGroup_ReturnsSuccessWithData()
    {
        var dto = new CreateMaterialGroupDto { Name = "Трубы", Description = "Трубы стальные" };

        var response = await _client.PostAsJsonAsync("/api/material-groups", dto, JsonOptions);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ApiResponse<MaterialGroupDto>>(JsonOptions);

        Assert.NotNull(body);
        Assert.True(body.Success);
        Assert.NotNull(body.Data);
        Assert.Equal("Трубы", body.Data.Name);
        Assert.Equal("Трубы стальные", body.Data.Description);
        Assert.NotEqual(Guid.Empty, body.Data.Id);
        Assert.Null(body.Error);
    }

    [Fact]
    public async Task Post_EmptyName_Returns400ValidationError()
    {
        var dto = new CreateMaterialGroupDto { Name = "", Description = "Описание" };

        var response = await _client.PostAsJsonAsync("/api/material-groups", dto, JsonOptions);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.False(root.GetProperty("success").GetBoolean());

        var error = root.GetProperty("error");
        Assert.Equal("validation_error", error.GetProperty("code").GetString());

        var validationErrors = error.GetProperty("validationErrors");
        Assert.Equal(JsonValueKind.Array, validationErrors.ValueKind);
        Assert.True(validationErrors.GetArrayLength() > 0);

        var firstError = validationErrors[0];
        Assert.Equal("name", firstError.GetProperty("field").GetString());
    }

    [Fact]
    public async Task Get_NonExistentId_Returns404NotFound()
    {
        var id = Guid.NewGuid();

        var response = await _client.GetAsync($"/api/material-groups/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("not_found", root.GetProperty("error").GetProperty("code").GetString());
    }
}
