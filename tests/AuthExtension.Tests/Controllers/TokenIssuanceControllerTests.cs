using BlazorExternalIdMultitenant.AuthExtension.Controllers;
using BlazorExternalIdMultitenant.AuthExtension.Models;
using BlazorExternalIdMultitenant.AuthExtension.Services;
using BlazorExternalIdMultitenant.AuthExtension.Tests.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorExternalIdMultitenant.AuthExtension.Tests.Controllers;

public class TokenIssuanceControllerTests
{
    private static TokenIssuanceStartRequest CreateRequest(string userOid, Dictionary<string, string>? queryParams = null)
    {
        return new TokenIssuanceStartRequest(
            "microsoft.graph.authenticationEventListenerCallout",
            "https://graph.microsoft.com/beta/...",
            new RequestData(
                "#microsoft.graph.onTokenIssuanceStartCalloutData",
                "listener-id",
                "extension-id",
                new AuthenticationContext(
                    "correlation-id",
                    new ClientInfo("127.0.0.1", "en", "en-US"),
                    "OIDC",
                    new ServicePrincipalInfo("sp1", "app1", "Client App", "Client"),
                    new ServicePrincipalInfo("sp2", "app2", "Resource App", "Resource"),
                    new UserInfo(null, null, null, "Test User", "Test", userOid,
                        "test@demo.com", null, null, null, null, null, "User", "test@demo.com", "Member"),
                    new RequestInfo("correlation-id", queryParams))));
    }

    [Fact]
    public async Task TokenIssuanceStart_WithOrgId_ReturnsCorrectRoles()
    {
        var resolver = new FakeRoleResolver(new Dictionary<string, List<string>>
        {
            ["user-oid-1|org1"] = ["Admin", "User"]
        });
        var controller = new TokenIssuanceController(resolver, NullLogger<TokenIssuanceController>.Instance);
        var request = CreateRequest("user-oid-1", new Dictionary<string, string> { ["OrgId"] = "org1" });

        var result = await controller.TokenIssuanceStart(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<TokenIssuanceStartResponse>().Subject;
        response.Data.Actions.Should().HaveCount(1);
        response.Data.Actions[0].Claims.Roles.Should().BeEquivalentTo(["Admin", "User"]);
        response.Data.Actions[0].Claims.OrgId.Should().Be("org1");
        response.Data.Actions[0].Claims.AccessDenied.Should().BeNull();
    }

    [Fact]
    public async Task TokenIssuanceStart_UserWithNoRoles_ReturnsAccessDenied()
    {
        var resolver = new FakeRoleResolver(new Dictionary<string, List<string>>());
        var controller = new TokenIssuanceController(resolver, NullLogger<TokenIssuanceController>.Instance);
        var request = CreateRequest("user-oid-2", new Dictionary<string, string> { ["OrgId"] = "org1" });

        var result = await controller.TokenIssuanceStart(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<TokenIssuanceStartResponse>().Subject;
        response.Data.Actions[0].Claims.Roles.Should().BeEmpty();
        response.Data.Actions[0].Claims.AccessDenied.Should().Be(true);
    }

    [Fact]
    public async Task TokenIssuanceStart_MissingOrgId_ReturnsAccessDenied()
    {
        var resolver = new FakeRoleResolver(new Dictionary<string, List<string>>
        {
            ["user-oid-3|org1"] = ["Admin"]
        });
        var controller = new TokenIssuanceController(resolver, NullLogger<TokenIssuanceController>.Instance);
        var request = CreateRequest("user-oid-3", null);

        var result = await controller.TokenIssuanceStart(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<TokenIssuanceStartResponse>().Subject;
        response.Data.Actions[0].Claims.AccessDenied.Should().Be(true);
    }

    [Fact]
    public async Task TokenIssuanceStart_ResponseHasCorrectOdataTypes()
    {
        var resolver = new FakeRoleResolver(new Dictionary<string, List<string>>
        {
            ["user-oid-4|org1"] = ["User"]
        });
        var controller = new TokenIssuanceController(resolver, NullLogger<TokenIssuanceController>.Instance);
        var request = CreateRequest("user-oid-4", new Dictionary<string, string> { ["OrgId"] = "org1" });

        var result = await controller.TokenIssuanceStart(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<TokenIssuanceStartResponse>().Subject;
        response.Data.OdataType.Should().Contain("onTokenIssuanceStartResponseData");
        response.Data.Actions[0].OdataType.Should().Contain("provideClaimsForToken");
    }
}
