# Entornos del API Gateway

## Perfiles

| Perfil | Uso | Documentación |
| --- | --- | --- |
| `Development` | Máquina local | Swagger no aplica; health en `10069` |
| `Testing` | Pruebas automatizadas | Clave JWT de pruebas |
| `Staging` | Preproducción | Destinos por nombre de contenedor |
| `Production` | Operación | Destinos por nombre de servicio |

## Variables de entorno

| Variable | Obligatoria | Descripción |
| --- | --- | --- |
| `ASPNETCORE_ENVIRONMENT` | Sí | Perfil activo |
| `ASPNETCORE_URLS` | No | Por defecto `http://localhost:10069` |
| `Jwt__Key` | Sí en Staging/Production | Clave HS256 compartida con ms-auth (mínimo 32 caracteres) |
| `Jwt__Issuer` | No | Por defecto `trackfast` |
| `Jwt__Audience` | No | Por defecto `trackfast-clients` |
| `Cors__AllowedOrigins__0..n` | No | Orígenes permitidos |

`appsettings.Development.json` contiene una clave **solo de desarrollo**:
`clave-solo-desarrollo-trackfast-auth-32`. Debe coincidir exactamente con la de
`ms-auth` y `ms-entregas`. Nunca debe usarse en Staging o Production.

## Clústeres por perfil

- `Development`: `localhost:5081`, `localhost:5080`, `localhost:5082`.
- `Staging`: `ms-auth:8080`, `ms-info:8080`, `ms-entregas:8080`.
- `Production`: `ms-auth`, `ms-info`, `ms-entregas`.

## Operación

- `GET /health` responde `200 OK` mientras el proceso esté activo.
- El límite de tasa es de 200 solicitudes por minuto con cola de 20.
- `X-Correlation-Id` se devuelve siempre y se propaga a los servicios.
- Los logs incluyen el `CorrelationId` como propiedad de ámbito.
