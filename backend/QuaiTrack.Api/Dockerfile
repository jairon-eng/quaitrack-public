# ── Etapa 1: Build ───────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY QuaiTrack.Api.csproj .
RUN dotnet restore QuaiTrack.Api.csproj

COPY . .
RUN dotnet publish QuaiTrack.Api.csproj -c Release -o /app/publish

# ── Etapa 2: Runtime ─────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:${PORT:-5000}

EXPOSE 5000

ENTRYPOINT ["dotnet", "QuaiTrack.Api.dll"]
