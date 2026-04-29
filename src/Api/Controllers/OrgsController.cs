using BlazorExternalIdMultitenant.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BlazorExternalIdMultitenant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrgsController : ControllerBase
{
    private readonly IOrgLookupService _orgLookupService;
    private readonly ILogger<OrgsController> _logger;

    public OrgsController(IOrgLookupService orgLookupService, ILogger<OrgsController> logger)
    {
        _orgLookupService = orgLookupService;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    [EnableRateLimiting("fixed")]
    public async Task<IActionResult> GetOrgs([FromQuery] string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Ok(Array.Empty<object>());

        _logger.LogInformation("Org lookup for email hash: {EmailHash}",
            Convert.ToBase64String(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(email.ToLowerInvariant()))));

        var orgs = await _orgLookupService.GetOrgsForEmailAsync(email);
        return Ok(orgs);
    }
}
