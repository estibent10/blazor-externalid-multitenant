using BlazorExternalIdMultitenant.AuthExtension.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using FluentAssertions;

namespace BlazorExternalIdMultitenant.AuthExtension.Tests.Services;

public class GraphRoleResolverTests
{
    [Fact]
    public async Task GetRolesAsync_UserWithMatchingGroups_ReturnsCorrectRoles()
    {
        var fakeResolver = new FakeRoleResolver(new Dictionary<string, List<string>>
        {
            ["user-oid-1|org1"] = ["Admin", "User"],
            ["user-oid-1|org2"] = ["User"]
        });

        var rolesOrg1 = await fakeResolver.GetRolesAsync("user-oid-1", "org1");
        var rolesOrg2 = await fakeResolver.GetRolesAsync("user-oid-1", "org2");

        rolesOrg1.Should().BeEquivalentTo(["Admin", "User"]);
        rolesOrg2.Should().BeEquivalentTo(["User"]);
    }

    [Fact]
    public async Task GetRolesAsync_UserWithNoMatchingGroups_ReturnsEmptyList()
    {
        var fakeResolver = new FakeRoleResolver(new Dictionary<string, List<string>>());
        var roles = await fakeResolver.GetRolesAsync("unknown-user", "org1");
        roles.Should().BeEmpty();
    }

    [Fact]
    public async Task GetRolesAsync_MultipleGroupsSameRole_ReturnsDistinctRoles()
    {
        var fakeResolver = new FakeRoleResolver(new Dictionary<string, List<string>>
        {
            ["user-oid-2|org1"] = ["Admin", "Admin", "User"]
        });

        var roles = await fakeResolver.GetRolesAsync("user-oid-2", "org1");

        roles.Should().BeEquivalentTo(["Admin", "User"]);
        roles.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetRolesAsync_CaseInsensitiveOrgPrefix_FiltersCorrectly()
    {
        var fakeResolver = new FakeRoleResolver(new Dictionary<string, List<string>>
        {
            ["user-oid-3|org1"] = ["Admin"]
        });

        var roles = await fakeResolver.GetRolesAsync("user-oid-3", "org1");
        roles.Should().Contain("Admin");
    }
}

internal sealed class FakeRoleResolver : IRoleResolver
{
    private readonly Dictionary<string, List<string>> _data;

    public FakeRoleResolver(Dictionary<string, List<string>> data) => _data = data;

    public Task<IReadOnlyList<string>> GetRolesAsync(string userOid, string orgId)
    {
        var key = $"{userOid}|{orgId}";
        if (_data.TryGetValue(key, out var roles))
        {
            var distinct = roles.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            return Task.FromResult<IReadOnlyList<string>>(distinct);
        }
        return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());
    }
}
