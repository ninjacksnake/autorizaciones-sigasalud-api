# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files first to leverage Docker layer caching
COPY SigaSaludAutorizaciones.slnx ./
COPY src/SigaSaludAutorizacion.Domain/SigaSaludAutorizacion.Domain.csproj src/SigaSaludAutorizacion.Domain/
COPY src/SigaSaludAutorizacion.Application/SigaSaludAutorizacion.Application.csproj src/SigaSaludAutorizacion.Application/
COPY src/SigaSaludAutorizacion.Infrastructure/SigaSaludAutorizacion.Infrastructure.csproj src/SigaSaludAutorizacion.Infrastructure/
COPY src/SigaSaludAutorizacion.Api/SigaSaludAutorizacion.Api.csproj src/SigaSaludAutorizacion.Api/

RUN dotnet restore src/SigaSaludAutorizacion.Api/SigaSaludAutorizacion.Api.csproj

# Copy the full source and publish Release build
COPY src/ src/
RUN dotnet publish src/SigaSaludAutorizacion.Api/SigaSaludAutorizacion.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_EnableDiagnostics=0

EXPOSE 8080

COPY --from=build /app/publish .

USER app
ENTRYPOINT ["dotnet", "SigaSaludAutorizacion.Api.dll"]
