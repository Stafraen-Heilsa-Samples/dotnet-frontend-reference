# Pages - UI Layer (Razor Class Libraries)

This folder contains the UI layer of the application, implemented as Razor Class Libraries (RCLs). Each RCL represents a functional area of the application and contains Razor Pages, partial views, view models, and static assets. This modular approach enables clear separation of UI concerns and promotes reusability across projects.

## Place in Onion Architecture

The Pages layer sits at the outer ring of the Onion Architecture, alongside the Clients layer. It is part of the presentation layer and is responsible for:

- Rendering HTML views using Razor syntax
- Handling HTTP requests via Razor Page handlers
- Managing view models and UI state
- Providing dynamic content updates via HTMX
- Organizing UI components by functional area using ASP.NET Core Areas

## Relationship to Other Layers

The Pages layer has the following relationships:

- **Core** - Uses providers (ISessionProvider, IAuthenticatedUserProvider) for session and user context
- **Managers** - Calls Manager interfaces to perform business operations
- **Clients** - Referenced by the main web client project to include RCL content
- **DependencyInjection** - Contains ServiceRegistry for registering Page-related services

The Pages layer should not depend on Repositories directly. All data operations should go through the Managers layer.

## Internal Libraries Used in This Layer

| Package                                           | Description                                                                                                                        |
|---------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------|
| Directorate.Health.Library.AspRclExtensions       | Helpers for HTMX and RCL/Razor implementations including tag helpers and extension methods for dynamic content updates             |
| Directorate.Health.Library.AspRlc.Localization    | Support for localization resources when using Razor Class Libraries and Areas, enabling multi-language UI                          |
| directorate.health.library.landlaeknirui          | UI component library specification for Landlæknir providing standardized buttons, forms, tables, and layout components             |
| directorate.health.library.asprclsourcegenerators | Custom ASP.NET source generators for C# Razor Class Libraries that generate boilerplate code                                       |
| *.Contracts                                       | Public API contracts (DTOs) for the backend service (published Contract assembly), providing type-safe request and response models |

## Structure

The Pages folder is organized by functional area, with each area implemented as a separate Razor Class Library:

```
Pages/
├── PagesShared/
│   ├── PagesShared.csproj              # Shared components project
│   ├── Areas/
│   │   └── Shared/
│   │       └── Pages/
│   │           ├── _Layout.cshtml      # Master layout template
│   │           ├── _Sidebar.cshtml     # Navigation sidebar
│   │           └── _Header.cshtml      # Page header
│   ├── Enums/
│   │   └── ModelAction.cs              # View/Create/Edit mode enum
│   └── wwwroot/                        # Shared static assets
├── AuthorizationPages/
│   ├── AuthorizationPages.csproj       # Authorization area project
│   ├── ServiceRegistry.cs              # DI registration
│   ├── Areas/
│   │   └── Authorization/
│   │       └── Pages/
│   │           ├── Index.cshtml        # Area landing page
│   │           ├── Users.cshtml        # Users list page
│   │           ├── ViewUser.cshtml     # User detail/edit page
│   │           ├── Roles.cshtml        # Roles list page
│   │           └── Shared/             # Area-specific partials
│   │               ├── _UsersList.cshtml
│   │               ├── _EditUser.cshtml
│   │               └── _DisplayUser.cshtml
│   ├── PageModels/                     # View models
│   │   └── Users/
│   │       └── SelectedUserModel.cs
│   └── Resources/                      # Localization resources
│       └── Areas/
│           └── Authorization/
│               └── Pages/
│                   ├── Index.is.resx   # Icelandic translations
│                   └── Users.is.resx
├── ApikeysPages/
│   └── ...                             # Similar structure for API keys
└── TokenExchangePages/
    └── ...                             # Similar structure for token exchange
```

### PagesShared Project

The PagesShared project contains components shared across all functional areas:

- **_Layout.cshtml** - Master layout with HTMX configuration, navigation, and common scripts
- **_Sidebar.cshtml** - Navigation sidebar with links to all areas
- **_Header.cshtml** - Page header with user information and logout
- **ModelAction enum** - Defines View, Create, Edit modes for partial rendering

### Functional Area Projects

Each functional area (AuthorizationPages, ApikeysPages, etc.) is a separate RCL that:

- Uses ASP.NET Core Areas for URL organization (`/Authorization/Users`, `/Apikeys/Index`)
- Contains Razor Pages with code-behind files (`.cshtml` + `.cshtml.cs`)
- Includes partial views for HTMX-driven dynamic updates
- Has its own view models in the PageModels folder
- Contains localization resources for multi-language support

### HTMX Integration

The application uses HTMX for progressive enhancement and dynamic content updates:

```razor
<!-- Edit in place: Replace form with display view on save -->
<form hx-put="ViewUser" 
      hx-page-handler="OnPutUpdateUserAsync"
      hx-target="this" 
      hx-swap="outerHTML">
    <!-- Form fields -->
</form>

<!-- Dynamic row addition: Insert before "Add" button -->
<a hx-get="ViewUser" 
   hx-page-handler="OnGetAddNewRoleToUserAsync"
   hx-vals='{"UserId": @Model.SelectedUser.Id}'
   hx-target="#users-roles-add-new"
   hx-swap="beforebegin">
    Add Role
</a>
```

### ModelAction Pattern

The ModelAction enum controls how partials render:

- **View** - Read-only display mode
- **Create** - New entity form mode
- **Edit** - Modify existing entity mode

```razor
@if (Model.Action == ModelAction.Edit)
{
    <partial name="_EditUser" model="Model" />
}
else
{
    <partial name="_DisplayUser" model="Model" />
}
```

## Do's and Don'ts

### Do's

- Organize UI by functional area using separate Razor Class Libraries
- Use HTMX for dynamic content updates instead of client-side JavaScript frameworks
- Follow the partial view pattern with _Edit* and _Display* naming conventions
- Use the ModelAction enum to control rendering mode
- Implement localization using .resx files for multi-language support
- Keep Razor Pages thin; delegate business logic to Managers
- Use the landlaeknirui component library for consistent styling
- Configure HTMX antiforgery token integration in the layout

### Don'ts

- Don't put business logic in Razor Page handlers; use Managers
- Don't call Repositories directly from Pages; go through Managers
- Don't use client-side JavaScript frameworks (React, Vue, etc.); use HTMX
- Don't hardcode text; use localization resources
- Don't create circular dependencies between RCL projects
- Don't forget to set StaticWebAssetBasePath for proper static asset serving
- Don't skip the antiforgery token configuration for HTMX requests
