# Entornos del microservicio de Información

Este documento aplica los [entornos generales de Trackfast](../../../docs/proceso/ENTORNOS.md) al microservicio `ms-info`, responsable de la información de clientes, paquetes y repartidores. El primer módulo previsto es Cliente.

## Preparación del esqueleto

- SDK .NET `10.0.302`, fijado en [`global.json`](../../global.json), con actualizaciones de parche dentro de la misma banda del SDK.
- API de ASP.NET Core para `net10.0`, organizada en controladores, servicios, repositorios, modelos, DTO, excepciones, configuración y acceso a datos.
- Namespace base `ec.edu.espe.trackfast`, según la hoja de decisiones. Las clases de cada capa usarán namespaces derivados, como `ec.edu.espe.trackfast.Controllers`; el proyecto de pruebas utiliza `ec.edu.espe.trackfast.Tests`.
- DataAnnotations y las APIs de validación incluidas en ASP.NET Core para las futuras validaciones de entrada, registradas mediante `AddValidation()`.
- Entity Framework Core y Npgsql para PostgreSQL, la base relacional de este servicio.
- `Testcontainers.PostgreSql` en el proyecto de pruebas para preparar PostgreSQL aislado cuando se implementen las pruebas de persistencia. Su ejecución requerirá Docker.

## Verificación inicial

Desde la carpeta `ms-info`:

```powershell
dotnet restore Trackfast.Info.sln
dotnet build Trackfast.Info.sln --no-restore
dotnet test Trackfast.Info.sln --no-build
dotnet run --project src/Trackfast.Info.Api --no-launch-profile -- --environment Development --urls http://localhost:5080
```

Con la API iniciada, la interfaz Swagger UI está en [http://localhost:5080/swagger/index.html](http://localhost:5080/swagger/index.html) y el documento OpenAPI en [http://localhost:5080/swagger/v1/swagger.json](http://localhost:5080/swagger/v1/swagger.json). Ambos se habilitan únicamente en `Development`. El esqueleto todavía no expone operaciones del CRUD.

La comprobación inicial cubre el arranque y la documentación de la API sin conectarse a una base de datos. Los paquetes de persistencia están incorporados; el contexto, las entidades, los repositorios y sus pruebas se desarrollarán con el módulo Cliente.

## Configuración por entorno

Se conservan los nombres `Development`, `Testing`, `Staging` y `Production` del documento general. Los perfiles están implementados en `appsettings.Development.json`, `appsettings.Testing.json`, `appsettings.Staging.json` y `appsettings.Production.json`. La configuración común queda en `appsettings.json` sin credenciales, y los nombres de las variables se documentan en el `.env.example` de la raíz del repositorio. En preproducción y producción las cadenas de conexión y claves se inyectan como variables de entorno o secretos.
