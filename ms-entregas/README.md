# Trackfast - Microservicio de Entregas (ms-entregas)

Microservicio responsable de la operación logística: recorridos diarios de los
repartidores, entregas, cambios de estado, incidencias y confirmación con código.
Es el dueño del estado operativo de la entrega y del historial de estados del
paquete. Los datos maestros de clientes, paquetes y repartidores permanecen en
`ms-info` y se consultan por HTTP síncrono; no se usan eventos.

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
  base `trackfast_entregas`.
- `ms-info` activo en `http://localhost:5080` para las consultas de contexto.

## Cómo compilar y ejecutar

Desde la carpeta `ms-entregas`:

```powershell
dotnet restore Trackfast.Entregas.sln
dotnet build Trackfast.Entregas.sln --no-restore
dotnet test Trackfast.Entregas.sln --no-build
dotnet run --project src/Trackfast.Entregas.Api --no-launch-profile -- --environment Development --urls http://localhost:5082
```

- Swagger UI (solo `Development`):
  [http://localhost:5082/swagger/index.html](http://localhost:5082/swagger/index.html)
- Health: `http://localhost:5082/health`

## Rutas

| Método | Ruta | Operación |
| --- | --- | --- |
| POST | `/api/entregas/recorridos` | Crear un recorrido diario |
| GET | `/api/entregas/recorridos` | Listar por repartidor y/o fecha |
| GET | `/api/entregas/recorridos/{id}` | Consultar un recorrido |
| DELETE | `/api/entregas/recorridos/{id}` | Eliminar un recorrido |
| POST | `/api/entregas` | Crear una entrega asignada |
| GET | `/api/entregas/{id}` | Consultar una entrega |
| GET | `/api/entregas/{id}/contexto` | Entrega + cliente + paquete + repartidor desde ms-info |
| PATCH | `/api/entregas/{id}/estado` | Cambiar el estado de la entrega |
| POST | `/api/entregas/{id}/incidencias` | Reportar una incidencia |
| POST | `/api/entregas/{id}/confirmar` | Confirmar con el QR/código del cliente asignado |

Las rutas operativas requieren `Authorization: Bearer <JWT>`. `GET /api/entregas/rastreo/{codigo}` es público por enlace confidencial.

Crear recorridos/entregas e informes exige Administrador o Supervisor. Un repartidor solo consulta y opera sus propias entregas. La asignación valida referencias, disponibilidad, capacidad y paquete único activo; las asignaciones concurrentes se serializan por repartidor. Solo puede haber un destino en progreso o retrasado por repartidor.

También existen `GET /api/entregas` (filtros y paginación de 1 a 200), `GET /api/entregas/informe` y `GET /api/entregas/rastreo/{codigo}` (turno e incidencias públicas). La confirmación consulta `POST /api/informacion/clientes/{id}/verificar`; no acepta el código interno de entrega. El PATCH genérico no permite completar la entrega.

La guía de pruebas de todos los servicios, Postman y JMeter está en [PRUEBAS_SERVICIOS.md](../docs/proceso/PRUEBAS_SERVICIOS.md).

## Máquina de estados

```
Asignada ──▶ En progreso ◀──▶ Retrasada
   │             │                │
   │             ├──▶ Completada ◀─┤
   ▼             ▼                ▼
Cancelada     Cancelada         Cancelada
```

| Estado | Significado |
| --- | --- |
| `Asignada` | Creada y asignada a un recorrido |
| `En progreso` | El repartidor inició el trayecto |
| `Retrasada` | Se reportó una incidencia; sigue en curso |
| `Completada` | Confirmada con el código del cliente |
| `Cancelada` | Anulada antes de completarse |

Las transiciones se validan en `EstadoEntregaValidator`; una transición inválida
devuelve `409` con `codigo = entrega.estado_invalido`. Al cambiar de estado se
registra el historial en `estado_entrega` y, si el estado del paquete cambia, en
`estado_paquete`.

## Integración con ms-info

`InfoClient` es un cliente HTTP tipado que consulta:

- `GET /api/informacion/clientes/{id}`
- `GET /api/informacion/paquetes/{id}`
- `GET /api/informacion/repartidores/{id}`

La llamada interna **no pasa por el gateway**. Se propagan `Authorization` y
`X-Correlation-Id` con `DelegatingHandler`. Se aplica resiliencia estándar: dos
reintentos, intento de 3 s y total de 10 s. Si `ms-info` no está disponible,
`/contexto` responde `503` con `codigo = servicio.info_no_disponible`.

## Errores controlados

Todos se devuelven como `application/problem+json` con el campo `codigo`:

| Estado | Código | Causa |
| --- | --- | --- |
| 400 | `solicitud.invalida` | Datos o estado desconocido |
| 400 | `entrega.codigo_invalido` | Código de confirmación incorrecto |
| 404 | `recorrido.no_encontrado` | Recorrido inexistente |
| 404 | `entrega.no_encontrada` | Entrega inexistente |
| 409 | `entrega.estado_invalido` | Transición no permitida |
| 409 | `regla.negocio` | Conflicto de regla de negocio |
| 503 | `servicio.info_no_disponible` | ms-info no responde |

## Modelo de datos

| Tabla | Propósito |
| --- | --- |
| `recorrido` | Jornada del repartidor (referencia lógica) |
| `entrega` | Paquete asignado, estado y código de confirmación |
| `estado_entrega` | Historial de transiciones de la entrega |
| `incidencia` | Reportes de problemas durante la entrega |
| `estado_paquete` | Historial operativo del paquete |

`id_repartidor_ref`, `id_paquete_ref` e `id_cliente_ref` son referencias lógicas
a `ms-info`; no existen claves foráneas entre bases. El detalle y los diagramas
editables están en
[docs/05-datos/Trackfast_Modelos_Microservicios](../docs/05-datos/Trackfast_Modelos_Microservicios/README.md).

## Datos de prueba

`appsettings.Testing.json` activa `SeedTestingData`. Al iniciar en `Testing`, el
microservicio crea el esquema con EF Core y carga un recorrido con una entrega en
progreso, su historial y una incidencia. El esquema de referencia está en
[`seed_postgres.sql`](docs/datos_prueba/seed_postgres.sql).

## Estructura del proyecto

```
ms-entregas/
├── global.json
├── Trackfast.Entregas.sln
├── src/Trackfast.Entregas.Api/
│   ├── Clients/                 # InfoClient, correlación y Authorization
│   ├── Configuration/           # JWT, PostgreSQL y servicios
│   ├── Controllers/
│   ├── Data/                    # DbContext, configuraciones y seed
│   ├── DTOs/
│   ├── Exceptions/
│   ├── Filters/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/                # EntregaService y EstadoEntregaValidator
│   └── Utils/Mapping/
├── tests/Trackfast.Entregas.Tests/
└── docs/
    ├── api/ENTREGAS.md
    ├── datos_prueba/seed_postgres.sql
    └── proceso/ENTORNOS.md
```

## Documentación relacionada

- [Contrato de la API de entregas](docs/api/ENTREGAS.md)
- [Entornos del microservicio](docs/proceso/ENTORNOS.md)
- [Modelo de datos para PowerDesigner](../../docs/05-datos/Trackfast_Modelos_Microservicios/README.md)
