# Trackfast - Microservicio de Autenticación (ms-auth)

Microservicio responsable de la identidad y el acceso de Trackfast. Emite tokens
JWT de acceso, gestiona tokens opacos de renovación, cuentas, roles y permisos.
Es la fuente de verdad de las credenciales y del rol con el que el API Gateway y
los demás microservicios autorizan cada operación. Está dirigido al equipo de
desarrollo y operación y, a través de la API, a los supervisores y repartidores.

Este documento describe cómo compilar, probar y ejecutar el microservicio en
local. Los entornos de pruebas, preproducción y producción se detallan en
[docs/proceso/ENTORNOS.md](docs/proceso/ENTORNOS.md).

## Integrantes y roles

| Nombre | Rol en el microservicio |
| --- | --- |
| Gabriel López | Responsable de entornos e integración |
| Mateo Medranda | Responsable de construcción y datos |
| Marcelo Pareja | Responsable de la API y aseguramiento de calidad |

## Requisitos

- SDK de .NET `10.0.x` (último feature band estable instalado), seleccionado en [`global.json`](global.json), con destino
  `net10.0`.
- PostgreSQL local o dockerizado. En desarrollo se espera en `localhost:5432`,
  base `trackfast_auth`.

## Cómo compilar y ejecutar

Desde la carpeta `ms-auth`:

```powershell
dotnet restore Trackfast.Auth.sln
dotnet build Trackfast.Auth.sln --no-restore
dotnet test Trackfast.Auth.sln --no-build
dotnet run --project src/Trackfast.Auth.Api --no-launch-profile -- --environment Development --urls http://localhost:5081
```

- Swagger UI (solo `Development`):
  [http://localhost:5081/swagger/index.html](http://localhost:5081/swagger/index.html)
- Health: `http://localhost:5081/health`

## Seguridad

- Algoritmo: **HS256** con clave simétrica compartida entre `ms-auth`, el
  gateway y `ms-entregas`. La misma clave, emisor (`trackfast`) y audiencia
  (`trackfast-clients`) deben estar configurados en todos.
- El token de acceso dura 15 minutos; el de renovación, 7 días.
- Las contraseñas se guardan con **PBKDF2-SHA256** (120 000 iteraciones, sal
  aleatoria). Nunca se persiste la clave en texto plano.
- Los refresh tokens se guardan únicamente como hash SHA-256.
- Rotación: al renovar se revoca el refresh token anterior y se emite uno nuevo.
- Tipos de secreto: en desarrollo se usa una clave de ejemplo; en `Staging` y
  `Production` se inyecta `Jwt__Key` desde un secreto. La migración a RS256/JWKS
  es un objetivo futuro, no implementado todavía.

## Rutas

| Método | Ruta | Autorización | Operación |
| --- | --- | --- | --- |
| POST | `/api/autenticacion/iniciar-sesion` | Anónima | Emitir tokens |
| POST | `/api/autenticacion/renovar` | Anónima | Rotar tokens |
| POST | `/api/autenticacion/cerrar-sesion` | JWT | Revocar refresh token |
| POST | `/api/autenticacion/validar` | JWT | Devolver identidad y permisos del token |
| GET | `/api/autenticacion/cuentas` | JWT + Administrador | Listar cuentas |
| GET | `/api/autenticacion/cuentas/{id}` | JWT + Administrador | Consultar cuenta |

Los errores controlados se devuelven como `application/problem+json` con el
campo `codigo`:

| Estado | Código | Causa |
| --- | --- | --- |
| 400 | `solicitud.invalida` | Datos o formato inválido |
| 401 | `autenticacion.credenciales_invalidas` | Usuario o clave incorrectos |
| 401 | `autenticacion.refresh_invalido` | Refresh token inválido, revocado o expirado |
| 403 | `autenticacion.cuenta_inactiva` | Cuenta deshabilitada |
| 404 | `cuenta.no_encontrada` | Cuenta inexistente |
| 409 | `regla.negocio` | Conflicto de regla de negocio |

## Modelo de datos

| Tabla | Propósito |
| --- | --- |
| `cuenta` | Credenciales y estado de acceso |
| `rol` | Administrador y Repartidor |
| `permiso` | Permisos granulares (`informacion.clientes`, `entregas.operar`, etc.) |
| `rol_permiso` | Relación N:M entre rol y permiso |
| `refresh_token` | Tokens de renovación hasheados |

El detalle y los diagramas editables se encuentran en
[docs/05-datos/Trackfast_Modelos_Microservicios](../docs/05-datos/Trackfast_Modelos_Microservicios/README.md).

## Datos de prueba

`appsettings.Testing.json` activa `SeedTestingData`. Al iniciar en `Testing`, el
microservicio crea el esquema con EF Core y carga:

| Usuario | Clave | Rol |
| --- | --- | --- |
| `admin` | `Admin123!` | Administrador |
| `repartidor` | `Repartidor123!` | Repartidor |

El esquema de referencia está en
[`seed_postgres.sql`](docs/datos_prueba/seed_postgres.sql). El script es
destructivo y solo debe usarse en pruebas.

## Estructura del proyecto

```
ms-auth/
├── global.json
├── Trackfast.Auth.sln
├── src/Trackfast.Auth.Api/
│   ├── Clients/                 # Integración HTTP y correlación
│   ├── Configuration/           # JWT, PostgreSQL y servicios
│   ├── Controllers/
│   ├── Data/                    # DbContext, configuraciones y seed
│   ├── DTOs/
│   ├── Exceptions/
│   ├── Filters/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   └── Utils/Security/          # Hash de claves, JWT y refresh tokens
├── tests/Trackfast.Auth.Tests/
└── docs/
    ├── api/AUTENTICACION.md
    ├── datos_prueba/seed_postgres.sql
    └── proceso/ENTORNOS.md
```

## Documentación relacionada

- [Contrato de la API de autenticación](docs/api/AUTENTICACION.md)
- [Entornos del microservicio](docs/proceso/ENTORNOS.md)
- [Modelo de datos para PowerDesigner](../../docs/05-datos/Trackfast_Modelos_Microservicios/README.md)


## Pruebas integrales y vínculo del repartidor

El JWT del repartidor incluye `codigoEmpleado`; el seed usa `EMP-1001`, coincidente
con ms-info. El refresh token se guarda como hash, rota al renovarse y queda
invalidado tras consumirse o cerrar sesión. Se usa xmin para impedir dos
renovaciones simultáneas exitosas del mismo token. El access token conserva su
validez hasta expirar; cerrar sesión revoca la renovación, no una lista distribuida
de JWT ya emitidos.

Vea [PRUEBAS_SERVICIOS.md](../docs/proceso/PRUEBAS_SERVICIOS.md).
