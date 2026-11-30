# Project Structure

```
your-ui-web/
  Clients/
    YourWebClient/            # ASP.NET Core Razor app (Program.cs)
  Pages/
    PagesShared/              # Shared layouts, sidebar, header
    *Pages/                   # Feature-specific RCL areas
      Areas/{AreaName}/
        Pages/                # Razor Pages (.cshtml + .cshtml.cs)
          Shared/             # Area-specific partials
      PageModels/             # Form models (separate from Pages)
      Resources/              # Localization .resx files
  Core/
    Configuration/
    Providers/                # Session and auth user providers
  Managers/
  DataAccess/                 # HTTP client implementations
  Services/
    Validators/
  DependencyInjection/
  Tests/UnitTests/
  .kube/                      # Kubernetes Helm charts
  .github/                    # Workflows and CODEOWNERS
```

## Naming
- Solution: `your-ui-web.sln`
- Assemblies: `Digital.Health.{Domain}.{Layer}.{Project}`
- Namespaces must start with `Digital.Health.`, `Directorate.Health.`, or `Ministry.Health.`
- Areas match functional domains: Authorization, Apikeys, TokenExchange
- Partials: `_Edit*` for edit mode, `_Display*` for read-only
- PageModels folder alongside Pages folder within area structure
- Use `NationalId` for Icelandic national identifiers, never `SSN`
