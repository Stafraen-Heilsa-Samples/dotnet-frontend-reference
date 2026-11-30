# UI Layer

This document covers the Razor Pages implementation, HTMX integration patterns, view models, and localization support in the Authorization UI Web application.

## Overview

The UI layer consists of three Razor Class Libraries (RCLs) that provide the user interface. These libraries are compiled separately and referenced by the main web application, enabling modular development and code reuse. This follows the standard ASP.NET Core RCL pattern ([Official Docs](https://learn.microsoft.com/aspnet/core/razor-pages/ui-class)).

The application uses HTMX for dynamic UI updates without full page reloads, providing a modern, responsive user experience while maintaining the simplicity of server-side rendering. HTMX is a JavaScript library that allows you to access modern browser features directly from HTML ([HTMX Docs](https://htmx.org/docs/)).

## Razor Class Libraries

### AuthorizationPages

The AuthorizationPages library provides UI for managing Users, Roles, Applications, and Institutions. It is located at `Pages/AuthorizationPages/` and exposes pages under the `/Authorization` area.

Key pages include:

**Users.cshtml** displays a list of all users with search and filtering capabilities. Each user row includes actions for viewing and editing.

**ViewUser.cshtml** shows detailed information about a single user, including their assigned roles, applications, and institutions. It supports both display and edit modes.

**Roles.cshtml**, **Applications.cshtml**, and **Institutions.cshtml** provide similar listing and management capabilities for their respective entities.

### ApikeysPages

The ApikeysPages library provides UI for managing API Keys, Scopes, and Settings. It is located at `Pages/ApikeysPages/` and exposes pages under the `/Apikeys` area.

Key pages include:

**ViewApikey.cshtml** shows detailed information about an API key, including its scopes and settings. It supports creating new API keys and editing existing ones.

The API key creation flow uses a triplet of Authority, Environment, and SystemName to generate unique API keys.

### PagesShared

The PagesShared library contains common layouts, UI components, and shared Razor partials. It is located at `Pages/PagesShared/` and provides:

**_Layout.cshtml** is the main layout template that includes the navigation, header, footer, and common scripts.

**_Navigation.cshtml** provides the navigation menu component.

Shared partials for common UI patterns like buttons, form fields, and validation messages.

## HTMX Integration

The application uses HTMX extensively for dynamic UI updates. HTMX allows making AJAX requests directly from HTML attributes, eliminating the need for custom JavaScript in most cases. This section provides detailed documentation for developers new to HTMX.

### What is HTMX?

HTMX is a JavaScript library that allows you to access AJAX, CSS Transitions, WebSockets, and Server Sent Events directly in HTML using attributes. Instead of writing JavaScript to make API calls and update the DOM, you declare the behavior in HTML attributes.

**Key Resources:**
- [HTMX Documentation](https://htmx.org/docs/)
- [HTMX Examples](https://htmx.org/examples/)
- [HTMX Reference](https://htmx.org/reference/)

### How HTMX Works in This Application

When a user interacts with an HTMX-enabled element:

1. HTMX intercepts the event (click, submit, etc.)
2. HTMX makes an HTTP request to the server with the `HX-Request: true` header
3. The server returns an HTML fragment (not a full page)
4. HTMX swaps the fragment into the target element

The server-side code (Razor Pages) returns partial views for HTMX requests, not full pages. This is the key difference from traditional web applications.

### Antiforgery Token Handling

HTMX requests that modify data (POST, PUT, DELETE) require antiforgery tokens to prevent CSRF attacks ([Official Docs](https://learn.microsoft.com/aspnet/core/security/anti-request-forgery)).

The application configures this automatically using `MapHtmxAntiforgeryScript()`:

```csharp
// In Program.cs
app.MapHtmxAntiforgeryScript();
```

This endpoint serves JavaScript that automatically includes the antiforgery token in all HTMX POST/PATCH/DELETE requests. The token is included in the `RequestVerificationToken` header.

**External Resource:** [HTMX and Anti-Forgery Tokens](https://github.com/khalidabuhakmeh/Htmx.Net#htmx-and-anti-forgery-tokens)

### HtmxAuthenticationMiddleware (Critical for Auth)

The `HtmxAuthenticationMiddleware` from `Directorate.Health.Library.AspRclExtensions` is critical for proper authentication handling with HTMX.

**The Problem:** When a user's session expires during an HTMX partial request, ASP.NET returns a 302 redirect to Island.is. HTMX would normally follow this redirect and swap the Island.is login page HTML into the partial element, breaking the UI.

**The Solution:** The middleware intercepts 302 redirects on HTMX requests and converts them to 204 responses with an `HX-Redirect` header:

```csharp
// From Library.AspRclExtensions/Middleware/HtmxAuthenticationMiddleware.cs
if (context.Response.StatusCode == 302)
{
    var redirectUrl = context.Response.Headers.Location;
    context.Response.StatusCode = (int)HttpStatusCode.NoContent;
    context.Response.Headers.Append("HX-Redirect", redirectUrl);
}
```

HTMX sees the `HX-Redirect` header and triggers a full page navigation instead of a partial swap.

**External Resource:** [HTMX HX-Redirect Header](https://htmx.org/headers/hx-redirect/)

### HtmxCompatibleExceptionHandler (Error Handling)

The `HtmxCompatibleExceptionHandler` from `Directorate.Health.Library.AspRclExtensions` ensures errors are returned in a format HTMX can handle.

**The Problem:** For normal requests, ASP.NET returns error pages. For HTMX requests, we need JSON or HTML fragments that can be displayed inline.

**The Solution:** The handler detects HTMX requests and returns JSON error responses:

```csharp
// From Library.AspRclExtensions/ExceptionHandlers/HtmxCompatibleExceptionHandler.cs
if (isHxRequest)
{
    httpContext.Response.ContentType = "application/json; charset=utf-8";
    httpContext.Response.StatusCode = statusCode;
    await httpContext.Response.WriteAsJsonAsync(new { Message = errorMessage });
    return true;
}
```

### Common HTMX Patterns

**Loading Partials** ([hx-get docs](https://htmx.org/attributes/hx-get/)): Use `hx-get` to load partial views into a target element.

```html
<button hx-get="/Authorization/ViewUser?handler=EditPartial&id=123"
        hx-target="#user-details"
        hx-swap="innerHTML">
    Edit
</button>
```

**Form Submission** ([hx-post docs](https://htmx.org/attributes/hx-post/)): Use `hx-post` to submit forms and update the UI with the response.

```html
<form hx-post="/Authorization/ViewUser?handler=Save"
      hx-target="#user-details"
      hx-swap="innerHTML">
    <!-- form fields -->
    <button type="submit">Save</button>
</form>
```

**Dynamic Row Addition** ([hx-swap docs](https://htmx.org/attributes/hx-swap/)): Use `hx-get` with `hx-swap="beforebegin"` to add new rows to a list.

```html
<button hx-get="/Authorization/ViewUser?handler=AddRoleRow"
        hx-target="beforebegin"
        hx-swap="beforebegin">
    Add Role
</button>
```

### HTMX Request Detection in Server Code

Server-side code can detect HTMX requests by checking for the `HX-Request` header:

```csharp
var isHtmxRequest = Request.Headers.TryGetValue("HX-Request", out var hxValue) 
                    && hxValue.ToString().Equals("true", StringComparison.OrdinalIgnoreCase);
```

This is useful for returning different responses for HTMX vs. full page requests.

## View Models

View models bundle entity data with dropdown options and UI state information. They are located in the `PageModels` folder of each RCL.

### SelectedUserModel

The `SelectedUserModel` is used for user management pages. It contains:

- `User` - The user entity being viewed or edited
- `ModelAction` - Enum indicating the current operation (View, Create, Edit)
- `AllRoles` - SelectList of available roles for dropdown
- `AllApplications` - SelectList of available applications for dropdown
- `AllInstitutions` - SelectList of available institutions for dropdown

### ViewApikeyModel

The `ViewApikeyModel` is used for API key management. It contains:

- `Apikey` - The API key entity being viewed or edited
- `NewApikeyValues` - Model for creating new API keys (Authority, Environment, SystemName)
- `ModelAction` - Enum indicating the current operation
- `AllScopes` - SelectList of available scopes for dropdown
- `AllSettings` - SelectList of available settings for dropdown

### ModelAction Enum

The `ModelAction` enum indicates the current UI operation:

- `View` - Read-only display mode
- `Create` - Creating a new entity
- `Edit` - Modifying an existing entity

This enum drives conditional logic in page handlers and view rendering, determining which partials to display and which actions are available.

## Display and Edit Partials

Each entity type has separate partials for display and edit modes. This pattern enables seamless transitions between viewing and editing data using HTMX.

### Display Partials

Display partials (e.g., `_DisplayUser.cshtml`) show entity data in read-only format with an Edit button that loads the edit partial.

```html
<div id="user-details">
    <h2>@Model.User.FullName</h2>
    <p>Email: @Model.User.Email</p>
    <!-- other fields -->
    <button hx-get="/Authorization/ViewUser?handler=EditPartial&id=@Model.User.Id"
            hx-target="#user-details">
        Edit
    </button>
</div>
```

### Edit Partials

Edit partials (e.g., `_EditUser.cshtml`) show entity data in editable form fields with Save and Cancel buttons.

```html
<form hx-post="/Authorization/ViewUser?handler=Save"
      hx-target="#user-details">
    <input asp-for="User.FullName" />
    <input asp-for="User.Email" />
    <!-- other fields -->
    <button type="submit">Save</button>
    <button hx-get="/Authorization/ViewUser?handler=DisplayPartial&id=@Model.User.Id"
            hx-target="#user-details">
        Cancel
    </button>
</form>
```

## Dynamic Row Addition Pattern

The application uses a consistent pattern for adding related entities like roles, scopes, and settings to a parent entity.

1. An "Add..." button uses `hx-get` to fetch a partial view with a populated dropdown
2. The `hx-target="beforebegin"` attribute inserts the new row above the button
3. Form submission collects all rows into `IEnumerable<T>` parameters

```html
<div id="roles-container">
    @foreach (var role in Model.User.Roles)
    {
        <partial name="_RoleRow" model="role" />
    }
    <button hx-get="/Authorization/ViewUser?handler=AddRoleRow"
            hx-target="beforebegin"
            hx-swap="beforebegin">
        Add Role
    </button>
</div>
```

## Localization

The application supports multiple languages using .NET's built-in localization infrastructure.

### Resource Files

Localization strings are stored in `.resx` files following the naming pattern `PageName.{culture}.resx`:

- `Pages.Users.is.resx` - Icelandic translations
- `Pages.Users.en.resx` - English translations

Auto-generated `.Designer.cs` files provide strongly-typed access to localized strings.

### Using Localization in Views

Inject `IViewLocalizer` into Razor views to access localized strings:

```csharp
@inject IViewLocalizer Localizer

<h1>@Localizer["PageTitle"]</h1>
<label>@Localizer["EmailLabel"]</label>
```

### Culture Selection

The `CookieRequestCultureProvider` persists the user's language selection in a cookie named `.AspNetCore.Culture`. The cookie expires after one year.

Language selection is typically handled in the Index page:

```csharp
public IActionResult OnPostSetLanguage(string culture)
{
    Response.Cookies.Append(
        CookieRequestCultureProvider.DefaultCookieName,
        CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
        new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
    );
    return RedirectToPage();
}
```

### Supported Languages

The application is configured to support Icelandic (`is`) and English (`en`):

```csharp
builder.Services.AddLocalization("is", "en");
```

## Page Handler Patterns

Razor Pages use handler methods to respond to HTTP requests. The application follows consistent patterns for handlers.

### GET Handlers

GET handlers load data and return the page or a partial:

```csharp
public async Task<IActionResult> OnGetAsync(int id)
{
    var user = await _userManager.GetUserAsync(id);
    Model = new SelectedUserModel
    {
        User = user,
        ModelAction = ModelAction.View,
        AllRoles = await GetRolesSelectList(),
        AllApplications = await GetApplicationsSelectList(),
        AllInstitutions = await GetInstitutionsSelectList()
    };
    return Page();
}
```

### POST Handlers

POST handlers validate input, perform operations, and return appropriate responses:

```csharp
public async Task<IActionResult> OnPostSaveAsync()
{
    if (!ModelState.IsValid)
    {
        return Partial("_EditUser", Model);
    }
    
    await _userManager.UpdateUserAsync(Model.User);
    Model.ModelAction = ModelAction.View;
    return Partial("_DisplayUser", Model);
}
```

### Partial Handlers

Handlers that return partials for HTMX requests:

```csharp
public async Task<IActionResult> OnGetEditPartialAsync(int id)
{
    var user = await _userManager.GetUserAsync(id);
    Model = new SelectedUserModel
    {
        User = user,
        ModelAction = ModelAction.Edit,
        // ... populate dropdowns
    };
    return Partial("_EditUser", Model);
}
```

## Static Assets

Static assets are served from the `wwwroot` folder in each RCL. The main application configures static asset serving:

```csharp
builder.WebHost.UseWebRoot("wwwroot");
builder.WebHost.UseStaticWebAssets();
```

### CSS View Transitions

The application uses CSS view transitions for smooth UI updates. These are defined in `wwwroot/css/view-transitions.css` and provide animations when HTMX swaps content.

## Tag Helpers

The application uses ASP.NET Core Tag Helpers and HTMX Tag Helpers for cleaner Razor markup.

### ASP.NET Core Tag Helpers

Standard tag helpers like `asp-for`, `asp-action`, and `asp-validation-for` are used throughout:

```html
<input asp-for="User.Email" class="form-control" />
<span asp-validation-for="User.Email" class="text-danger"></span>
```

### HTMX Tag Helpers

The `Htmx.TagHelpers` package provides tag helpers for HTMX attributes, though the application primarily uses raw HTMX attributes for clarity.
