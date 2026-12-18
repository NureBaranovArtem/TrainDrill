# Runtime base. Visual Studio also uses this stage for fast-mode debugging, so keep it first.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /repo
# Restore separately so packages stay cached until a project file changes.
COPY Directory.Build.props .
COPY src/TrainDrill.Domain/TrainDrill.Domain.csproj src/TrainDrill.Domain/
COPY src/TrainDrill.Application/TrainDrill.Application.csproj src/TrainDrill.Application/
COPY src/TrainDrill.Infrastructure/TrainDrill.Infrastructure.csproj src/TrainDrill.Infrastructure/
COPY src/TrainDrill.Api/TrainDrill.Api.csproj src/TrainDrill.Api/
RUN dotnet restore src/TrainDrill.Api/TrainDrill.Api.csproj
COPY src/ src/
RUN dotnet publish src/TrainDrill.Api/TrainDrill.Api.csproj -c $BUILD_CONFIGURATION -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TrainDrill.Api.dll"]
