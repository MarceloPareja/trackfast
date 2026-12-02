# Entornos del microservicio de Información

Este documento aplica los [entornos generales de Trackfast](../../../docs/proceso/ENTORNOS.md) al microservicio `ms-info`, responsable de la información de clientes, paquetes y repartidores. El primer módulo previsto es Cliente.

## Preparación del esqueleto

- SDK .NET `10.0.302`, fijado en [`global.json`](../../global.json), con actualizaciones de parche dentro de la misma banda del SDK.
- API de ASP.NET Core para `net10.0`, organizada en controladores, servicios, repositorios, modelos, DTO, excepciones, configuración y acceso a datos.
- Namespace base `ec.edu.espe.trackfast`, según la hoja de decisiones. Las clases de cada capa usarán namespaces derivados, como `ec.edu.espe.trackfast.Controllers`; el proyecto de pruebas utiliza `ec.edu.espe.trackfast.Tests`.
- DataAnnotations y las APIs de validación incluidas en ASP.NET Core para las validaciones de entrada, registradas mediante `AddValidation()`.
- Entity Framework Core y Npgsql para PostgreSQL, la base relacional de este servicio.
- `Testcontainers.PostgreSql` en el proyecto de pruebas para levantar PostgreSQL aislado y comprobar el servicio y el controlador de Cliente. Su ejecución requiere Docker en funcionamiento.

## Verificación inicial

Desde la carpeta `ms-info`:

```powershell
dotnet restore Trackfast.Info.sln
dotnet build Trackfast.Info.sln --no-restore
dotnet test Trackfast.Info.sln --no-build
dotnet run --project src/Trackfast.Info.Api --no-launch-profile -- --environment Development --urls http://localhost:5080
```

Con la API iniciada, la interfaz Swagger UI está en [http://localhost:5080/swagger/index.html](http://localhost:5080/swagger/index.html) y el documento OpenAPI en [http://localhost:5080/swagger/v1/swagger.json](http://localhost:5080/swagger/v1/swagger.json). Ambos se habilitan únicamente en `Development` y documentan las operaciones del [módulo Cliente](../api/CLIENTES.md).

Las pruebas de documentación comprueban el arranque sin acceder a una base de datos. Las pruebas de Cliente usan una base PostgreSQL temporal, crean su esquema, ejecutan las peticiones y eliminan el contenedor al terminar. Esta configuración de pruebas no modifica las bases de datos locales de desarrollo.

## Configuración por entorno

Se conservan los nombres `Development`, `Testing`, `Staging` y `Production` del documento general. Los perfiles están implementados en `appsettings.Development.json`, `appsettings.Testing.json`, `appsettings.Staging.json` y `appsettings.Production.json`. La configuración común queda en `appsettings.json` sin credenciales, y los nombres de las variables se documentan en el `.env.example` de la raíz del repositorio. En preproducción y producción las cadenas de conexión y claves se inyectan como variables de entorno o secretos.

### Conexión a PostgreSQL

La cadena se resuelve con este orden de prioridad:

1. `ConnectionStrings:Postgres`, que puede inyectarse con `ConnectionStrings__Postgres`.
2. Variables `POSTGRES_HOST`, `POSTGRES_PORT`, `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD` y `POSTGRES_SSL_MODE`.
3. Sección `Postgres` del perfil activo.

Cada perfil define los valores no secretos:

| Perfil | Host | Base | Usuario |
| --- | --- | --- | --- |
| `Development` | `localhost` | `trackfast` | `trackfast` |
| `Testing` | `localhost` | `trackfast_test` | `trackfast` |
| `Staging` | `postgres` | `trackfast` | `trackfast` |
| `Production` | `postgres` | `trackfast` | `trackfast` |

`postgres` es el nombre previsto del servicio en Docker Compose. La contraseña se inyecta con `POSTGRES_PASSWORD` o con `ConnectionStrings__Postgres`; no se versiona.

### Datos de prueba en Testing

El perfil `Testing` tiene `SeedTestingData=true`. Al iniciar, el microservicio ejecuta el script completo [`seed_postgres.sql`](../datos_prueba/seed_postgres.sql), que elimina y recrea las tablas con:

- 11 clientes: los 8 de volumen y los 3 de `DECISIONES.md`.
- Roles, permisos, cuentas, repartidores, paquetes, recorridos, entregas, estados e incidencias.

El script es destructivo y solo se ejecuta en `Testing`. En `Development`, `Staging` y `Production` el esquema debe crearse con migraciones o con una carga controlada. Para desactivar el seeding, configura `SeedTestingData=false`.

Las pruebas de integración levantan un PostgreSQL aislado y establecen `SeedTestingData=false` para controlar su propio esquema y sus datos. Las pruebas del inicializador ejecutan el mismo script embebido y verifican los conteos de todas las tablas.
