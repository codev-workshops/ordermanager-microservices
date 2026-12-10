# OrderManager Microservices

GitOps deployment manifests for `codev-workshops/ordermanager-microservices` using Kustomize and ArgoCD.

## Deployment Layout

```
deploy/
├── argocd/
│   ├── kustomization.yaml
│   ├── projects/ordermanager-project.yaml     # AppProject scoping repos and namespaces
│   └── applications/
│       ├── ordermanager-dev.yaml              # Automated sync (prune + selfHeal)
│       └── ordermanager-prod.yaml             # Manual sync (no automated block)
├── base/
│   ├── kustomization.yaml
│   ├── database/                              # PostgreSQL StatefulSet, Services, ConfigMap, Secret, DB migration Sync hook
│   ├── backend-api/                           # .NET API Deployment, Service, ConfigMap
│   └── frontend/                              # Angular/nginx Deployment, Service, ConfigMap, Ingress, PostSync healthcheck hook
└── overlays/
    ├── dev/                                   # ordermanager-dev namespace, dev tags, single replicas
    └── prod/                                  # ordermanager-prod namespace, pinned tags, HA replicas, PDBs, TLS
```

## Sync Waves & Hooks

| Wave | Phase / Hook | Resources |
| ---- | ------------ | --------- |
| `-1` | Sync | ConfigMaps & Secret (`database-config`, `database-secret`, `backend-api-config`, `frontend-nginx-config`) |
| `0` | Sync | `database` StatefulSet (with `pg_isready` startup/readiness/liveness probes) & Services |
| `1` | `Sync` hook (`BeforeHookCreation`) | `db-migration` Job (waits for DB readiness, runs EF Core migrations) |
| `2` | Sync | `backend-api` Deployment (`/health/startup`, `/health/ready`, `/health/live`), Service, prod PDB |
| `3` | Sync | `frontend` Deployment (`/healthz` readiness/liveness), Service, prod PDB |
| `4` | Sync | `ordermanager` Ingress (`/api` -> `backend-api`, `/` -> `frontend`) |
| `5` | `PostSync` hook (`BeforeHookCreation`) | `post-sync-healthcheck` Job (verifies backend and frontend health endpoints) |

## Usage

Apply the ArgoCD `AppProject` and `Application` manifests:

```bash
kubectl apply -k deploy/argocd
```

Validate manifests locally:

```bash
kubectl kustomize deploy/overlays/dev | kubeconform -strict -summary -
kubectl kustomize deploy/overlays/prod | kubeconform -strict -summary -
```

> Note: `deploy/base/database/secret.yaml` contains placeholder values for bootstrap only. Use External Secrets Operator, SealedSecrets, or Vault to manage production credentials.