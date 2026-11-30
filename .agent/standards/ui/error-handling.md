# Error Handling

Display all user-facing errors as toast notifications. Two layers: backend page handlers return 5xx with plain text, JS interceptors catch and display.

## Server-Side Exception Handling
Register HTMX-aware exception handling in Program.cs:
```csharp
builder.Services.AddHtmxAwareFluentValidationAutoValidation()
                .AddHtmxAwareExceptionHandling();
```
From `Directorate.Health.Library.AspRclExtensions`. Handles validation errors and exceptions with HTMX-compatible responses.

## Toast Functions
From `toasts.js`, loaded globally via `_Layout.cshtml`:
- `showError(message)` - Red, stays until dismissed
- `showWarning(message)` - Yellow, auto-dismisses 5s
- `showMessage(message)` - Blue info, auto-dismisses 5s

## Backend Page Handler Pattern
Catch external service failures, return 5xx with plain text:
```csharp
catch (HttpRequestException ex)
{
    logger.LogError(ex, "Service unavailable for {Operation}", operation);
    return StatusCode(StatusCodes.Status502BadGateway, "Service is currently unavailable");
}
```
- RCL projects need explicit `using Microsoft.AspNetCore.Http;` for `StatusCodes`

## HTMX Error Events
Handled by event listeners in `hx-errorhandling.js` at `Clients/{WebClient}/wwwroot/js/hx-errorhandling.js`:
- `htmx:responseError` -> `showError` with parsed response body
- `htmx:sendError` -> `showWarning` for network failure
- `htmx:swapError` -> `showWarning` for DOM swap failure
- `htmx:targetError` -> `showError` for missing target
- `htmx:timeout` -> `showWarning` for timeout

## Non-HTMX Interceptors
Global interceptors in `hx-errorhandling.js` wrap `window.fetch` and `XMLHttpRequest` to catch 5xx errors from components like `autocomplete-input` (LandlaeknirUi) that bypass HTMX. jQuery ajax is covered via XHR interception.
- HTMX requests excluded by detecting the `HX-Request` header on XHR
- 5000ms cooldown prevents toast spam from rapid requests
- HTML error pages filtered by checking if body starts with `<`

## Rules
- Return plain text error bodies from page handlers, never HTML or JSON
- Use `showError` for server errors, `showWarning` for transient/retry situations
- Use 502 for upstream failures, 503 for temporary outages
- Never swallow fetch/XHR errors silently in component callbacks
- Error text truncated to 200 characters via `truncate` helper
