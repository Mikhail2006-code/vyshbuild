FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY VyshBuild.Storing/ VyshBuild.Storing/
RUN dotnet publish VyshBuild.Storing/VyshBuild.Storing.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "VyshBuild.Storing.dll"]