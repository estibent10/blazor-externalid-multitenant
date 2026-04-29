using BlazorExternalIdMultitenant.AuthExtension.Models;
using BlazorExternalIdMultitenant.AuthExtension.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlazorExternalIdMultitenant.AuthExtension.Controllers;

[ApiController]
[Route("auth-ext")]
[Authorize]
public class TokenIssuanceController : ControllerBase
{
    private readonly IRoleResolver _roleResolver;
    private readonly ILogger<TokenIssuanceController> _logger;

    private const string ResponseOdataType = "microsoft.graph.onTokenIssuanceStartResponseData";
    private const string ActionOdataType = "microsoft.graph.tokenIssuanceStart.provideClaimsForToken";

    public TokenIssuanceController(IRoleResolver roleResolver, ILogger<TokenIssuanceController> logger)
    {
        _roleResolver = roleResolver;
        _logger = logger;
    }

    [HttpPost("token-issuance")]
    public async Task<IActionResult> TokenIssuanceStart([FromBody] TokenIssuanceStartRequest request)
    {
        var userOid = request.Data.AuthenticationContext.User.Id;
        var queryParams = request.Data.AuthenticationContext.Request.QueryParameters
                          ?? new Dictionary<string, string>();

        queryParams.TryGetValue("OrgId", out var orgId);

        _logger.LogInformation("Token issuance start for user {UserOid}, org {OrgId}", userOid, orgId);

        if (string.IsNullOrWhiteSpace(orgId))
        {
            _logger.LogWarning("OrgId not present in query parameters for user {UserOid}", userOid);
            return BuildResponse(orgId ?? string.Empty, [], accessDenied: true);
        }

        var roles = await _roleResolver.GetRolesAsync(userOid, orgId);
        var accessDenied = roles.Count == 0;

        return BuildResponse(orgId, roles.ToList(), accessDenied);
    }

    private IActionResult BuildResponse(string orgId, List<string> roles, bool accessDenied)
    {
        var claims = new TokenClaims(orgId, roles, accessDenied ? true : null);

        var response = new TokenIssuanceStartResponse(
            new ResponseData(
                $"#microsoft.graph.{ResponseOdataType}",
                [new ProvideClaimsAction($"#{ActionOdataType}", claims)]));

        return Ok(response);
    }
}
