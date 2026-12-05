# API de Autenticación - Contrato

Base local: `http://localhost:5081` (directo) o `http://localhost:10069` (a través
del gateway). Todas las peticiones usan JSON.

## Iniciar sesión

`POST /api/autenticacion/iniciar-sesion` — anónima.

```http
POST /api/autenticacion/iniciar-sesion HTTP/1.1
Content-Type: application/json

{
  "usuario": "repartidor",
  "clave": "Repartidor123!"
}
```

Respuesta `200 OK`:

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "A1B2C3D4E5F6...",
  "tokenType": "Bearer",
  "expiraEnSegundos": 900
}
```

Errores: `401` con `codigo = autenticacion.credenciales_invalidas`, `403` con
`autenticacion.cuenta_inactiva`, `400` con `solicitud.invalida`.

## Renovar tokens

`POST /api/autenticacion/renovar` — anónima. Rota el refresh token: el anterior
queda revocado y se devuelve un par nuevo.

```json
{
  "refreshToken": "A1B2C3D4E5F6..."
}
```

Errores: `401` con `autenticacion.refresh_invalido` si el token no existe, está
revocado o expiró.

## Cerrar sesión

`POST /api/autenticacion/cerrar-sesion` — requiere `Authorization: Bearer`.

```json
{
  "refreshToken": "A1B2C3D4E5F6..."
}
```

Respuesta `204 No Content`. Si el token ya estaba revocado o no existe, la
operación es idempotente y también responde `204`.

## Validar token

`POST /api/autenticacion/validar` — requiere `Authorization: Bearer`. El gateway
no necesita llamar a este endpoint en cada petición: valida localmente. Se ofrece
para clientes que quieran conocer la identidad y los permisos del token.

```json
{
  "valido": true,
  "idCuenta": "0f8fad5b-d9cb-469f-a165-70867728950e",
  "usuario": "repartidor",
  "rol": "Repartidor",
  "permisos": [
    "entregas.confirmar",
    "entregas.operar"
  ]
}
```

## Cuentas

`GET /api/autenticacion/cuentas` y
`GET /api/autenticacion/cuentas/{id}` requieren rol `Administrador`.

```json
[
  {
    "id": "0f8fad5b-d9cb-469f-a165-70867728950e",
    "usuario": "admin",
    "correo": "admin@trackfast.local",
    "rol": "Administrador",
    "activa": true,
    "codigoEmpleadoRef": null,
    "ultimoInicioSesion": "2026-12-04T18:32:10Z"
  }
]
```

## Claims del token

| Claim | Contenido |
| --- | --- |
| `sub` | Identificador de la cuenta |
| `unique_name` | Nombre de usuario |
| `role` | Nombre del rol |
| `permiso` | Un claim por permiso |
| `jti` | Identificador único del token |

## Códigos de error

| Estado | `codigo` |
| --- | --- |
| 400 | `solicitud.invalida` |
| 401 | `autenticacion.credenciales_invalidas` |
| 401 | `autenticacion.refresh_invalido` |
| 403 | `autenticacion.cuenta_inactiva` |
| 404 | `cuenta.no_encontrada` |
| 409 | `regla.negocio` |
