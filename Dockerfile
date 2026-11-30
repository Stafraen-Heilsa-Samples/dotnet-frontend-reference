FROM mcr.microsoft.com/dotnet/aspnet:10.0.15 AS base
WORKDIR /app
EXPOSE 8080

COPY . .

# Ensure Required OpenSSL v3 Libraries Exist, .net 9 on Debian uses OpenSSL v3,
# Note: the rm call at the end, removes the cached package lists that were downloaded by apt-get update. This step is a best practice for optimizing Docker image size.
RUN apt-get update && apt-get upgrade -y && apt-get install -y libssl3 ca-certificates && rm -rf /var/lib/apt/lists/*

# Grant the USER ownership of the app folder so that
# we are able to override the appsettings.json later on in deployment
RUN chown $APP_UID:$APP_UID /app

# LIMITED USER FOR .NET
# https://github.com/dotnet/dotnet-docker/discussions/4995
USER $APP_UID

ENTRYPOINT ["dotnet", "Directorate.Health.AuthorizationUI.Clients.AuthorizationWebClient.dll"]
