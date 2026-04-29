namespace BlazorExternalIdMultitenant.AuthExtension.Services;

public interface IRoleResolver
{
    Task<IReadOnlyList<string>> GetRolesAsync(string userOid, string orgId);
}
