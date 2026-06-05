using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PnMaterials.WebApi.Middleware;

namespace PnMaterials.WebApi.Tests;

public class ExceptionHandlingMiddlewareTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static HttpClient CreateClientThatThrows(Exception exception)
    {
        var builder = new HostBuilder()
            .ConfigureWebHost(webHost =>
            {
                webHost.UseTestServer();
                webHost.ConfigureServices(services =>
                {
                    services.ConfigureHttpJsonOptions(options =>
                    {
                        options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                    });
                });
                webHost.Configure(app =>
                {
                    app.UseMiddleware<ExceptionHandlingMiddleware>();
                    app.Run(_ => throw exception);
                });
            });

        var host = builder.Start();
        return host.GetTestClient();
    }

    [Fact]
    public async Task UnhandledException_Returns500InternalError_WithoutStacktrace()
    {
        var client = CreateClientThatThrows(new InvalidOperationException("секретная ошибка"));

        var response = await client.GetAsync("/test");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("internal_error", root.GetProperty("error").GetProperty("code").GetString());

        // stacktrace и оригинальное сообщение не утекают в тело
        Assert.DoesNotContain("секретная ошибка", root.GetProperty("error").GetProperty("message").GetString());
        Assert.DoesNotContain("StackTrace", json);
    }
}
