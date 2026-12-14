FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/LolStats/LolStats.csproj src/LolStats/
RUN dotnet restore src/LolStats/LolStats.csproj

COPY . .
RUN dotnet publish src/LolStats/LolStats.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LolStats.dll"]