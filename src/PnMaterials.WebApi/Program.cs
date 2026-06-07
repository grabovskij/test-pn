using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication;
using PnMaterials.Domain.Repositories;
using PnMaterials.Domain.Services;
using PnMaterials.Infrastructure;
using PnMaterials.Infrastructure.Repositories;
using PnMaterials.WebApi.Authorization;
using Microsoft.EntityFrameworkCore;
using PnMaterials.Infrastructure.Data;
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

if (builder.Configuration.GetValue<bool>("UseEfCore"))
{
    builder.Services.AddEfCoreInfrastructure(
        builder.Configuration.GetConnectionString("PnMaterials")!);
}
else
{
    builder.Services.AddSingleton<IMaterialCodeGenerator, SequentialMaterialCodeGenerator>();
    builder.Services.AddSingleton<IRequestNumberGenerator, SequentialRequestNumberGenerator>();
    builder.Services.AddSingleton<IMaterialGroupRepository, InMemoryMaterialGroupRepository>();
    builder.Services.AddSingleton<IMaterialRepository, InMemoryMaterialRepository>();
    builder.Services.AddSingleton<IPurchaseRequestRepository, InMemoryPurchaseRequestRepository>();
}

// Аутентификация: временная dev-заглушка, пропускающая все запросы.
// TODO: Заменить DevBypassAuthHandler на реальную схему (например, JWT Bearer):
//   builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//       .AddJwtBearer(options => { /* настройки токена */ });
// После замены удалить DevBypassAuthHandler.
builder.Services.AddAuthentication(DevBypassAuthHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, DevBypassAuthHandler>(DevBypassAuthHandler.SchemeName, null);

// Авторизация: регистрация политик с привязкой к claim'ам.
// Каждая политика требует наличия соответствующего claim'а у пользователя.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(PolicyNames.Policies.MaterialsRead, policy =>
        policy.RequireClaim(PolicyNames.Claims.MaterialsRead));
    options.AddPolicy(PolicyNames.Policies.MaterialsWrite, policy =>
        policy.RequireClaim(PolicyNames.Claims.MaterialsWrite));
    options.AddPolicy(PolicyNames.Policies.RequestsRead, policy =>
        policy.RequireClaim(PolicyNames.Claims.RequestsRead));
    options.AddPolicy(PolicyNames.Policies.RequestsWrite, policy =>
        policy.RequireClaim(PolicyNames.Claims.RequestsWrite));
    options.AddPolicy(PolicyNames.Policies.RequestsChangeStatus, policy =>
        policy.RequireClaim(PolicyNames.Claims.RequestsChangeStatus));
});

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Автоматическое применение миграций при старте в Development-окружении.
    // GetService (не GetRequiredService): не падает в режиме in-memory, когда DbContext не зарегистрирован.
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetService<PnMaterialsDbContext>();
    db?.Database.Migrate();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();

// TODO: При подключении реальной аутентификации UseAuthentication/UseAuthorization
// будут вызваны автоматически фреймворком (.NET 10+), либо можно вызвать явно:
//   app.UseAuthentication();
//   app.UseAuthorization();
// Сейчас используется DevBypassAuthHandler — эндпоинты открыты для всех.

app.MapControllers();

app.Run();

// Точка входа для WebApplicationFactory в тестах
public partial class Program;
