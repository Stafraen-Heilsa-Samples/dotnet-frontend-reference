# Razor Pages

## Razor Class Libraries
UI organized into separate RCL projects per functional area using ASP.NET Core Areas:
- `PagesShared/` - Master layout, sidebar, header
- `AuthorizationPages/` - Authorization area
- Each RCL has `Areas/{AreaName}/Pages/` with `Shared/` for partials

## Form Data Binding
Do NOT use `[BindProperty]`. Accept form data as `[FromForm]` parameters:
```csharp
public async Task<IActionResult> OnPostSave([FromForm] SaveFormModel model)
{
    // uses model.MyField
}
```

## PageModels Organization
Store form model classes in `PageModels/` alongside `Pages/`:
```
Areas/Patient/
  Pages/           # Razor pages
  PageModels/      # Form models
```

## ModelAction Pattern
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

## Handler Separation
Each form posts to its own dedicated handler. Never reuse handlers across forms.

## Boolean Checkboxes
Use Razor editor templates: `@Html.CheckBox("", Model.GetValueOrDefault())`

## Backend Contract Types
Reference the backend service's published Contracts NuGet package. Never duplicate enums, DTOs, request/response classes.

## Rules
- Never use `[BindProperty]`; use `[FromForm]` parameters
- Never use `dynamic[]` or untyped arrays; use strongly typed DTOs from Contracts
- Partial naming: `_Edit*` for edit, `_Display*` for read-only
- Each form gets its own handler method
