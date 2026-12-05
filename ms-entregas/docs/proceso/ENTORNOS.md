# Entornos del microservicio de entregas

## Perfiles

| Perfil | Uso | Datos |
| --- | --- | --- |
| `Development` | Máquina local | PostgreSQL `trackfast_entregas`; Swagger activo |
| `Testing` | Pruebas automatizadas | `trackfast_entregas_test`; seed activo |
| `Staging` | Preproducción | PostgreSQL en `postgres`; ms-info en `ms-info:8080` |
| `Production` | Operación | PostgreSQL gestionado; ms-info por nombre de servicio |

## Variables de entorno

| Variable | Obligatoria | Descripción |
| --- | --- | --- |
| `ASPNETCORE_ENVIRONMENT` | Sí | Perfil activo |
| `ASPNETCORE_URLS` | No | Por defecto `http://localhost:5082` |
| `ConnectionStrings__Postgres` | Alternativa | Cadena completa; tiene prioridad |
| `POSTGRES_HOST` | Alternativa | Host de PostgreSQL |
| `POSTGRES_PORT` | No | Por defecto `5432` |
| `POSTGRES_DB` | No | Por defecto `trackfast_entregas` |
| `POSTGRES_USER` | No | Por defecto `trackfast` |
| `POSTGRES_PASSWORD` | Sí en Staging/Production | Contraseña de la base |
| `POSTGRES_SSL_MODE` | No | `Prefer` por defecto |
| `Jwt__Key` | Sí | Clave HS256 compartida con ms-auth y gateway |
| `Jwt__Issuer` | No | `trackfast` |
| `Jwt__Audience` | No | `trackfast-clients` |
| `Services__Info__BaseUrl` | No | `http://ms-info:8080` |
| `Services__Info__TimeoutSeconds` | No | `5` |
| `SeedTestingData` | No | `true` solo en `Testing` |

La clave de desarrollo (`clave-solo-desarrollo-trackfast-auth-32`) debe coincidir
con la del gateway y `ms-auth`. En entornos desplegados se inyecta como secreto.

## Orden de resolución de la conexión

1. `ConnectionStrings:Postgres`.
2. Variables `POSTGRES_*`.
3. Sección `Postgres` del perfil activo.

## Dependencias

- **ms-info** es necesaria solo para `GET /api/entregas/{id}/contexto`. El resto
  de operaciones funcionan con la base local.
- La llamada interna no pasa por el gateway y propaga el token del usuario y el
  `X-Correlation-Id`.

## Operación

- `GET /health` responde `200 OK` con el proceso activo.
- Swagger solo se publica en `Development`.
- El seed de `Testing` crea el esquema con EF Core y carga un recorrido, una
  entrega, su historial y una incidencia.
