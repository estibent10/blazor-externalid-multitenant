# Multi-Tenant Login Flow Diagram

## Authentication Flow

```mermaid
sequenceDiagram
    participant U as User
    participant B as Blazor WASM
    participant A as Orgs API
    participant E as Entra External ID
    participant X as Auth Extension
    participant G as Microsoft Graph

    U->>B: Navigate to /login
    U->>B: Enter email
    B->>A: GET /api/orgs?email=...
    A->>B: [{id, name}, ...]
    B->>E: Redirect with orgId + login_hint
    E->>X: POST /auth-ext/token-issuance
    X->>G: GET transitiveMemberOf
    G->>X: Groups
    X->>E: {OrgId, roles}
    E->>B: JWT with claims
```

## Group Naming
`{orgId}-{role}` → e.g. `org1-Admin`
