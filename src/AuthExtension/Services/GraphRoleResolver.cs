using Microsoft.Extensions.Caching.Memory;
using Microsoft.Graph;
using Microsoft.Graph.Models;

namespace BlazorExternalIdMultitenant.AuthExtension.Services;

public class GraphRoleResolver : IRoleResolver
{
    private readonly GraphServiceClient _graphClient;
    private readonly IMemoryCache _cache;
    private readonly ILogger<GraphRoleResolver> _logger;
    private readonly string _separator;

    public GraphRoleResolver(
        GraphServiceClient graphClient,
        IMemoryCache cache,
        ILogger<GraphRoleResolver> logger,
        IConfiguration configuration)
    {
        _graphClient = graphClient;
        _cache = cache;
        _logger = logger;
        _separator = configuration["RoleMapping:Separator"] ?? "-";
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(string userOid, string orgId)
    {
        var cacheKey = $"{userOid}|{orgId}";

        if (_cache.TryGetValue(cacheKey, out IReadOnlyList<string>? cached) && cached is not null)
            return cached;

        var prefix = $"{orgId}{_separator}";

        try
        {
            var groups = await GetAllGroupsAsync(userOid);

            var roles = groups
                .Where(g => g.DisplayName?.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) == true)
                .Select(g => g.DisplayName![prefix.Length..])
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            _cache.Set(cacheKey, (IReadOnlyList<string>)roles, TimeSpan.FromSeconds(60));

            return roles;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resolving roles for user {UserOid} in org {OrgId}", userOid, orgId);
            throw;
        }
    }

    private async Task<List<Group>> GetAllGroupsAsync(string userOid)
    {
        var result = new List<Group>();
        var response = await _graphClient.Users[userOid]
            .TransitiveMemberOf
            .GraphGroup
            .GetAsync(req =>
            {
                req.QueryParameters.Select = ["id", "displayName"];
                req.QueryParameters.Top = 999;
            });

        var pageIterator = PageIterator<Group, GroupCollectionResponse>.CreatePageIterator(
            _graphClient,
            response!,
            group =>
            {
                result.Add(group);
                return true;
            });

        await pageIterator.IterateAsync();
        return result;
    }
}
