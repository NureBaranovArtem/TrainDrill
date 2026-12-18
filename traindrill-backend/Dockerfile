# Runtime base. Visual Studio also uses this stage for fast-mode debugging, so keep it first.
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Restore separately so packages stay cached until the project file changes.
COPY traindrill-backend.csproj .
RUN dotnet restore traindrill-backend.csproj
COPY . .
RUN dotnet publish traindrill-backend.csproj -c $BUILD_CONFIGURATION -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "traindrill-backend.dll"]
