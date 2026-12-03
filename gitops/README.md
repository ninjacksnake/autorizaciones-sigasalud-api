# SIGASALUD-API — GitOps Repository Structure

Este directorio representa la estructura de configuración declarativa (**GitOps + Kustomize + ArgoCD**) desacoplada del código fuente de la aplicación.

## Estructura

```text
gitops/
├── argocd/
│   ├── application-dev.yaml     # Sync automático hacia namespace sigasalud-dev
│   └── application-prod.yaml    # Sync controlado para namespace sigasalud-prod
└── apps/
    └── sigasalud-api/
        ├── base/                # Manifiestos base compartidos (Deployment, Service, ConfigMap, HPA)
        └── overlays/
            ├── dev/             # Configuración y tag de imagen para desarrollo
            └── prod/            # Réplicas, recursos y configuración para producción
```

## Flujo de despliegue

1. El pipeline CI (`azure-pipelines.yml`) compila, ejecuta las pruebas con cobertura mínima de 80 % y publica la imagen en el registro de contenedores.
2. El stage `UpdateGitOps` actualiza `newTag` en `overlays/dev/kustomization.yaml`.
3. **ArgoCD** detecta el commit en Git y sincroniza el estado del clúster Kubernetes sin necesidad de credenciales de clúster dentro del pipeline de CI.
4. Las credenciales sensibles (`ConnectionStrings__SigaSaludAuthorization`, `Jwt__SecretKey`) se inyectan en el clúster mediante un `Secret` externo (por ejemplo, Sealed Secrets / External Secrets Operator) llamado `sigasalud-api-secrets`.
