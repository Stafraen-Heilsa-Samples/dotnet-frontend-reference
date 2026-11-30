# Middleware Pipeline Order

Registration order in Program.cs is critical. Follow this exact sequence.

## Builder Service Registration
```csharp
builder.Services.AddLocalization("is", "en");
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddOutputCache();
builder.Services.AddServiceRegistries(builder.Configuration);
builder.Services.AddTracingMiddleware();
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMultiAuthentication()
       .AddIslandIsAuthenticationWithTokenExchange(builder.Configuration, ApplicationName)
       .AddSagaTokenAuthentication(builder.Configuration, ApplicationName, sagaTokenExchangeName)
       .AddCookieAuthentication(builder.Configuration);
builder.Services.AddRazorPages()
       .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
       .AddDataAnnotationsLocalization();
builder.Services.AddHtmxAwareFluentValidationAutoValidation()
                .AddHtmxAwareExceptionHandling();
builder.Services.AddAntiforgery();
builder.Services.AddPrometheusMetrics().AddHealthMonitoring();
```

## App Pipeline
```csharp
if (!app.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();
else
    app.UseExceptionHandler("/Error");
    app.UseHsts();

app.UseRouting();
app.UseSession();
app.UseTracingMiddleware();              // After UseSession
app.UseMiddleware<HtmxAuthenticationMiddleware>();
app.UseOutputCache();
app.UseHealthMonitoring();               // /system/alive, /system/ready
app.UsePrometheusMetrics();              // /system/metrics
app.MapStaticAssets();
app.UseAuthentication().UseAuthorization();
app.MapHtmxAntiforgeryScript();          // HTMX antiforgery tokens
app.UseLandlaeknirUi();                  // UI component library
app.UseLocalization(app.Services);
app.MapRazorPages().WithStaticAssets();
app.UseCookiePolicy();

// Development only:
app.UseHttpsRedirection();
```

## Library Methods
- `AddTracingMiddleware()` / `UseTracingMiddleware()` from `Directorate.Health.Library.AspMiddleware` - CorrelationId, SessionId, ActionId middleware plus header propagation
- `AddHtmxAwareFluentValidationAutoValidation()` / `AddHtmxAwareExceptionHandling()` from `Directorate.Health.Library.AspRclExtensions` - HTMX-compatible validation and exception handling
- `UseHealthMonitoring()` from `Directorate.Health.Library.HealthChecks`
- `UsePrometheusMetrics()` from `Directorate.Health.Library.Prometheus`
- `UseLandlaeknirUi()` from `Directorate.Health.Library.LandlaeknirUi`
- `HtmxAuthenticationMiddleware` from `Directorate.Health.Library.AspRclExtensions.Middleware`

## Rules
- HTTPS redirection only in Development (K8s handles TLS)
- TracingMiddleware must come after UseSession
- HtmxAuthenticationMiddleware handles 302 re-auth for HTMX requests
- Antiforgery mapped for HTMX POST/PATCH
- `UseWebRoot("wwwroot")` and `UseStaticWebAssets()` on builder.WebHost for RCL asset support
