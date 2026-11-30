# Localization

Icelandic (is) primary, English (en) secondary. Via `Directorate.Health.Library.AspRclLocalization`.

## Setup
```csharp
builder.Services.AddLocalization("is", "en");
builder.Services.AddRazorPages()
       .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
       .AddDataAnnotationsLocalization();
app.UseLocalization(app.Services);
```

## Resource Files
- Location: `Resources/Areas/{AreaName}/Pages/` within each RCL
- Naming: `{PageName}.{culture}.resx` (e.g., `Index.is.resx`)
- Designer files auto-generated with `ResXFileCodeGenerator`

## Rules
- Never hardcode user-facing text; use .resx resources
- Resource file naming must match code file that references it
- Explicit formatting for locale-sensitive types: DateTime, numbers, currency
- Always leverage built-in ASP.NET localization, never ad-hoc solutions
- Designer files are auto-generated; do not modify manually
- Localization fixes must be possible without rebuilding in production
