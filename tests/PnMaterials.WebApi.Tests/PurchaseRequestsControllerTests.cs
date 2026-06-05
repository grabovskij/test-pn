using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.WebApi.Tests;

public class PurchaseRequestsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public PurchaseRequestsControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_WithoutItems_Returns400ValidationError()
    {
        var dto = new CreatePurchaseRequestDto
        {
            Items = []
        };

        var response = await _client.PostAsJsonAsync("/api/purchase-requests", dto, JsonOptions);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("validation_error", root.GetProperty("error").GetProperty("code").GetString());
    }

    [Fact]
    public async Task PostStatus_CreatedToInProgress_Returns200WithUpdatedStatus()
    {
        // Создаём заявку
        var createDto = new CreatePurchaseRequestDto
        {
            Items =
            [
                new CreatePurchaseRequestItemDto
                {
                    MaterialCode = "10000001",
                    MaterialName = "Труба стальная",
                    Unit = "Piece",
                    Quantity = 10
                }
            ]
        };

        var createResponse = await _client.PostAsJsonAsync("/api/purchase-requests", createDto, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<PurchaseRequestDto>>(JsonOptions);
        Assert.NotNull(created?.Data);
        var number = created.Data.Number;

        // Смена статуса СЗДН → ВРБТ
        var statusDto = new ChangeStatusDto { Status = "InProgress" };
        var statusResponse = await _client.PostAsJsonAsync($"/api/purchase-requests/{number}/status", statusDto, JsonOptions);

        Assert.Equal(HttpStatusCode.OK, statusResponse.StatusCode);

        var body = await statusResponse.Content.ReadFromJsonAsync<ApiResponse<PurchaseRequestDto>>(JsonOptions);
        Assert.NotNull(body);
        Assert.True(body.Success);
        Assert.NotNull(body.Data);
        Assert.Equal("InProgress", body.Data.Status);
    }

    [Fact]
    public async Task PostStatus_CreatedToPurchased_Returns409InvalidStatusTransition()
    {
        // Создаём заявку
        var createDto = new CreatePurchaseRequestDto
        {
            Items =
            [
                new CreatePurchaseRequestItemDto
                {
                    MaterialCode = "10000002",
                    MaterialName = "Кабель силовой",
                    Unit = "Meter",
                    Quantity = 50
                }
            ]
        };

        var createResponse = await _client.PostAsJsonAsync("/api/purchase-requests", createDto, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<PurchaseRequestDto>>(JsonOptions);
        Assert.NotNull(created?.Data);
        var number = created.Data.Number;

        // Недопустимый переход СЗДН → ВПЛН
        var statusDto = new ChangeStatusDto { Status = "Purchased" };
        var statusResponse = await _client.PostAsJsonAsync($"/api/purchase-requests/{number}/status", statusDto, JsonOptions);

        Assert.Equal(HttpStatusCode.Conflict, statusResponse.StatusCode);

        var json = await statusResponse.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("invalid_status_transition", root.GetProperty("error").GetProperty("code").GetString());
    }
}
