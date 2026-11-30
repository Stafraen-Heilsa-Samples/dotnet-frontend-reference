# Security

## Authentication
- All pages require authentication by default via fallback policy
- Use `[AllowAnonymous]` only for genuinely public pages
- Multi-auth: Island.is OIDC, SAGA tokens, cookies, API keys

## Logging
- Never log PII: NationalId, full name, address
- Never log secrets: passwords, tokens, JWTs, session identifiers
- PII in non-production logs permitted but must be noted

## Configuration
- All config in `appsettings.json`, never hardcoded
- Must support `appsettings.override.json` from Vault
- CORS configurable via appsettings.json, never hardcoded, no localhost values
- No secrets in config files committed to source control

## Code
- Never use `dynamic[]` or untyped arrays; use strongly typed DTOs
- Explicit formatting for locale-sensitive types: DateTime, numbers, currency
- No dead code branches or unreachable code
- Resilient communication with backend APIs

## Extension Methods
- Do not apply specialized extensions to base types (string, int, long)
- Restrict extension scope to specific types

## Awareness
- OWASP Top 10 2025
- CWE Top 25 Most Dangerous Software Weaknesses
