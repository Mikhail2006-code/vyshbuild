FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY VyshBuild.Analysis/ VyshBuild.Analysis/
RUN dotnet publish VyshBuild.Analysis/VyshBuild.Analysis.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "VyshBuild.Analysis.dll"]