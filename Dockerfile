# En avbildning, inte två. API:t och den byggda klienten ligger bakom samma
# Kestrel, och då finns inget glapp mellan adresserna att hantera: klienten
# anropar /api/... relativt sig själv, precis som i utveckling (se
# frontend/vite.config.ts). Två containrar hade krävt CORS i drift, en
# bas-URL i klientbygget och en reverse proxy framför – tre rörliga delar för
# att lösa ett problem vi slipper ha.

# ---------- 1. Klienten ----------
FROM node:24-alpine AS klient
WORKDIR /klient

# Låsfilen först, så att npm-lagret bara byggs om när beroendena ändras.
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci

COPY frontend/ ./
# `npm run build` kör tsc -b före Vite, så ett typfel stoppar avbildningen.
RUN npm run build

# ---------- 2. API:t ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS bygg
WORKDIR /src

# Bara projektfilerna först, av samma skäl som låsfilen ovan.
COPY InlammningUseCase/InlammningUseCase.csproj InlammningUseCase/
COPY InlammningUseCase.Application/InlammningUseCase.Application.csproj InlammningUseCase.Application/
COPY InlammningUseCase.Domain/InlammningUseCase.Domain.csproj InlammningUseCase.Domain/
COPY InlammningUseCase.Infrastructure/InlammningUseCase.Infrastructure.csproj InlammningUseCase.Infrastructure/
RUN dotnet restore InlammningUseCase/InlammningUseCase.csproj

COPY InlammningUseCase/ InlammningUseCase/
COPY InlammningUseCase.Application/ InlammningUseCase.Application/
COPY InlammningUseCase.Domain/ InlammningUseCase.Domain/
COPY InlammningUseCase.Infrastructure/ InlammningUseCase.Infrastructure/

RUN dotnet publish InlammningUseCase/InlammningUseCase.csproj \
    --configuration Release \
    --no-restore \
    --output /app

# ---------- 3. Drift ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS drift
WORKDIR /app

# curl finns inte i aspnet-avbildningen, och utan den kan varken compose eller
# plattformen köra en hälsokontroll inifrån containern.
RUN apt-get update \
    && apt-get install --yes --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=bygg /app ./
COPY --from=klient /klient/dist ./wwwroot

# SQLite-filen ligger i en egen katalog, inte i /app, så att den går att binda
# till en volym utan att lägga en volym över hela applikationen.
RUN mkdir -p /data && chown -R app:app /data
ENV ConnectionStrings__Default="Data Source=/data/serviceraad.db"

# Kör inte som root. Avbildningen innehåller inget som behöver det.
USER app

# Render och liknande sätter PORT; Program.cs läser den och faller tillbaka på
# 8080 när den inte är satt.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "InlammningUseCase.dll"]
