FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY VyshBuild.Gateway/ VyshBuild.Gateway/
RUN dotnet publish VyshBuild.Gateway/VyshBuild.Gateway.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "VyshBuild.Gateway.dll"]