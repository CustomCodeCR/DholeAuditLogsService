## [2.1.4] - 2026-12-15

- Align component and native build metadata with coordinated Dhole 7.9.5 recovery; preserve existing application behavior and require CI/staging before production promotion.

## [2.1.3] - 2026-12-14

- Report real Redis consumer and enabled realtime outbox cycle outcomes, including failed events, through the shared worker readiness contract. Reuse native health checks without exposing network ports. CI/staging pending.

## [2.1.2] - 2026-12-13

- Align HTTP/1 and HTTP/2 request header limits with the bounded 128 KiB granular JWT budget used by Gateway and Auth. Retain all existing authorization, realtime and request body limits. CI/staging pending.

## [2.1.1] - 2026-12-13 (reconciliation candidate)

- Preserve master-only exact image deployment, checksum verification, host lease, branch protection and deployment SLO; retain candidate compose preflight lease check. Granular permissions unchanged; CI and staging pending.

## [2.1.0] - 2026-12-12 (partial candidate; not deployable)

- Batch 41: require AuditLogs-specific machine route inventory capability, retain explicit authentication and deny human, legacy, wildcard and conflicting subject claims. Preserve audit reads, Pricing prerequisites, append-only records and outbox behavior. Coordinated Gateway CI and authenticated staging pending.

## [2.0.0] - 2026-12-12 (partial candidate; not deployable)

- Breaking candidate: seven independent audit read scopes for listing, summary, detail and histories. Keep Pricing's existing rate-view prerequisite and immutable audit/outbox behavior. Navigation telemetry and internal route inventory remain unchanged pending cross-service review. Auth and Web coordination required.

## [1.6.4] - 2026-12-01

- Selectively backport hosted exact-image builds, verified artifact download with retry, host lease, dedicated runner and SLO telemetry. Preserve master business baseline and runtime gates.

## [1.6.3] - 2026-12-01

- Offload staging image builds to GitHub-hosted CI, verify exact commit artifacts and retain existing host lease and runtime validation. Candidate only; production unchanged.

## [1.6.2] - 2026-12-01

- Route deployment jobs to the dedicated staging/production runner pools; hold a shared host deployment lease and preserve Docker build cache by removing per-deploy image pruning. Existing runtime, migrations, health and realtime contracts remain unchanged.

## [1.6.1] - 2026-12-01

- Use persistent local base-image and BuildKit cache on automatic staging deployments; refresh upstream base images on manual runs. Bound infrastructure clone and pre-deployment image builds, preserve existing health and migration checks, and record end-to-end 300-second SLO including runner queue when available.

## [1.6.0] - 2026-11-16 (Inventario protegido para API Manager)

- MINOR DH-20261116-API-ROUTES-DEFAULTS-165: expone catálogo runtime de rutas por JWT con integrations.thirdparty.manage; no publica ni habilita operaciones externas.
- Conserva scopes, permisos, seguridad e inventario realtime; oculta endpoints internos y credenciales.

## [1.5.0] - 2026-11-14 (API Manager discovery)

- MINOR: inventario HTTP de AuditLogs protegido por JWT de administrador de integraciones, solo metadatos sin acceso a registros.
- Release Dhole 1.56.0; mantiene auditoría y realtime existentes.

# Changelog

## [1.4.0] - 2026-11-09 (NotificationsHub universal realtime pilot; candidate)

- MINOR: retain existing domain Outbox/REST realtime producer under NotificationsHub-based universal delivery; no shared framework changes.
- Ecosystem candidate 1.14.0 / 16 Dhole repositories, release `rt-20261107-01` in isolated branch `feature/rt-notificationshub-20261109-01`.
- Staging deployment, operational audit and final integration remain pending. Production flags OFF.


## [1.3.6] - 2026-11-08 (Dhole realtime coordinated hardening)

- PATCH 1.13.15 ecosystem release alignment with F2/F6 AOF read-only checks and F10 branch-preservation fix. Service candidate unchanged; realtime flags OFF and gates F6–F10 not formally approved.



## [1.3.5] - 2026-11-08 (F9 review candidate)

- PATCH SemVer global 1.13.14 para excepción F3 en revisión de F9. Mantiene gates formales, flags OFF y prohibición de despliegue hasta verificar staging y durabilidad.



## [1.3.4] - 2026-11-08 (candidato F3)

- Sincronización PATCH de la versión global 1.13.13 correspondiente al ensayo WSS/Traefik de DholeApiGateway; sin nuevas modificaciones funcionales ni despliegue.



## [1.3.3] - 2026-11-08 (F6/F9 staging-audit candidate)

- Sincroniza Dhole Realtime `rt-20261107-01` a versión global `1.13.12` tras incorporar auditoría real de persistencia en staging. PATCH 1.3.2 → 1.3.3; no modifica rutas, eventos, datos, contratos REST ni flags. No se fusiona hasta completar gates formales.



## [1.3.2] - 2026-11-08 (candidato F9, sin publicar)

- Sincroniza release global `rt-20261107-01` a `1.13.11` tras resolver los hallazgos de CI de Config, Reports y Gateway. Bump PATCH de DholeAuditLogsService `1.3.1` a `1.3.2`, sin modificar REST, eventos, precios ni datos; flags realtime OFF y PR F9 aún DRAFT.



## [1.3.1] - 2026-11-08 (candidato F9, sin publicación)

- Sincroniza metadatos de versión global del batch Dhole Realtime `rt-20261107-01` a `1.13.10`; actualización PATCH independiente de DholeAuditLogsService `1.3.0` → `1.3.1`. No cambia contratos REST, datos, lógica de negocio ni flags; requiere gates F0–F8 y CI de SHA final antes de merge.



## [1.3.0] - 2026-11-08 (candidato F6.06, SIN PUBLICAR)

- AuditLogs incorpora Outbox PostgreSQL adicional con migración EF aditiva y mensaje de invalidación mínima por cada evento de auditoría nuevo, en la misma transacción de persistencia.
- Worker separado reintenta envíos fallidos a `dhole.auditlogs.realtime.v1` usando EventId para idempotencia; nunca publica IP, usuario, stacktrace ni snapshots de auditoría.
- Pruebas de contrato y transaccionalidad sobre PostgreSQL real en CI, con flags de release OFF por defecto. Autoridad de lectura sigue en REST auditlogs.
- Componente 1.2.1 → 1.3.0, global candidato 1.13.0; sin merges ni despliegue.


## [1.2.1] - 2026-11-05

- Despliegues push master/develop sin cancelaciones ni aprobaciones manuales.
- Metadatos nativos y validación SemVer actualizados para Dhole.


### Notas conservadas de master


- Actualiza versión SemVer del componente y metadatos del ecosistema Dhole 1.3.1.
- Garantiza despliegues por push en master/develop y preserva las comprobaciones CI.


## [1.2.0] - 2026-11-05

- Incorporates universal Dhole SemVer policy with GitHub Actions checks.
- Synchronizes service assembly metadata with the ecosystem version.
- Adds permanent Codex instructions and coordinated release requirements.
