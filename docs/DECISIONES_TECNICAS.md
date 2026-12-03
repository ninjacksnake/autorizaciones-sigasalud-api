# SIGASALUD-API — Documento de Decisiones Técnicas y Guía de Defensa

Este documento explica **qué** se construyó en **SIGASALUD-API**, **por qué** se tomó cada decisión arquitectónica y tecnológica, **cómo** interactúan los componentes entre sí (con rutas exactas de archivos y diagramas) y cómo defender la solución ante una evaluación técnica Senior .NET.

---

## 1. Resumen Ejecutivo y Matriz de Cumplimiento

| Requerimiento del Evaluador | Implementación en la Solución | Archivos Clave |
| :--- | :--- | :--- |
| **API REST .NET 10 (5 operaciones + Catálogos)** | `POST`, `PUT`, `GET` (paginado/filtros), `GET {id}`, `DELETE` (soft-delete) y `GET /api/catalogs` | `AuthorizationsController.cs`, `CatalogsController.cs` |
| **Clean Architecture + DDD** | 4 capas desacopladas (`Domain`, `Application`, `Infrastructure`, `Api`) con agregados encapsulados | `Authorization.cs`, `AuthorizationDetail.cs` |
| **CQRS + MediatR + FluentValidation** | Comandos (EF Core) y Consultas (Dapper) despachados por `ISender` con `ValidationBehavior` automático | `ApplicationExtensions.cs`, `ValidatorBehavior.cs` |
| **Reglas 70 % ARS / 30 % Afiliado + Extensibilidad** | `CostSharingPolicy` con redondeo financiero exacto e interfaz `ICostSharingPolicyProvider` | `CostSharingPolicy.cs`, `ConfiguredCostSharingPolicyProvider.cs` |
| **Integridad, Idempotencia y Concurrencia** | `Idempotency-Key` con índice único filtrado, `RowVersion` (`409 Conflict`), SQL `CHECK` constraints y FKs `Restrict` | `AuthorizationConfiguration.cs`, `AuthorizationDetailConfiguration.cs` |
| **Seguridad y Errores Consistentes** | ASP.NET Core Identity + JWT HS256 + `ExceptionHandlingMiddleware` (RFC 9110 `ProblemDetails`) | `AuthenticationExtensions.cs`, `ExceptionHandlingMiddleware.cs` |
| **Integración Desacoplada** | Patrón **Transactional Outbox** (`OutboxMessages` + `OutboxProcessorBackgroundService` + `IIntegrationEventPublisher`) | `OutboxMessage.cs`, `OutboxProcessorBackgroundService.cs` |
| **Documentación y Observabilidad** | OpenAPI + Scalar (`/scalar/v1`), `/health`, `RequestLoggingMiddleware` con `TraceId` y latencia | `Program.cs`, `RequestLoggingMiddleware.cs` |
| **Calidad y Pruebas (> 80 %)** | 92 pruebas automatizadas (xUnit, NSubstitute, EF InMemory) con **83.40 %** de cobertura de líneas en código fuente | `tests/*` |
| **Docker, CI/CD y GitOps** | `Dockerfile` multi-stage (usuario non-root), `docker-compose.yml`, `azure-pipelines.yml` y Kustomize + ArgoCD | `Dockerfile`, `azure-pipelines.yml`, `gitops/` |

---

## 2. Arquitectura y Relación entre Proyectos

### ¿Por qué Clean Architecture?
Separa las reglas de negocio críticas (cálculo de copagos, invariantes de autorización) de los detalles de infraestructura (SQL Server, Dapper, JWT, HTTP). La regla de oro es la **Inversión de Dependencias**: `Domain` no depende de nadie; `Application` define contratos (`IAuthorizationWriteRepository`, `IAuthorizationReadRepository`, `IIntegrationEventPublisher`); e `Infrastructure` los implementa.

```mermaid
flowchart TD
    Api["SigaSaludAutorizacion.Api (net10.0) - Controllers, Middleware, Scalar, JWT Bearer"]
    App["SigaSaludAutorizacion.Application (net10.0) - CQRS, MediatR, FluentValidation, Mapster, Interfaces"]
    Infra["SigaSaludAutorizacion.Infrastructure (net10.0) - EF Core 10, Dapper, Identity, Outbox, Policies"]
    Domain["SigaSaludAutorizacion.Domain (net10.0) - Entidades, Políticas, Excepciones (Cero dependencias)"]

    ApiTests["SigaSaludAutorizacion.Api.Tests (xUnit + NSubstitute)"]
    AppTests["SigaSaludAutorizacion.Application.Tests (xUnit + NSubstitute)"]
    InfraTests["SigaSaludAutorizacion.Infrastructure.Tests (xUnit + InMemory + NSubstitute)"]
    DomainTests["SigaSaludAutorizacion.Domain.Tests (xUnit)"]

    Api --> App
    Api --> Infra
    Infra --> App
    Infra --> Domain
    App --> Domain

    ApiTests --> Api
    AppTests --> App
    InfraTests --> Infra
    DomainTests --> Domain
```

### Mapa Completo de Archivos

#### Capa `Domain` (`src/SigaSaludAutorizacion.Domain/`)
- `Entities/Authorization.cs`: **Aggregate Root**. Encapsula `_details`, controla `Create`, `Update`, `AddDetail`, `Deactivate`, `UpdatedAt` e `IdempotencyKey`. Impide crear o actualizar sin detalles o modificar una autorización inactiva.
- `Entities/AuthorizationDetail.cs`: Valida `ServiceTypeId`, `ClaimedAmount >= 0` y máximo 2 decimales; aplica `CostSharingPolicy`.
- `Entities/CatalogEntity.cs`: Clase base abstracta (`Id`, `Code`, `Name`, `IsActive`) heredada por `ProviderType.cs` y `ServiceType.cs`.
- `Entities/Affiliate.cs`, `Broker.cs`, `ContractingParty.cs`, `Provider.cs`: Entidades maestras con validaciones en constructor.
- `Entities/OutboxMessage.cs`: Evento de integración persistido en la misma transacción SQL (`EventType`, `Payload`, `ProcessedAtUtc`, `RetryCount`, `Error`).
- `Policies/CostSharingPolicy.cs` & `Policies/ICostSharingPolicyProvider.cs`: Regla de distribución ARS/Afiliado y abstracción para desacoplar su evolución.
- `Exceptions/DomainException.cs`: Excepción semántica de reglas de negocio (mapeada a `422 Unprocessable Entity`).

#### Capa `Application` (`src/SigaSaludAutorizacion.Application/`)
- `ApplicationExtensions.cs`: Registra `TypeAdapterConfig` (Mapster), MediatR, `ValidationBehavior<,>` y validadores de FluentValidation.
- `Commons/Behaviors/ValidatorBehavior.cs`: Pipeline behavior de MediatR que ejecuta todos los `IValidator<TRequest>` antes del handler.
- `Commons/Exceptions/`: `InvalidCredentialException.cs` (`401`), `NotFoundException.cs` (`404`), `ConflictException.cs` (`409`).
- `Commons/Models/PagedResult.cs`: Contenedor genérico de paginación (`Items`, `Page`, `PageSize`, `TotalCount`, `TotalPages`).
- `Abstractions/Persistence/`: `IAuthorizationWriteRepository.cs` e `IAuthorizationReadRepository.cs`.
- `Abstractions/Messaging/`: `IIntegrationEventPublisher.cs`.
- `Abstractions/Security/`: `IIdentityService.cs`, `ITokenService.cs`, `TokenUser.cs`, `AccessToken.cs`.
- `Mapping/AuthorizationMappingConfig.cs`: Configuración de proyecciones Mapster.
- `Features/Authorizations/`:
  - `DTOs/AuthorizationDtos.cs`
  - `Commands/Common/AuthorizationCommandSupport.cs` (validador reutilizable de ítems y verificación de entidades activas)
  - `Commands/CreateAuthorization/` (`Command`, `Validator`, `Handler`)
  - `Commands/UpdateAuthorization/` (`Command`, `Validator`, `Handler`)
  - `Commands/DeactivateAuthorization/` (`Command`, `Validator`, `Handler`)
  - `Queries/GetAuthorizations/` (`Query`, `Validator`, `Handler`)
  - `Queries/GetAuthorizationById/` (`Query`, `Validator`, `Handler`)
- `Features/Catalogs/Queries/GetCatalogs/` (`Query`, `Handler`).
- `Features/Authentication/Commands/Login/` (`LoginCommand`, `LoginCommandValidator`, `LoginCommandHandler`, `LoginResponse`).

#### Capa `Infrastructure` (`src/SigaSaludAutorizacion.Infrastructure/`)
- `InfrastructureExtensions.cs`: Configura SQL Server con `EnableRetryOnFailure`, Identity, validación estricta de `JwtOptions` y `CostSharingOptions` (`ValidateOnStart()`), repositorios, policy provider y `OutboxProcessorBackgroundService`.
- `Persistence/Context/SigaSaludAutorizacionDbContext.cs`: Hereda de `IdentityDbContext<ApplicationUser, ApplicationRole, Guid>`, aplica estrategia **TPC** (`UseTpcMappingStrategy()`) sobre `CatalogEntity` y carga todas las configuraciones del ensamblado.
- `Persistence/Configurations/`: `AuthorizationConfiguration.cs`, `AuthorizationDetailConfiguration.cs`, `AffiliateConfiguration.cs`, `BrokerConfiguration.cs`, `ContractingPartyConfiguration.cs`, `ProviderConfiguration.cs`, `CatalogConfiguration.cs`, `OutboxMessageConfiguration.cs`.
- `Persistence/Migrations/`:
  - `20261201212411_InitialMigrationCreate.cs`: Esquema relacional inicial y `CHECK` constraints.
  - `20261201225654_SeedingTypes.cs`: Catálogos iniciales (`ProviderTypes` y `ServiceTypes`).
  - `20261203134706_AddIdentitySechema.cs`: Tablas de ASP.NET Core Identity.
  - `20261203202107_AddAuthorizationEnhancementsOutboxAndSeedData.cs`: `UpdatedAt`, `IdempotencyKey` (índice único filtrado), FK no nula en detalles, tabla `OutboxMessages` y datos iniciales de `ContractingParties`, `Brokers`, `Providers` y `Affiliates`.
- `Persistence/Repositories/AuthorizationWriteRepository.cs`: Escrituras transaccionales con EF Core.
- `Persistence/Repositories/AuthorizationReadRepository.cs`: Lecturas rápidas paginadas y de detalle con **Dapper**.
- `Policies/CostSharingOptions.cs` & `ConfiguredCostSharingPolicyProvider.cs`: Lee la distribución ARS/Afiliado desde configuración.
- `Messaging/LoggingIntegrationEventPublisher.cs` & `OutboxProcessorBackgroundService.cs`: Publicación asíncrona resiliente desde `OutboxMessages`.
- `Identity/` & `Security/`: `ApplicationUser.cs`, `ApplicationRole.cs`, `IdentityExtensions.cs`, `IdentitySeeder.cs`, `IdentityService.cs`, `JwtOptions.cs`, `JwtTokenService.cs`.

#### Capa `Api` (`src/SigaSaludAutorizacion.Api/`)
- `Program.cs`: Pipeline HTTP, `AddApplication`, `AddInfrastructure`, `AddJwtAuthentication`, migración automática opcional (`Database:AutoMigrate`), seed de administrador, `MapOpenApi()`, `MapScalarApiReference()`, `/health`.
- `Controllers/`: `AuthController.cs`, `AuthorizationsController.cs`, `CatalogsController.cs`.
- `Middleware/`: `RequestLoggingMiddleware.cs`, `ExceptionHandlingMiddleware.cs`.
- `Extensions/AuthenticationExtensions.cs`: Validación JWT Bearer (`MapInboundClaims = false`, `HS256`, `ClockSkew = 30s`).

---

## 3. Modelo de Datos y Estrategias de Persistencia

```mermaid
erDiagram
    ContractingParty ||--o{ Affiliate : "contrata"
    Broker ||--o{ Affiliate : "intermedia"
    Affiliate ||--o{ Authorization : "recibe"
    ProviderType ||--o{ Provider : "clasifica"
    Provider ||--o{ Authorization : "presta"
    Authorization ||--|{ AuthorizationDetail : "contiene"
    ServiceType ||--o{ AuthorizationDetail : "tipifica"

    Authorization {
        uniqueidentifier Id PK
        uniqueidentifier AffiliateId FK
        uniqueidentifier ProviderId FK
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
        nvarchar IdempotencyKey UK
        rowversion RowVersion
    }

    AuthorizationDetail {
        uniqueidentifier Id PK
        uniqueidentifier AuthorizationId FK
        uniqueidentifier ServiceTypeId FK
        decimal ClaimedAmount
        decimal ArsAmount
        decimal AffiliateAmount
    }

    OutboxMessages {
        uniqueidentifier Id PK
        nvarchar EventType
        nvarchar Payload
        datetime2 OccurredAtUtc
        datetime2 ProcessedAtUtc
        nvarchar Error
        int RetryCount
    }
```

### Decisiones Clave de Base de Datos
1. **Estrategia TPC (`UseTpcMappingStrategy()`) en `CatalogEntity`**: `ProviderType` y `ServiceType` comparten atributos en dominio, pero se almacenan en tablas separadas (`ProviderTypes`, `ServiceTypes`) sin `JOIN`s innecesarios ni columnas nulas de TPH.
2. **`ValueGeneratedNever()` en claves primarias `Guid`**: Como `Domain` genera los `Guid` en memoria (`Guid.NewGuid()`), indicar `ValueGeneratedNever()` evita que EF Core interprete nuevos `AuthorizationDetail` añadidos durante un `PUT` como entidades existentes (`Modified`), previniendo falsos `DbUpdateConcurrencyException`.
3. **Integridad financiera en SQL Server (`CHECK` constraints)**: Además de validarlo en C#, `AuthorizationDetails` impone en motor:
   - `[ClaimedAmount] >= 0`, `[ArsAmount] >= 0`, `[AffiliateAmount] >= 0`
   - `[ArsAmount] + [AffiliateAmount] = [ClaimedAmount]`
4. **Índices estratégicos**:
   - `Authorizations(IsActive, CreatedAt)` para acelerar el listado principal ordenado por fecha.
   - Índice único filtrado en `Authorizations(IdempotencyKey) WHERE [IdempotencyKey] IS NOT NULL`.
   - `OutboxMessages(ProcessedAtUtc, OccurredAtUtc)` para consultas rápidas del worker en segundo plano.
   - Índices únicos en identificaciones fiscales/cédulas (`Brokers`, `ContractingParties`, `Providers`, `Affiliates`) y códigos (`ProviderTypes`, `ServiceTypes`).

---

## 4. Flujo de una Petición (CQRS + Pipeline + Outbox)

```mermaid
sequenceDiagram
    participant C as Cliente HTTP
    participant RL as RequestLoggingMiddleware
    participant EH as ExceptionHandlingMiddleware
    participant CTRL as AuthorizationsController
    participant MED as MediatR + ValidationBehavior
    participant H as CreateAuthorizationHandler
    participant DB as SQL Server (EF Core / Dapper)
    participant OB as OutboxProcessorBackgroundService

    C->>RL: POST /api/authorizations + JWT + Idempotency-Key
    RL->>EH: Siguiente middleware
    EH->>CTRL: Autenticado (JWT válido)
    CTRL->>MED: Send(CreateAuthorizationCommand)
    MED->>MED: FluentValidation (si falla -> ValidationException 400)
    MED->>H: Handle(command)
    H->>DB: Verificar IdempotencyKey y entidades activas
    H->>H: Calcular 70/30 vía ICostSharingPolicyProvider + Authorization.Create
    H->>DB: BEGIN TRAN -> INSERT Authorization + Details + OutboxMessage -> COMMIT
    H->>DB: Dapper GetByIdAsync (proyección DTO + RowVersion)
    H-->>CTRL: AuthorizationDetailResponse
    CTRL-->>C: 201 Created + Location + JSON
    Note over OB,DB: Cada 5s en segundo plano
    OB->>DB: Leer OutboxMessages pendientes
    OB->>OB: IIntegrationEventPublisher.PublishAsync
    OB->>DB: Marcar ProcessedAtUtc
```

---

## 5. Justificación de Decisiones Técnicas y de Diseño

### A. CQRS Híbrido: EF Core (Escritura) + Dapper (Lectura)
- **Por qué**: El requerimiento exige que *«traer todas las autorizaciones debe ser rápido»* ante volúmenes crecientes, mientras que las escrituras deben proteger invariantes complejos.
- **Cómo**: `AuthorizationWriteRepository` usa EF Core con tracking, `Include`, `RowVersion` y transacciones ACID. `AuthorizationReadRepository` usa **Dapper** con SQL parametrizado, `OUTER APPLY` para agregar totales (`ServicesCount`, `TotalClaimedAmount`, `TotalArsAmount`, `TotalAffiliateAmount`) sin materializar gráficos de objetos ni sufrir problemas N+1, y `OFFSET / FETCH` para paginación eficiente.

### B. Cálculo Monetario Exacto y Política Extensible
- **Por qué**: Multiplicar por `0.70m` y `0.30m` por separado puede producir errores de redondeo de 1 centavo (ej. `100.01m`: `70.007` -> `70.01` y `30.003` -> `30.00`; en `100.05m` ambos redondearían y sumarían `100.06m`). Además, las reglas futuras pueden cambiar.
- **Cómo**: En `AuthorizationDetail.cs`:
  1. `ArsAmount = decimal.Round(ClaimedAmount * policy.ArsPercentage, 2, MidpointRounding.AwayFromZero)`
  2. `AffiliateAmount = ClaimedAmount - ArsAmount` (garantiza que la suma siempre sea exacta).
  3. `ICostSharingPolicyProvider` (`ConfiguredCostSharingPolicyProvider`) permite cambiar los porcentajes en `appsettings.json` (`CostSharing:ArsPercentage`) o sustituir la implementación por reglas por plan, contratante o tipo de servicio sin tocar las entidades ni los handlers.

### C. Idempotencia y Concurrencia Simultánea
- **Idempotencia**: El cliente puede enviar el header `Idempotency-Key`. `CreateAuthorizationCommandHandler` verifica si la clave ya existe y devuelve la autorización original sin duplicarla; además, SQL Server protege contra condiciones de carrera simultáneas mediante un índice único filtrado en `Authorizations.IdempotencyKey`.
- **Concurrencia Optimista**: `Authorizations.RowVersion` (`rowversion`) se retorna en Base64 en `GET /api/authorizations/{id}`. Si el cliente envía `rowVersion` en `PUT`, `UpdateAuthorizationCommandHandler` lo asigna como `OriginalValue` en EF Core; si otro usuario modificó el registro antes, SQL Server detecta el desajuste y `ExceptionHandlingMiddleware` responde `409 Conflict`.
- **Resiliencia transitoria**: `UseSqlServer(..., sqlOptions => sqlOptions.EnableRetryOnFailure(...))` reintenta automáticamente errores transitorios de conexión/deadlocks.

### D. Integración Desacoplada mediante Transactional Outbox
- **Por qué**: Publicar directamente a RabbitMQ dentro del handler HTTP crea inconsistencia dual-write (si falla el broker después del commit SQL o viceversa).
- **Cómo**: Cada operación (`AuthorizationCreated`, `AuthorizationUpdated`, `AuthorizationDeactivated`) guarda un `OutboxMessage` dentro de la **misma transacción** SQL que la autorización. `OutboxProcessorBackgroundService` procesa los mensajes pendientes en segundo plano vía `IIntegrationEventPublisher`. Hoy usa `LoggingIntegrationEventPublisher`; conectar RabbitMQ o Azure Service Bus requiere únicamente implementar `IIntegrationEventPublisher` y registrarlo en `InfrastructureExtensions.cs`.

### E. Seguridad y Manejo Global de Errores
- **JWT + Identity**: Passwords de ≥ 12 caracteres con complejidad y lockout tras 5 intentos fallidos (`IdentityExtensions.cs`). Tokens HS256 validados con `MapInboundClaims = false`, `ClockSkew = 30s` y `ValidateOnStart()` para fallar rápido al arranque si falta la clave de firma de ≥ 256 bits. Respuesta de login incluye `Cache-Control: no-store`.
- **Middleware de Excepciones (`RFC 9110 ProblemDetails`)**: Traduce excepciones de forma centralizada sin exponer stack traces:
  - `ValidationException` -> `400 Bad Request` (`ValidationProblemDetails`)
  - `InvalidCredentialException` -> `401 Unauthorized`
  - `NotFoundException` -> `404 Not Found`
  - `ConflictException` / `DbUpdateConcurrencyException` -> `409 Conflict`
  - `DomainException` -> `422 Unprocessable Entity`
  - `Exception` no controlada -> `500 Internal Server Error` (log estructurado + `traceId`)

### F. Contenerización, CI/CD y GitOps
- **Dockerfile multi-stage**: Compila con `sdk:10.0`, publica con `aspnet:10.0` bajo usuario sin privilegios (`USER app`) en el puerto `8080`.
- **Docker Compose**: Orquesta `sqlserver` (con `healthcheck`) y `api` (`Database:AutoMigrate=true` y `SeedAdmin:Enabled=true`).
- **Azure DevOps (`azure-pipelines.yml`)**: 3 stages (`BuildAndTest` con gate automático ≥ 80 % de cobertura -> `Package` Docker -> `UpdateGitOps` actualizando el tag Kustomize). Incluye bloques preparados para SonarQube.
- **GitOps (`gitops/`)**: Estructura declarativa con **Kustomize** (`base` con `HPA`, `Deployment`, `Service`, `ConfigMap`, probes en `/health`, más `overlays/dev` y `overlays/prod`) y manifiestos **ArgoCD** (`application-dev.yaml`, `application-prod.yaml`).

---

## 6. Evidencias de Pruebas Automatizadas y Cobertura

Ejecución verificada con `dotnet test --collect:"XPlat Code Coverage"` (Cobertura Cobertura XPlat):

| Proyecto de Pruebas | Pruebas Pasadas | Fallidas | Cobertura de Líneas (Código Fuente) |
| :--- | :---: | :---: | :---: |
| `SigaSaludAutorizacion.Domain.Tests` | 30 | 0 | **88.07 %** (`465 / 528`) |
| `SigaSaludAutorizacion.Application.Tests` | 28 | 0 | **87.48 %** (`454 / 519`) |
| `SigaSaludAutorizacion.Infrastructure.Tests` | 20 | 0 | **78.08 %** (`698 / 894`) |
| `SigaSaludAutorizacion.Api.Tests` | 14 | 0 | **83.99 %** (`257 / 306`) |
| **Total Solución (excl. Migraciones y `obj/`)** | **92** | **0** | **83.40 % (`1874 / 2247`)** |

*(Nota: la parte no cubierta de `Infrastructure` corresponde principalmente a las sentencias SQL Dapper de `AuthorizationReadRepository`, diseñadas para ejecutarse contra SQL Server real).*

---

## 7. Guía Rápida para la Defensa Técnica (Preguntas Frecuentes)

1. **¿Qué pasa si mañana negocio pide que Consulta sea 80/20 y Emergencia 90/10?**
   - Solo se implementa una nueva clase que implemente `ICostSharingPolicyProvider` consultando reglas por `serviceTypeId` o `affiliateId` (en BD o Redis) y se registra en `InfrastructureExtensions.cs`. Ninguna entidad de dominio (`Authorization`, `AuthorizationDetail`) ni handler necesita modificarse.
2. **¿Cómo evitas autorizaciones duplicadas si el usuario hace doble clic o el cliente reintenta por timeout?**
   - El cliente envía el header `Idempotency-Key`. El handler verifica `GetByIdempotencyKeyAsync` y retorna la autorización existente; si dos peticiones llegan en el mismo milisegundo, el índice único filtrado `IX_Authorizations_IdempotencyKey` en SQL Server garantiza atomicidad.
3. **¿Cómo manejas que dos auditores editen la misma autorización al mismo tiempo?**
   - `Authorizations` tiene una columna `RowVersion` (`rowversion`). Al enviar `rowVersion` en el `PUT`, EF Core valida que coincida en el `WHERE` del `UPDATE`; si cambió, lanza `DbUpdateConcurrencyException` y la API responde `409 Conflict`.
4. **¿Por qué usaste EF Core y Dapper juntos?**
   - EF Core brilla en escrituras con seguimiento de cambios, agregados DDD y migraciones; Dapper evita el overhead de materialización y facilita consultas agregadas (`OUTER APPLY`) y paginación `OFFSET/FETCH` con latencia mínima para listados masivos.
5. **¿Cómo integrarías RabbitMQ o SignalR sin romper lo existente?**
   - El sistema ya persiste cada evento en `OutboxMessages`. Para RabbitMQ, basta crear `RabbitMqIntegrationEventPublisher : IIntegrationEventPublisher` y cambiar una línea en `InfrastructureExtensions.cs`. Si se requiere notificación en tiempo real al frontend, el mismo publisher o un consumidor de RabbitMQ puede enviar eventos por un Hub de SignalR.
6. **¿Por qué los registros inactivados no se borran físicamente?**
   - Por trazabilidad e historial médico/financiero: `DELETE /api/authorizations/{id}` invoca `authorization.Deactivate()`, marcando `IsActive = false` y `UpdatedAt = DateTime.UtcNow`, conservando intactos los registros y sus detalles en SQL Server, y bloqueando futuras ediciones sobre una autorización inactiva.
