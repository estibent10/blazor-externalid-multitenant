using System.Text.Json.Serialization;

namespace BlazorExternalIdMultitenant.AuthExtension.Models;

public record TokenIssuanceStartRequest(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("source")] string Source,
    [property: JsonPropertyName("data")] RequestData Data);

public record RequestData(
    [property: JsonPropertyName("@odata.type")] string OdataType,
    [property: JsonPropertyName("authenticationEventListenerId")] string AuthenticationEventListenerId,
    [property: JsonPropertyName("customAuthenticationExtensionId")] string CustomAuthenticationExtensionId,
    [property: JsonPropertyName("authenticationContext")] AuthenticationContext AuthenticationContext);

public record AuthenticationContext(
    [property: JsonPropertyName("correlationId")] string CorrelationId,
    [property: JsonPropertyName("client")] ClientInfo Client,
    [property: JsonPropertyName("protocol")] string Protocol,
    [property: JsonPropertyName("clientServicePrincipal")] ServicePrincipalInfo ClientServicePrincipal,
    [property: JsonPropertyName("resourceServicePrincipal")] ServicePrincipalInfo ResourceServicePrincipal,
    [property: JsonPropertyName("user")] UserInfo User,
    [property: JsonPropertyName("request")] RequestInfo Request);

public record ClientInfo(
    [property: JsonPropertyName("ip")] string Ip,
    [property: JsonPropertyName("locale")] string Locale,
    [property: JsonPropertyName("market")] string Market);

public record ServicePrincipalInfo(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("appId")] string AppId,
    [property: JsonPropertyName("appDisplayName")] string AppDisplayName,
    [property: JsonPropertyName("displayName")] string DisplayName);

public record UserInfo(
    [property: JsonPropertyName("companyName")] string? CompanyName,
    [property: JsonPropertyName("country")] string? Country,
    [property: JsonPropertyName("createdDateTime")] DateTimeOffset? CreatedDateTime,
    [property: JsonPropertyName("displayName")] string? DisplayName,
    [property: JsonPropertyName("givenName")] string? GivenName,
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("mail")] string? Mail,
    [property: JsonPropertyName("onPremisesSamAccountName")] string? OnPremisesSamAccountName,
    [property: JsonPropertyName("onPremisesSecurityIdentifier")] string? OnPremisesSecurityIdentifier,
    [property: JsonPropertyName("onPremisesUserPrincipalName")] string? OnPremisesUserPrincipalName,
    [property: JsonPropertyName("preferredDataLocation")] string? PreferredDataLocation,
    [property: JsonPropertyName("preferredLanguage")] string? PreferredLanguage,
    [property: JsonPropertyName("surname")] string? Surname,
    [property: JsonPropertyName("userPrincipalName")] string? UserPrincipalName,
    [property: JsonPropertyName("userType")] string? UserType);

public record RequestInfo(
    [property: JsonPropertyName("correlationId")] string? CorrelationId,
    [property: JsonPropertyName("queryParameters")] Dictionary<string, string>? QueryParameters);

public record TokenIssuanceStartResponse(
    [property: JsonPropertyName("data")] ResponseData Data);

public record ResponseData(
    [property: JsonPropertyName("@odata.type")] string OdataType,
    [property: JsonPropertyName("actions")] List<ProvideClaimsAction> Actions);

public record ProvideClaimsAction(
    [property: JsonPropertyName("@odata.type")] string OdataType,
    [property: JsonPropertyName("claims")] TokenClaims Claims);

public record TokenClaims(
    [property: JsonPropertyName("OrgId")] string OrgId,
    [property: JsonPropertyName("roles")] List<string> Roles,
    [property: JsonPropertyName("accessDenied")] bool? AccessDenied = null);
