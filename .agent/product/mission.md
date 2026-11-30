# Mission

Template repository for .NET frontend web applications at the Directorate of Health in Iceland. Standardized starting point with Onion Architecture, ASP.NET Core Razor Pages, and HTMX.

## Purpose
- Consistent architecture and UI patterns across all frontend applications
- Ready-to-use authentication, localization, and HTMX integration
- Rapid bootstrapping of new web applications with Island.is authentication

## Key Principles
- Onion Architecture with strict inward dependency flow
- HTMX for dynamic content, no client-side JavaScript frameworks
- Razor Class Libraries for modular UI by functional area
- Island.is national identity provider for authentication
- Server-side rendering with progressive enhancement
- Backend API contracts consumed via published NuGet packages, never duplicated

## Reference Implementations
- Stafraen-Heilsa/template-repo-dotnet-frontend - canonical template
- An internal production web UI (not public) - production reference for HTMX, RCL patterns
- Stafraen-Heilsa/authorization-ui-web - production reference for auth UI
