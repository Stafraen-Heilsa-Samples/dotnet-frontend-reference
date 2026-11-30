# HTMX Patterns

HTMX for all dynamic content updates. No client-side JavaScript frameworks.

## Basic Pattern
```razor
<form hx-put="ViewUser"
      hx-page-handler="OnPutUpdateUserAsync"
      hx-target="this"
      hx-swap="outerHTML">
</form>
```

## Strongly Typed Targets
Use source-generated `HxTargets` class, never hardcoded CSS selectors:
```razor
hx-target="@HxTargets.Patient.Registration.RemoveImplantList.RemoveImplantsTableTbodyId"
```
Requires `directorate.health.library.asprclsourcegenerators` and `EmitCompilerGeneratedFiles` in csproj.

## Page References
Use `nameof()` for all HTMX attributes referencing typed objects:
```razor
hx-page="@nameof(Index)"
asp-page="@nameof(Registration)"
```

## Out-of-Band Swaps
Prefer OOB swaps over JavaScript handlers for multi-area updates:
```razor
<div id="registration-form-area" hx-swap-oob="innerHTML"></div>
```
Never use `hx-on::after-request` JavaScript to manually clear elements.

## Antiforgery
```csharp
app.MapHtmxAntiforgeryScript();
```

## Auth Redirect
`HtmxAuthenticationMiddleware` handles 302 re-auth requests for HTMX.

## Rules
- Never use React, Vue, Angular, or other client-side frameworks
- Use `HxTargets` for target IDs
- Use `nameof()` for page references
- Use `hx-swap-oob` for multi-area updates, not JavaScript
- Always include antiforgery tokens for POST/PATCH
