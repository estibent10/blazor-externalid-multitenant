# Setup Guide: Blazor WebAssembly + Microsoft Entra External ID (Multi-Tenant)

## Prerequisites
- Azure subscription with Microsoft Entra External ID tenant
- .NET 8 SDK

## 1. App Registrations
1. **Client App**: Blazor WASM SPA, redirect URI `https://localhost:7000/authentication/login-callback`
2. **API App**: Expose `api://<api-client-id>/access_as_user` scope
3. **Auth Extension App**: Used for OnTokenIssuanceStart custom extension

## 2. Custom Authentication Extension
- Type: Token issuance start
- Target URL: `https://<authextension-host>/auth-ext/token-issuance`

## 3. Group Naming Convention
`{orgId}-{role}` e.g. `org1-Admin`, `org1-User`

## 4. Configuration
Set values in `appsettings.json` for each project (see comments with `<placeholders>`).

## 5. Running Locally
```bash
cd src/Api && dotnet run
cd src/AuthExtension && dotnet run
cd src/Client && dotnet run
```
