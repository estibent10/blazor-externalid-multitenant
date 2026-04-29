using BlazorExternalIdMultitenant.Api.Models;

namespace BlazorExternalIdMultitenant.Api.Services;

public interface IOrgLookupService
{
    Task<IEnumerable<OrgDto>> GetOrgsForEmailAsync(string email);
}
