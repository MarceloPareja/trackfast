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

- SDK de .NET `10.0.x` (último feature band estable instalado), seleccionado en [`global.json`](global.json). El runtime por
  sí solo no permite compilar.
- PostgreSQL local o dockerizado para los datos transaccionales. En desarrollo
  se espera en `localhost:5432`, base `trackfast`.
- Docker, únicamente cuando se ejecuten las pruebas de persistencia con
  `Testcontainers.PostgreSql`.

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

### Configuración de PostgreSQL

La conexión se resuelve en este orden:

1. `ConnectionStrings:Postgres`.
2. Variables `POSTGRES_HOST`, `POSTGRES_PORT`, `POSTGRES_DB`, `POSTGRES_USER`,
   `POSTGRES_PASSWORD` y `POSTGRES_SSL_MODE`.
3. Sección `Postgres` del perfil activo.

Los perfiles `Staging` y `Production` apuntan al host `postgres`, nombre previsto
del servicio en Docker Compose. La contraseña no se versiona: se inyecta con
`POSTGRES_PASSWORD` o con la cadena completa en `ConnectionStrings__Postgres`.

### Datos de prueba en Testing

`appsettings.Testing.json` tiene `"SeedTestingData": true`. Al iniciar en
`Testing`, el microservicio ejecuta el script
[`seed_postgres.sql`](docs/datos_prueba/seed_postgres.sql) embebido y recrea
todas las tablas con los datos de prueba:

- 11 clientes: los 8 de volumen y los 3 definidos en `DECISIONES.md`.
- Roles, permisos, cuentas, repartidores, paquetes, recorridos, entregas,
  estados e incidencias.

El script es destructivo y **solo se ejecuta en `Testing`**. En `Development`,
`Staging` y `Production` el esquema debe crearse con migraciones o una carga
controlada. Para desactivarlo, establece `SeedTestingData=false`.

## Módulos

### Cliente

El módulo cuenta con el modelo de dominio, los DTO de entrada y salida, las
validaciones de cédula, celular y ubicación, el repositorio, el servicio y el
controlador. Rutas disponibles:

| Método | Ruta | Operación |
| --- | --- | --- |
| GET | `/api/informacion/clientes` | Listar clientes |
| GET | `/api/informacion/clientes/{id}` | Consultar un cliente por id |
| GET | `/api/informacion/clientes/{cedula}` | Consultar un cliente por cédula |
| POST | `/api/informacion/clientes` | Registrar un cliente |
| PATCH | `/api/informacion/clientes/{id}` | Actualizar un cliente |
| DELETE | `/api/informacion/clientes/{id}` | Eliminar un cliente |
| POST | `/api/informacion/clientes/{id}/verificar` | Verificar el código de identidad (CU15) |

Los errores controlados se devuelven como `application/problem+json` con el
campo `codigo`:

| Estado | Código | Causa |
| --- | --- | --- |
| 400 | `solicitud.invalida` | Datos o formato inválido |
| 404 | `cliente.no_encontrado` | Cliente inexistente |
| 409 | `cliente.cedula_duplicada` | Cédula registrada |
| 409 | `cliente.celular_duplicado` | Celular registrado |
| 409 | `cliente.codigo_duplicado` | Código de identificación no único |

## Entornos

Los perfiles `Development`, `Testing`, `Staging` y `Production` se seleccionan
con `ASPNETCORE_ENVIRONMENT`. La configuración común vive en `appsettings.json`
y cada perfil en `appsettings.{Perfil}.json`.

La definición completa, los responsables y las variables de entorno están en:

- [Entornos del microservicio](docs/proceso/ENTORNOS.md)
- [Entornos generales de Trackfast](../docs/proceso/ENTORNOS.md)


## Paquetes, repartidores y acceso

Las rutas de información requieren JWT emitido por ms-auth. Crear, modificar,
eliminar y listar datos maestros exige Administrador/Supervisor. Los servicios
internos propagan la identidad JWT del operador para consultar por ID y verificar
el QR del cliente. La clave JWT compartida se configura con `Jwt__Key`.

- `/api/informacion/repartidores`: GET paginado y POST; `/{id}`: GET, PUT y DELETE.
- `/api/informacion/repartidores/codigo/{codigo}`: resuelve el empleado de la cuenta.
- `/api/informacion/paquetes`: GET paginado y POST; `/{id}`: GET, PUT y DELETE.
- Paginación: `pagina=1&limite=50`; máximo 200. Repartidores validan cédula, celular,
  correo, código único y capacidad entre 1 y 1000. Paquetes requieren cliente
  existente, descripción y detalle; la guía se genera en el servidor.
- El estado operativo del paquete pertenece a ms-entregas; no se duplica aquí.

Pruebas integrales: [PRUEBAS_SERVICIOS.md](../docs/proceso/PRUEBAS_SERVICIOS.md).
