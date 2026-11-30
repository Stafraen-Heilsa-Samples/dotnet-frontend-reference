# Docker

## Base Image
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
```

## Security
- Non-root user: `USER $APP_UID`
- App folder ownership: `RUN chown $APP_UID:$APP_UID /app`

## Entrypoint
```dockerfile
ENTRYPOINT ["dotnet", "Digital.Health.YourUI.Clients.YourWebClient.dll"]
```

## Rules
- Dockerfile must NOT build or run tests
- Follow the structure of the `Dockerfile` in the repository root
- Never include secrets or credentials in images
- Use `.dockerignore` for version control files and build artifacts
- Update entrypoint DLL name when creating from template
