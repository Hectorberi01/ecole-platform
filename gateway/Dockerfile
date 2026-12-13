# Construit depuis la RACINE du dépôt : docker build -f gateway/Dockerfile -t ecole/gateway .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY building-blocks/ building-blocks/
COPY aspire/Ecole.ServiceDefaults/ aspire/Ecole.ServiceDefaults/
COPY gateway/Ecole.Gateway/ gateway/Ecole.Gateway/
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages,sharing=locked dotnet publish gateway/Ecole.Gateway/Ecole.Gateway.csproj -c Release -o /app/publish -p:UseAppHost=false

# Image chiselée "extra" (fuseaux horaires et ICU, requis par Quartz et les formats fr) : pas de shell, utilisateur non root.
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra AS runtime
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Ecole.Gateway.dll"]
