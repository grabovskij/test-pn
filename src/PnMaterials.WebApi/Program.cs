using System.Text.Json.Serialization;
using PnMaterials.Domain.Repositories;
using PnMaterials.Domain.Services;
using PnMaterials.Infrastructure.Repositories;
using PnMaterials.WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// JSON: camelCase + enum'ы как строковые имена
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(System.Text.Json.JsonNamingPolicy.CamelCase));
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(System.Text.Json.JsonNamingPolicy.CamelCase));
    });

// Генераторы кодов/номеров
builder.Services.AddSingleton<IMaterialCodeGenerator, SequentialMaterialCodeGenerator>();
builder.Services.AddSingleton<IRequestNumberGenerator, SequentialRequestNumberGenerator>();

// Репозитории (in-memory, singleton для сохранения состояния в памяти)
builder.Services.AddSingleton<IMaterialGroupRepository, InMemoryMaterialGroupRepository>();
builder.Services.AddSingleton<IMaterialRepository, InMemoryMaterialRepository>();
builder.Services.AddSingleton<IPurchaseRequestRepository, InMemoryPurchaseRequestRepository>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Точка входа для WebApplicationFactory в тестах
public partial class Program;
