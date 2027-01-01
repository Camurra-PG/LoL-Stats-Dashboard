FROM node:22-alpine AS frontend
WORKDIR /src/frontend
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/LolStats/LolStats.csproj src/LolStats/
RUN dotnet restore src/LolStats/LolStats.csproj

COPY . .
COPY --from=frontend /src/src/LolStats/wwwroot src/LolStats/wwwroot
RUN dotnet publish src/LolStats/LolStats.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LolStats.dll"]