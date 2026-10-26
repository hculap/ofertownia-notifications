FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first so the package layer is cached until a project file changes.
COPY global.json nuget.config Directory.Build.props Directory.Packages.props ./
COPY src/Ofertownia.Notifications.Api/Ofertownia.Notifications.Api.csproj src/Ofertownia.Notifications.Api/
COPY src/Ofertownia.Notifications/Ofertownia.Notifications.csproj src/Ofertownia.Notifications/
COPY src/Ofertownia.Notifications.Database/Ofertownia.Notifications.Database.csproj src/Ofertownia.Notifications.Database/
COPY src/Ofertownia.Notifications.Contracts/Ofertownia.Notifications.Contracts.csproj src/Ofertownia.Notifications.Contracts/
RUN dotnet restore src/Ofertownia.Notifications.Api/Ofertownia.Notifications.Api.csproj

COPY src/ src/
RUN dotnet publish src/Ofertownia.Notifications.Api/Ofertownia.Notifications.Api.csproj \
    --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=true
WORKDIR /app

COPY --from=build /app/publish ./
COPY seed/ ./seed/

USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "Ofertownia.Notifications.Api.dll"]
