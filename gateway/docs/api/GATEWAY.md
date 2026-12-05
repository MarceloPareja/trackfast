# API Gateway - Contrato de entrada

El gateway expone un único origen en `http://localhost:10069` (HTTP) y
`https://localhost:10070` (HTTPS). Todas las rutas son HTTP + JSON y reutilizan
los contratos de cada microservicio.

## Flujo de autenticación

1. El cliente envía `POST /api/autenticacion/iniciar-sesion` sin token.
2. `ms-auth` responde con `accessToken` y `refreshToken`.
3. El cliente envía `Authorization: Bearer <accessToken>` en cada llamada.
4. El gateway valida firma, emisor, audiencia y expiración **localmente** con la
   clave compartida. No hay introspección por llamada ni eventos.
5. La petición se reenvía al servicio destino conservando `Authorization` y
   `X-Correlation-Id`.

## Encabezados

| Encabezado | Obligatorio | Descripción |
| --- | --- | --- |
| `Authorization` | Sí, salvo login y renovación | `Bearer <JWT>` |
| `X-Correlation-Id` | No | Si se omite, el gateway genera uno y lo devuelve |
| `Content-Type` | Sí en POST/PATCH | `application/json` |

## Rutas

| Método | Ruta | Destino | Autorización |
| --- | --- | --- | --- |
| POST | `/api/autenticacion/iniciar-sesion` | ms-auth | Anónima |
| POST | `/api/autenticacion/renovar` | ms-auth | Anónima |
| POST | `/api/autenticacion/cerrar-sesion` | ms-auth | JWT |
| POST | `/api/autenticacion/validar` | ms-auth | JWT |
| GET | `/api/autenticacion/cuentas` | ms-auth | JWT + Administrador |
| GET | `/api/informacion/**` | ms-info | JWT |
| POST | `/api/informacion/**` | ms-info | JWT |
| PATCH | `/api/informacion/**` | ms-info | JWT |
| DELETE | `/api/informacion/**` | ms-info | JWT |
| POST | `/api/entregas/recorridos` | ms-entregas | JWT |
| GET | `/api/entregas/recorridos` | ms-entregas | JWT |
| POST | `/api/entregas` | ms-entregas | JWT |
| GET | `/api/entregas/{id}` | ms-entregas | JWT |
| GET | `/api/entregas/{id}/contexto` | ms-entregas | JWT |
| PATCH | `/api/entregas/{id}/estado` | ms-entregas | JWT |
| POST | `/api/entregas/{id}/incidencias` | ms-entregas | JWT |
| POST | `/api/entregas/{id}/confirmar` | ms-entregas | JWT |
| GET | `/health` | gateway | Anónima |

## Ejemplo

```http
POST /api/entregas/1c0a9de4-8b7b-4c3f-9a5e-2f7d1c6b0a11/estado HTTP/1.1
Host: localhost:10069
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
X-Correlation-Id: 8f1c2e0d9a7b4c6e
Content-Type: application/json

{
  "estado": "En progreso",
  "observaciones": "El repartidor inició el recorrido."
}
```

## Errores del borde

```json
{
  "type": "https://trackfast.local/errores/autenticacion",
  "title": "No autorizado",
  "status": 401,
  "detail": "El token es obligatorio, no es válido o ha expirado.",
  "codigo": "autenticacion.token_invalido"
}
```

| Estado | Significado |
| --- | --- |
| 401 | Token ausente, inválido o expirado |
| 403 | El rol no permite la operación |
| 429 | Límite de 200 solicitudes por minuto excedido |
| 502/503 | El servicio destino no está disponible |

## Configuración de clústeres

| Clúster | Desarrollo | Staging | Producción |
| --- | --- | --- | --- |
| `auth` | `http://localhost:5081/` | `http://ms-auth:8080/` | `http://ms-auth/` |
| `info` | `http://localhost:5080/` | `http://ms-info:8080/` | `http://ms-info/` |
| `entregas` | `http://localhost:5082/` | `http://ms-entregas:8080/` | `http://ms-entregas/` |
