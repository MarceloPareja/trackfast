# Entornos del microservicio de autenticación

## Perfiles

| Perfil | Uso | Datos |
| --- | --- | --- |
| `Development` | Máquina local | PostgreSQL `trackfast_auth`; Swagger activo |
| `Testing` | Pruebas automatizadas | `trackfast_auth_test`; seed activo |
| `Staging` | Preproducción | PostgreSQL `trackfast_auth` en `postgres` |
| `Production` | Operación | PostgreSQL gestionado; secretos inyectados |

## Variables de entorno

| Variable | Obligatoria | Descripción |
| --- | --- | --- |
| `ASPNETCORE_ENVIRONMENT` | Sí | Perfil activo |
| `ASPNETCORE_URLS` | No | Por defecto `http://localhost:5081` |
| `ConnectionStrings__Postgres` | Alternativa | Cadena completa; tiene prioridad |
| `POSTGRES_HOST` | Alternativa | Host de PostgreSQL |
| `POSTGRES_PORT` | No | Por defecto `5432` |
| `POSTGRES_DB` | No | Por defecto `trackfast_auth` |
| `POSTGRES_USER` | No | Por defecto `trackfast` |
| `POSTGRES_PASSWORD` | Sí en Staging/Production | Contraseña de la base |
| `POSTGRES_SSL_MODE` | No | `Prefer` por defecto |
| `Jwt__Key` | Sí | Clave HS256 (mínimo 32 caracteres) |
| `Jwt__Issuer` | No | `trackfast` |
| `Jwt__Audience` | No | `trackfast-clients` |
| `Jwt__AccessTokenMinutes` | No | `15` |
| `Jwt__RefreshTokenDays` | No | `7` |
| `Services__Info__BaseUrl` | No | `http://ms-info:8080` |
| `SeedTestingData` | No | `true` solo en `Testing` |

La clave de desarrollo (`clave-solo-desarrollo-trackfast-auth-32`) debe coincidir
con la del gateway y `ms-entregas`. En entornos desplegados se reemplaza por un
secreto; el valor nunca se versiona.

## Orden de resolución de la conexión

1. `ConnectionStrings:Postgres`.
2. Variables `POSTGRES_*`.
3. Sección `Postgres` del perfil activo.

## Operación

- `GET /health` responde `200 OK` con el proceso activo.
- Swagger solo se publica en `Development`.
- El seed de `Testing` crea el esquema con EF Core y carga roles, permisos,
  cuentas y tokens de ejemplo.
