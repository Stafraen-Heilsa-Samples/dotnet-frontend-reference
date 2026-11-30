# Serilog Logging

Structured logging with Serilog in ECS format via `Directorate.Health.Library.Serilog`.

## Bootstrap Logger
```csharp
Log.Logger = new LoggerConfiguration()
             .WriteTo.Console()
             .Enrich.WithProperty("Application", ApplicationName)
             .Enrich.WithSpanTimingMilliseconds()
             .CreateBootstrapLogger();
```

## Builder Configuration
```csharp
builder.AddLoggingConfiguration();
```

## Shutdown
```csharp
finally
{
    await Log.CloseAndFlushAsync();
}
```

## Exit Codes
- `return 0` on graceful shutdown
- `return 1` on fatal exception

## Rules
- Structured message templates, not string interpolation
- Every log must include traceid, spanid, x-correlation-id
- Logging configurable from appsettings.json, not overridden in Program.cs
- Logs shipped to Coralogix in ECS format
- Never log PII, NationalId, passwords, tokens, or secrets
- Suppress ASP.NET console messages: `builder.Services.Configure<ConsoleLifetimeOptions>(o => o.SuppressStatusMessages = true)`
