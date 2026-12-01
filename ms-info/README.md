# Trackfast - Microservicio de Información (ms-info)

Microservicio responsable de la información central de Trackfast: el registro y
perfilado de clientes, paquetes y repartidores. Resuelve la necesidad de contar
con una fuente única y validada de los datos del dominio, de modo que los demás
servicios (entregas, mapa y autenticación) y las interfaces web y móvil trabajen
sobre la misma información. Está dirigido al equipo de desarrollo y operación de
Trackfast y, a través de la API, a los supervisores, repartidores y clientes del
sistema.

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

- SDK de .NET `10.0.302`, fijado en [`global.json`](global.json). El runtime por
  sí solo no permite compilar.
- PostgreSQL local para los datos transaccionales. En desarrollo se espera en
  `localhost:5432`, base `trackfast`.
- Docker, únicamente cuando se ejecuten las pruebas de persistencia con
  `Testcontainers.PostgreSql`.
- Opcional: un cliente HTTP o el navegador para probar la API.

La preparación detallada de la máquina y las herramientas se encuentra en
[ENTORNOS.md](docs/proceso/ENTORNOS.md).

## Cómo compilar y ejecutar

Todos los comandos se ejecutan desde la carpeta `ms-info`:

```powershell
dotnet restore Trackfast.Info.sln
dotnet build Trackfast.Info.sln --no-restore
dotnet test Trackfast.Info.sln --no-build
dotnet run --project src/Trackfast.Info.Api --no-launch-profile -- --environment Development --urls http://localhost:5080
```

La API queda disponible en `http://localhost:5080`.

- Swagger UI: [http://localhost:5080/swagger/index.html](http://localhost:5080/swagger/index.html)
- Documento OpenAPI: [http://localhost:5080/swagger/v1/swagger.json](http://localhost:5080/swagger/v1/swagger.json)

Swagger se habilita únicamente en el entorno `Development`. En `Testing`,
`Staging` y `Production` la documentación no se expone.


## Módulos

### Cliente (en construcción)

El módulo cuenta con el modelo de dominio, los DTO de entrada y salida, las
validaciones de cédula, celular y ubicación, el repositorio y el mapeo a la tabla
`clientes`. El controlador que expone la API todavía no está implementado, por lo
que las siguientes rutas son las previstas y aún no responden:

| Método | Ruta | Operación |
| --- | --- | --- |
| GET | `/api/clientes` | Listar clientes |
| GET | `/api/clientes/{id}` | Consultar un cliente |
| POST | `/api/clientes` | Registrar un cliente |
| PUT | `/api/clientes/{id}` | Actualizar un cliente |
| PATCH | `/api/clientes/{id}/baja` | Dar de baja lógica a un cliente |
| POST | `/api/clientes/{id}/verificar-codigo` | Verificar el código de identidad (CU15) |

Las rutas definitivas se documentarán en Swagger al implementar el controlador.

## Entornos

Los perfiles `Development`, `Testing`, `Staging` y `Production` se seleccionan
con `ASPNETCORE_ENVIRONMENT`. La configuración común vive en `appsettings.json`
y cada perfil en `appsettings.{Perfil}.json`.

La definición completa, los responsables y las variables de entorno están en:

- [Entornos del microservicio](docs/proceso/ENTORNOS.md)
- [Entornos generales de Trackfast](../docs/proceso/ENTORNOS.md)
