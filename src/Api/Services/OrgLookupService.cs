using BlazorExternalIdMultitenant.Api.Models;

namespace BlazorExternalIdMultitenant.Api.Services;

public class OrgLookupService : IOrgLookupService
{
    private static readonly Dictionary<string, List<OrgDto>> _orgsByEmail =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["user1@demo.com"] = [new("org1", "Organización 1"), new("org2", "Organización 2")],
            ["user2@demo.com"] = [new("org1", "Organización 1")],
            ["user3@demo.com"] = [new("org2", "Organización 2")],
        };

    public Task<IEnumerable<OrgDto>> GetOrgsForEmailAsync(string email)
    {
        if (_orgsByEmail.TryGetValue(email, out var orgs))
            return Task.FromResult<IEnumerable<OrgDto>>(orgs);

        return Task.FromResult<IEnumerable<OrgDto>>([]);
    }
}
