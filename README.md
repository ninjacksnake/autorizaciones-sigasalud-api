# SIGASALUDAPI

## Aplicacion dedicada a la autorizacion de sercivios de salud

  Esta permite registrar, consultar, editar y eliminar(soft) autorizaciones medicas, administrar sus servicios asociados y calcular los montos correspondientes a cada participante (El cual es un tipo de gestor de autorizaciones).

## Features

- Creacion de autorizaciones medicas.
- Actualizacion de autorizaciones medicas.
- Consulta de autorizaciones medicas.
- Consoluta detallada de Autorizaciones medicas por (ID,
    codigo).
- Eliminacion de autorizaciones medicas (soft, IsActive).

## Entidades

- Autorizaciones (Authorizations)
- AutorizacionDetalles (AuthorizationDetails)
- Afiliados (Affiliates)
- Intermediarios (Broker)
- Prestadores  
- Contratantes (contractors)
- TiposPrestadores ()
- Tipos
- Servicios
  
## Reglas de negocio

- Toda autorización deberá contener al menos un servicio
  asociado.
- Cada servicio tendrá un monto reclamado.
- La ARS cubrirá el 70 % del monto reclamado y el afiliado
  asumirá el 30 % restante.
- Los montos deberán ser consistentes y no podrán ser negativos.
- No podrán registrarse autorizaciones asociadas a entidades
  inexistentes.
- Las autorizaciones inactivadas deberán conservarse para fines
  históricos.
- Las operaciones deberán mantener la consistencia de la
  información, incluso cuando ocurran errores o solicitudes simultáneas.
- No deberán generarse autorizaciones duplicadas como
  consecuencia de solicitudes repetidas.
- La solución deberá permitir modificar en el futuro las reglas
  de distribución de montos sin requerir cambios extensivos.

## Tecnologias utilizadas

  .Net 10
  Entity Framework Core
  SQL Server
  Fluent Validation
  Docker
  kubernetes

## Arquitectura

    Arquitectura Limpia:
    ASP.Net core  Para la Api
    Controladores - Middleware - Jwt - OpenApi

    Aplicación:
    CQRS - MediatR - Validators - UseCases

    InfraEstrtura:
    EF Core - SQl Server - JWT - Messaging - Observability

    SQL Server
    Persistencia - Transacciones.

## Estructura

    SIGASALUD-API/
    │
    ├── src/
    │   ├── SigaSaludAutorizacion.Api/
    │   │   ├── Controllers/
    │   │   ├── Middleware/
    │   │   ├── Extensions/
    │   │   └── Program.cs
    │   │
    │   ├── SigaSaludAutorizacion.Application/
    │   │   ├── Abstractions/
    │   │   ├── Features/
    │   │   │   └── Authorizations/
    │   │   │       ├── Commands/
    │   │   │       ├── Queries/
    │   │   │       └── DTOs/
    │   │   ├── Behaviors/
    │   │   └── DependencyInjection.cs
    │   │
    │   ├── SigaSaludAutorizacion.Domain/
    │   │   ├── Entities/
    │   │   ├── Enums/
    │   │   ├── ValueObjects/
    │   │   ├── Events/
    │   │   └── Exceptions/
    │   │
    │   └── SigaSaludAutorizacion.Infrastructure/
    │       ├── Persistence/
    │       │   ├── Context/
    │       │   ├── Configurations/
    │       │   ├── Migrations/
    │       │   └── Seed/
    │       ├── Repositories/
    │       ├── Messaging/
    │       └── DependencyInjection.cs
    │
    ├── tests/
    │   ├── SigaSaludAutorizacion.Domain.Tests/
    │   ├── SigaSaludAutorizacion.Infrastructure.Tests/
    │   ├── SigaSaludAutorizacion.Application.Tests/
    │   ├── SigaSaludAutorizacion.Api.Tests/
    │   └── SigaSaludAutorizacion.Architecture.Tests/
    │
    ├── docker-compose.yml
    ├── Dockerfile
    ├── .gitignore
    └── SigaSaludAutorizaciones.sln

## Metdologia

    TDD ( RED - GREEN - REFACTOR )
    DDD

## Modelo de Dominio (TDD)

## Caso 1 ( Autorizacion - Detalle. )

     Autorizaciones --> DetallesDeAutorizacion.

     ARS = 70%
     AFILIADO = 30%
     TOTAL = 100%

## Entidades de Dominio

    Affiliate
    Provider
    ProviderType
    Broker
    Contractor
    ServiceType
    
  
## Reglas de negocio (Pruebas)

    1- Una autorizacion no puede crearse sin detalles(servicios), pero debe estar abierta a recibir mas servicios despues de creada.
    2- Una autorizacion debe tener un porcentaje del 30% asumida por el cliente y 70% por la aseguradora.
    3- Una autorizacion debe tener un estado de Activacion (IsActive), los registros no se eliminan.
    4- Los montos no pueden ser negativos, pero que pasa si son 0, se dejara permitido por el momento.

## Diseño DB (plan)

    * Un contratante puede tener muchos afiliados.
    * Un intermediario puede gestionar muchos afiliados.
    * Un afiliado puede tener muchas autorizaciones.
    * Un prestadorpuede recibir muchas autorizaciones.
    * Una autorizacion tiene uno o varios detalles.
    * Un tipo de servicio puede aparecer en muchos detalles.
    
## Identidad, Autenticacion y Seguridad

    - Usuario / Cliente Api
      |____> Envia Credenciales o Jwt
    - ASP.NET Core Autenticacion Middleware
      |____> Valida firma, emisor, audiencia y expiracion del JWT
    - Authorization Middleware
      |____> Comprueba roles, permisos y politicas
    - API -> Application -> Domain
      |____> Ejecuta el caso de uso permitido.

## User-Roles
|     Rol.     |             Responsabilidad.             |
|--------------|------------------------------------------|
|Administrador | Administrador de usuarios y configuracion |
|MedicalAuditor|    Revisar y gestionar autorizaciones    |
|   Operator   |     Crear y consultar autorizaciones     |
|   Usuario    |  Consultar informacion sin modificarla   |

