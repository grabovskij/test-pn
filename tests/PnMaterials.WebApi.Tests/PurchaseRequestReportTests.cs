using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.WebApi.Tests;

public class PurchaseRequestReportTests : IClassFixture<InMemoryWebApplicationFactory>
{
    private readonly HttpClient _client;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public PurchaseRequestReportTests(InMemoryWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> CreateRequest(string materialCode, string materialName, string unit = "Piece")
    {
        var dto = new CreatePurchaseRequestDto
        {
            Items =
            [
                new CreatePurchaseRequestItemDto
                {
                    MaterialCode = materialCode,
                    MaterialName = materialName,
                    Unit = unit,
                    Quantity = 10
                }
            ]
        };

        var response = await _client.PostAsJsonAsync("/api/purchase-requests", dto, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ApiResponse<PurchaseRequestDto>>(JsonOptions);
        return body!.Data!.Number;
    }

    private async Task ChangeStatus(string number, string status)
    {
        var dto = new ChangeStatusDto { Status = status };
        var response = await _client.PostAsJsonAsync($"/api/purchase-requests/{number}/status", dto, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Report_EmptyFilter_ReturnsAllRequests()
    {
        var number = await CreateRequest("10000010", "Провод");

        var filter = new PurchaseRequestFilterDto();
        var response = await _client.PostAsJsonAsync("/api/purchase-requests/report", filter, JsonOptions);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ApiResponse<IReadOnlyList<PurchaseRequestReportRowDto>>>(JsonOptions);
        Assert.NotNull(body);
        Assert.True(body.Success);
        Assert.NotNull(body.Data);
        Assert.Contains(body.Data, r => r.Number == number);
    }

    [Fact]
    public async Task Report_FilterByNumber_ReturnsOnlyMatching()
    {
        var number1 = await CreateRequest("10000011", "Кабель А");
        var number2 = await CreateRequest("10000012", "Кабель Б");

        var filter = new PurchaseRequestFilterDto
        {
            Numbers = new[] { number1 }
        };

        var response = await _client.PostAsJsonAsync("/api/purchase-requests/report", filter, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ApiResponse<IReadOnlyList<PurchaseRequestReportRowDto>>>(JsonOptions);
        Assert.NotNull(body?.Data);
        Assert.Contains(body.Data, r => r.Number == number1);
        Assert.DoesNotContain(body.Data, r => r.Number == number2);
    }

    [Fact]
    public async Task Report_FilterByStatus_ReturnsOnlyMatching()
    {
        var number1 = await CreateRequest("10000013", "Деталь 1");
        var number2 = await CreateRequest("10000014", "Деталь 2");
        await ChangeStatus(number2, "InProgress");

        var filter = new PurchaseRequestFilterDto
        {
            Numbers = new[] { number1, number2 },
            Status = "InProgress"
        };

        var response = await _client.PostAsJsonAsync("/api/purchase-requests/report", filter, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ApiResponse<IReadOnlyList<PurchaseRequestReportRowDto>>>(JsonOptions);
        Assert.NotNull(body?.Data);
        Assert.DoesNotContain(body.Data, r => r.Number == number1);
        Assert.Contains(body.Data, r => r.Number == number2);
    }

    [Fact]
    public async Task Report_FilterByStatusNotEqual_ExcludesStatus()
    {
        var number1 = await CreateRequest("10000015", "Элемент 1");
        var number2 = await CreateRequest("10000016", "Элемент 2");
        await ChangeStatus(number2, "InProgress");

        var filter = new PurchaseRequestFilterDto
        {
            Numbers = new[] { number1, number2 },
            Status = "Created",
            StatusNotEqual = true
        };

        var response = await _client.PostAsJsonAsync("/api/purchase-requests/report", filter, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ApiResponse<IReadOnlyList<PurchaseRequestReportRowDto>>>(JsonOptions);
        Assert.NotNull(body?.Data);
        Assert.DoesNotContain(body.Data, r => r.Number == number1);
        Assert.Contains(body.Data, r => r.Number == number2);
    }

    [Fact]
    public async Task Report_FilterByMaterialNameWildcard_ReturnsMatching()
    {
        var number1 = await CreateRequest("10000017", "Кабель ВВГнг 3x2.5");
        var number2 = await CreateRequest("10000018", "Задвижка Ду50");

        var filter = new PurchaseRequestFilterDto
        {
            Numbers = new[] { number1, number2 },
            MaterialNamePattern = "*ВВГнг*"
        };

        var response = await _client.PostAsJsonAsync("/api/purchase-requests/report", filter, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ApiResponse<IReadOnlyList<PurchaseRequestReportRowDto>>>(JsonOptions);
        Assert.NotNull(body?.Data);
        Assert.Contains(body.Data, r => r.Number == number1);
        Assert.DoesNotContain(body.Data, r => r.Number == number2);
    }
}
