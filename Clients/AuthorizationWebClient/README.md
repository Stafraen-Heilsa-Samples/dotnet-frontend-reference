# Authorization Web
This is the main entry point for the web application. Intended to be accessible from the internet.
Uses island.is authentication.

# Configuration
All configuration for the system is stored in appsettings.json.
Kubernetes deployment environments override these values by specifying an appsettings.override.json file containing the
environment specific configuration when K8s pods are launched.

## Nginx Configuration
This solution uses cookies which can get large due to the JWT token contents. It is necessary to
increase the cookie size limit for the NGINX servers so that the island.is authentication is able
to complete its work.


# Developer Setup
- .NET 8 or newer

Main entry point to the system is
```csharp
dotnet Directorate.Health.AuthorizationUI.Clients.AuthorizationWebClient.dll
```

## User Secrets
The code leverages .NET secrets, stored under `%APPDATA%\Microsoft\UserSecrets\Directorate.Health.AuthorizationWebUI\secrets.json`
Create this file and the path if it does not exist on your workstation.

Template of the contents
```json
{
  "island:ClientId": "",
  "island:ClientSecret": "",
}
```
