# SIGASALUD-API — Sistema de Gestión de Autorizaciones Médicas

API REST empresarial construida con **.NET 10** y **ASP.NET Core** para registrar, consultar, actualizar e inactivar (soft-delete) autorizaciones de servicios de salud, administrar sus servicios asociados y calcular automáticamente la distribución de copagos (**70 % ARS / 30 % Afiliado**, extensible por política).

---

## Arquitectura y Tecnologías

- **Arquitectura**: Clean Architecture + Domain-Driven Design (DDD) + CQRS.
- **CQRS Híbrido**:
  - **Escritura**: Entity Framework Core 10 + SQL Server (invariantes de dominio, concurrencia optimista con `RowVersion`, `CHECK` constraints, idempotencia y Transactional Outbox).
  - **Lectura rápida**: Dapper con consultas SQL parametrizadas, `OUTER APPLY` y paginación `OFFSET / FETCH`.
- **Mediación y Validación**: MediatR 15 + pipeline `ValidationBehavior` con FluentValidation 12 + Mapster 7.4.
- **Seguridad**: ASP.NET Core Identity (`Guid` PKs) + autenticación **JWT HS256**.
- **Documentación y Observabilidad**: OpenAPI + **Scalar** (`/scalar/v1`), Health Checks (`/health`), `RequestLoggingMiddleware` y `ExceptionHandlingMiddleware` (RFC 9110 `ProblemDetails`).
- **Integración**: Patrón **Transactional Outbox** (`OutboxMessages` + `OutboxProcessorBackgroundService` + `IIntegrationEventPublisher`), listo para conectar RabbitMQ o Azure Service Bus.
- **DevOps**: `Dockerfile` multi-stage, `docker-compose.yml`, `azure-pipelines.yml` (gate de cobertura ≥ 80 %) y manifiestos GitOps con Kustomize + ArgoCD en `gitops/`.

---

## Ejecución rápida con Docker Desktop (Recomendado)

Levanta SQL Server 2019 y la API con migraciones automáticas y datos iniciales:

```bash
docker compose up --build
```

- **API HTTP**: `http://localhost:8080`
- **Documentación interactiva (Scalar)**: `http://localhost:8080/scalar/v1`
- **OpenAPI JSON**: `http://localhost:8080/openapi/v1.json`
- **Health Check**: `http://localhost:8080/health`
- **Usuario administrador sembrado por defecto** (configurable vía `.env`):
  - Email: `admin@sigasalud.do`
  - Password: `AdminPassword123@`

---

## Ejecución local (.NET CLI + SQL Server en Docker)

1. Inicia SQL Server:
   ```bash
   docker compose up -d sqlserver
   ```
2. Configura los User Secrets locales en `src/SigaSaludAutorizacion.Api`:
   ```bash
   dotnet user-secrets set "ConnectionStrings:SigaSaludAuthorization" "Server=localhost,1433;Database=SigaSaludAutorizaciones;User Id=sa;Password=TuPasswordFuerte!;TrustServerCertificate=True;MultipleActiveResultSets=True;" --project src/SigaSaludAutorizacion.Api
   dotnet user-secrets set "Jwt:SecretKey" "$(openssl rand -base64 32)" --project src/SigaSaludAutorizacion.Api
   dotnet user-secrets set "SeedAdmin:Enabled" "true" --project src/SigaSaludAutorizacion.Api
   dotnet user-secrets set "SeedAdmin:Email" "admin@sigasalud.do" --project src/SigaSaludAutorizacion.Api
   dotnet user-secrets set "SeedAdmin:Password" 'AdminPassword123@' --project src/SigaSaludAutorizacion.Api
   ```
3. Aplica las migraciones y ejecuta la API:
   ```bash
   dotnet ef database update --project src/SigaSaludAutorizacion.Infrastructure --startup-project src/SigaSaludAutorizacion.Api
   dotnet run --project src/SigaSaludAutorizacion.Api
   ```
   - URL local: `http://localhost:5127`
   - Scalar UI: `http://localhost:5127/scalar/v1`

---

## Datos iniciales (Seed Data)

Las migraciones siembran automáticamente catálogos listos para pruebas (también consultables en `GET /api/catalogs`):

- **Afiliados (`Affiliates`)**:
  - `50000000-0000-0000-0000-000000000001` — Carlos Mendoza (`00112345678`)
  - `50000000-0000-0000-0000-000000000002` — María Rodríguez (`00187654321`)
  - `50000000-0000-0000-0000-000000000003` — Luis Peralta (`40223456789`)
- **Prestadores (`Providers`)**:
  - `60000000-0000-0000-0000-000000000001` — Dr. Alejandro Gómez (Médico)
  - `60000000-0000-0000-0000-000000000002` — Clínica Centro Médico Integral (Clínica)
  - `60000000-0000-0000-0000-000000000003` — Farmacia Salud Total (Farmacia)
  - `60000000-0000-0000-0000-000000000004` — Laboratorio Clínico Referencia (Laboratorio)
- **Tipos de Servicios (`ServiceTypes`)**:
  - `20000000-0000-0000-0000-000000000001` — `CON` (Consulta)
  - `20000000-0000-0000-0000-000000000002` — `EME` (Emergencia)
  - `20000000-0000-0000-0000-000000000003` — `HOS` (Hospitalización)
  - `20000000-0000-0000-0000-000000000004` — `LAB` (Laboratorio)
  - `20000000-0000-0000-0000-000000000005` — `IMG` (Imágenes)

---

## Endpoints principales y ejemplos (`curl`)



### Setear un Secret en local para insertar el usuario administrador
```bash
dotnet user-secrets set "SeedAdmin:Enabled" "true" --project src/SigaSaludAutorizacion.Api
dotnet user-secrets set "SeedAdmin:Email" "[EMAIL_ADDRESS]" --project src/SigaSaludAutorizacion.Api
dotnet user-secrets set "SeedAdmin:Password" 'AdminPassword123@' --project src/SigaSaludAutorizacion.Api
```
## revisar el Secret en local para verificaciones
```bash
dotnet user-secrets list --project src/SigaSaludAutorizacion.Api | grep SeedAdmin
```


### 1. Obtener Token JWT
```bash
TOKEN=$(curl -s -X POST http://localhost:5127/api/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"admin@sigasalud.do","password":"AdminPassword123@"}' | jq -r '.accessToken')
```

### 2. Consultar Catálogos
```bash
curl -s http://localhost:5127/api/catalogs -H "Authorization: Bearer $TOKEN"
```

### 3. Crear Autorización (con `Idempotency-Key`)
```bash
curl -i -X POST http://localhost:5127/api/authorizations \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: req-demo-001" \
  -d '{
    "affiliateId": "50000000-0000-0000-0000-000000000001",
    "providerId": "60000000-0000-0000-0000-000000000002",
    "details": [
      { "serviceTypeId": "20000000-0000-0000-0000-000000000001", "claimedAmount": 1000.00 },
      { "serviceTypeId": "20000000-0000-0000-0000-000000000004", "claimedAmount": 500.00 }
    ]
  }'
```

### 4. Listar y Filtrar Autorizaciones (Dapper paginado)
```bash
curl -s "http://localhost:5127/api/authorizations?page=1&pageSize=20&isActive=true" \
  -H "Authorization: Bearer $TOKEN"
```

### 5. Obtener Detalle por ID
```bash
curl -s "http://localhost:5127/api/authorizations/<AUTHORIZATION_ID>" \
  -H "Authorization: Bearer $TOKEN"
```

### 6. Actualizar Autorización (con `RowVersion` opcional para concurrencia optimista)
```bash
curl -s -X PUT "http://localhost:5127/api/authorizations/<AUTHORIZATION_ID>" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "affiliateId": "50000000-0000-0000-0000-000000000001",
    "providerId": "60000000-0000-0000-0000-000000000002",
    "details": [
      { "serviceTypeId": "20000000-0000-0000-0000-000000000002", "claimedAmount": 2500.00 }
    ]
  }'
```
### probar en el navegador
http://localhost:5127/scalar/v1


### 7. Desactivar Autorización (Soft-Delete)
```bash
curl -i -X DELETE "http://localhost:5127/api/authorizations/<AUTHORIZATION_ID>" \
  -H "Authorization: Bearer $TOKEN"
```

---

## Pruebas automatizadas y cobertura

```bash
dotnet test --collect:"XPlat Code Coverage"
```

- **92 / 92 pruebas automatizadas** aprobadas (`30` Domain, `28` Application, `20` Infrastructure, `14` Api).
- **83.40 % de cobertura de líneas** sobre código fuente (excluyendo migraciones autogeneradas y archivos generados en `obj/`).

Para el detalle completo de decisiones de diseño, diagramas y guía técnica, consulta [docs/DECISIONES_TECNICAS.md](docs/DECISIONES_TECNICAS.md).
