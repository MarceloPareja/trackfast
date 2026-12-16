# Trackfast - API Gateway

Punto de entrada único para las interfaces web y móvil de Trackfast. El gateway
recibe las peticiones HTTP, valida el token JWT emitido por `ms-auth`, aplica
límites de tasa y CORS, y enruta cada solicitud al microservicio correspondiente
con **YARP (Yet Another Reverse Proxy)**. No usa una arquitectura orientada a
eventos: toda la integración es HTTP síncrona.

Los servicios destino son:

| Ruta pública | Microservicio | Puerto local del servicio |
| --- | --- | --- |
| `/api/autenticacion/**` | `ms-auth` | `5081` |
| `/api/informacion/**` | `ms-info` | `5080` |
| `/api/entregas/**` | `ms-entregas` | `5082` |

El gateway se publica en los puertos `10069` (HTTP) y `10070` (HTTPS).

## Integrantes y roles

| Nombre | Rol en el microservicio |
| --- | --- |
| Gabriel López | Responsable de entornos e integración |
| Mateo Medranda | Responsable de construcción y datos |
| Marcelo Pareja | Responsable de la API y aseguramiento de calidad |

## Requisitos

- SDK de .NET `10.0.x` (último feature band estable instalado), seleccionado en [`global.json`](global.json), con destino
  `net10.0`.
- Los microservicios `ms-auth`, `ms-info` y `ms-entregas` deben estar activos en
  los puertos configurados en `appsettings.Development.json`.

## Cómo compilar y ejecutar

Desde la carpeta `gateway`:

```powershell
dotnet restore Trackfast.Gateway.sln
dotnet build Trackfast.Gateway.sln --no-restore
dotnet test Trackfast.Gateway.sln --no-build
dotnet run --project src/Trackfast.Gateway --no-launch-profile -- --environment Development --urls http://localhost:10069
```

El health check queda disponible en `http://localhost:10069/health`.

## Rutas y validación JWT

`appsettings.json` declara las rutas y clústeres de YARP:

| Ruta | Autorización | Notas |
| --- | --- | --- |
| `POST /api/autenticacion/iniciar-sesion` | Anónima | Orden `-2` |
| `POST /api/autenticacion/renovar` | Anónima | Orden `-1` |
| `/api/autenticacion/{**catch-all}` | JWT | Cerrar sesión, validar, cuentas |
| `/api/informacion/{**catch-all}` | JWT | Datos maestros |
| `/api/entregas/{**catch-all}` | JWT | Operación logística |

La validación se hace **en el borde** con `Microsoft.AspNetCore.Authentication.JwtBearer`
y una clave simétrica compartida con `ms-auth` (HS256). El gateway no consulta
a `ms-auth` en cada petición ni publica eventos. Los servicios destino también
validan el token localmente. Las llamadas internas entre microservicios no pasan
por el gateway.

Los rechazos se devuelven como `application/problem+json`:

| Estado | Código | Causa |
| --- | --- | --- |
| 401 | `autenticacion.token_invalido` | Token ausente, inválido o expirado |
| 403 | `autenticacion.permiso_denegado` | Rol insuficiente |
| 429 | — | Límite de tasa excedido |

## Comportamiento transversal

- **CORS:** política `Frontend`; en desarrollo permite `http://localhost:5173` y
  `http://10.0.2.2:10069`.
- **Rate limiting:** ventana fija de 200 solicitudes por minuto, cola de 20.
- **Correlación:** `CorrelationIdMiddleware` propaga `X-Correlation-Id` hacia los
  servicios y lo devuelve al cliente; si no llega, usa el `TraceId` actual.
- **Health:** `GET /health` sin autenticación.

## Entornos

Los perfiles `Development`, `Testing`, `Staging` y `Production` se seleccionan con
`ASPNETCORE_ENVIRONMENT`. En `Staging` y `Production` los clústeres apuntan a los
nombres de servicio de Docker/Kubernetes y la clave JWT se inyecta con
`Jwt__Key` o un secreto. La definición completa está en
[ENTORNOS.md](docs/proceso/ENTORNOS.md).

## Estructura del proyecto

```
gateway/
├── global.json
├── Trackfast.Gateway.sln
├── src/Trackfast.Gateway/
│   ├── Configuration/JwtOptions.cs
│   ├── Middleware/CorrelationIdMiddleware.cs
│   ├── Program.cs
│   └── appsettings*.json
├── tests/Trackfast.Gateway.Tests/
└── docs/
    ├── api/GATEWAY.md
    └── proceso/ENTORNOS.md
```

## Documentación relacionada

- [Contrato y ejemplos del gateway](docs/api/GATEWAY.md)
- [Entornos del gateway](docs/proceso/ENTORNOS.md)
- [Propuesta de arquitectura](../../docs/04-propuestas/Propuesta_Arquitectura_Sistema.md)


## Ubicación y enlaces públicos

`/api/mapa/{**catch-all}` se enruta a ms-mapa y exige JWT. Tienen prioridad las
rutas públicas de lectura `/api/mapa/seguimiento/{codigo}` y
`/api/entregas/rastreo/{codigo}`. Su acceso depende del código aleatorio del enlace;
las operaciones de los servicios mantienen su propia autorización.

El script de Testing usa gateway en `localhost:5084`; la configuración individual
histórica puede usar `10069`. Vea [PRUEBAS_SERVICIOS.md](../docs/proceso/PRUEBAS_SERVICIOS.md).
