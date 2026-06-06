using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace PnMaterials.WebApi.Authorization;

/// <summary>
/// Временный обработчик аутентификации для этапа разработки.
/// Автоматически аутентифицирует все запросы, выдавая все claim'ы из PolicyNames.Claims.
/// TODO: Удалить при подключении реальной аутентификации (JWT Bearer и т. д.).
/// </summary>
public sealed class DevBypassAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "DevBypass";

    public DevBypassAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new[]
        {
            new Claim(PolicyNames.Claims.MaterialsRead, "true"),
            new Claim(PolicyNames.Claims.MaterialsWrite, "true"),
            new Claim(PolicyNames.Claims.RequestsRead, "true"),
            new Claim(PolicyNames.Claims.RequestsWrite, "true"),
            new Claim(PolicyNames.Claims.RequestsChangeStatus, "true"),
        };

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
