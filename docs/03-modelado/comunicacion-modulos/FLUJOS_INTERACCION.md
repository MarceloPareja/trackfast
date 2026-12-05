# Flujos de interacción entre módulos

Este documento identifica **qué módulo se comunica con cuál**, **qué datos
intercambian** y **cuál es el paso a paso** de cada escenario. Complementa los
diagramas de [`DIAGRAMAS_SECUENCIA.md`](DIAGRAMAS_SECUENCIA.md) y el informe de
[`REPORTE_PROTOCOLOS_COMUNICACION.md`](REPORTE_PROTOCOLOS_COMUNICACION.md).

---

## 1. Alcance y fuentes

| Fuente | Uso |
| --- | --- |
| [`docs/03-modelado/arquitectura_c4.md`](../arquitectura_c4.md) | Contexto, contenedores, módulos y relaciones previstas. |
| [`README.md`](../../../README.md) | Descripción funcional y ecosistema de microservicios. |
| [`gateway/docs/api/GATEWAY.md`](https://github.com/MarceloPareja/trackfast/blob/feat/20-gateway/gateway/docs/api/GATEWAY.md) | Rutas públicas, validación JWT, límites y correlación. |
| [`ms-auth/docs/api/AUTENTICACION.md`](https://github.com/MarceloPareja/trackfast/blob/feat/19-ms-auth/ms-auth/docs/api/AUTENTICACION.md) | Contrato de login, renovación, cierre, validación y cuentas. |
| [`ms-info/docs/api/CLIENTES.md`](../../../ms-info/docs/api/CLIENTES.md) | Contrato del módulo de clientes. |
| [`ms-entregas/docs/api/ENTREGAS.md`](../../../ms-entregas/docs/api/ENTREGAS.md) | Contrato de recorridos, entregas, estados e incidencias. |
| Código de `ms-entregas` | `InfoClient`, `EntregaService`, `Program.cs`, filtros y repositorios. |
| Código de `ms-auth` y `gateway` (ramas) | Servicio de autenticación, `InfoClient`, `Program.cs` y `appsettings.json`. |

---

## 2. Inventario de módulos

| Módulo | Tipo | Responsabilidad principal | Datos que posee |
| --- | --- | --- | --- |
| **App Web (React)** | Cliente | Administración, seguimiento y confirmación del cliente. | Sesión y estado de interfaz. |
| **App Móvil (Kotlin)** | Cliente | Operación del repartidor y envío de posiciones GPS. | Sesión, recorridos y cola local de posiciones. |
| **API Gateway (YARP)** | Infraestructura | Punto único de entrada, JWT, CORS, tasa y enrutamiento. | Ninguno (sin persistencia). |
| **ms-auth** | Microservicio | Autenticación y autorización. | Cuentas, roles, permisos y refresh tokens. |
| **ms-info** | Microservicio | Datos maestros del negocio. | Clientes, paquetes y repartidores. |
| **ms-entregas** | Microservicio | Operación logística. | Recorridos, entregas, estados e incidencias. |
| **ms-mapa** *(propuesto)* | Microservicio | Trazabilidad GPS y rutas. | Posiciones, trazas y rutas calculadas. |
| **PostgreSQL** | Base de datos | Datos transaccionales ACID. | Un esquema por microservicio. |
| **MongoDB** *(propuesto)* | Base de datos | Documentos y datos geoespaciales de alto volumen. | Posiciones y trazas. |
| **OSRM / OSM** *(propuesto)* | Servicio externo | Cálculo de rutas y datos de mapa. | Sin persistencia propia. |
| **RabbitMQ** *(propuesto)* | Infraestructura | Mensajería asíncrona de eventos. | Colas y exchanges. |

---

## 3. Matriz de interacción

| # | Origen | Destino | Propósito | Datos | Protocolo / formato | Sincronía | Seguridad |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Web / Móvil | Gateway | Enviar comandos y consultas. | DTO JSON | HTTPS + HTTP/1.1 + JSON | Request/response | JWT Bearer |
| 2 | Gateway | ms-auth | Login, renovación, cierre, validación y cuentas. | Credenciales, tokens, cuentas | HTTP/1.1 + JSON | Request/response | Anónima o JWT |
| 3 | Gateway | ms-info | CRUD de datos maestros. | Cliente, paquete, repartidor | HTTP/1.1 + JSON | Request/response | JWT |
| 4 | Gateway | ms-entregas | Recorridos, entregas, estados e incidencias. | DTO de entrega | HTTP/1.1 + JSON | Request/response | JWT |
| 5 | Gateway | ms-mapa *(propuesto)* | Registro y consulta de posiciones. | Coordenadas, trazas | HTTP/1.1 + JSON / WebSocket | Request/response / streaming | JWT |
| 6 | ms-entregas | ms-info | Componer contexto de una entrega. | IDs de cliente, paquete y repartidor | HTTP/1.1 + JSON | Request/response | `Authorization` reenviado |
| 7 | ms-auth | ms-info | Resolver repartidor por código de empleado. | Código de empleado | HTTP/1.1 + JSON | Request/response | `X-Correlation-Id` (sin reenvío de `Authorization` configurado) |
| 8 | ms-auth | PostgreSQL | Persistir cuentas, roles y tokens. | SQL | TCP 5432 (Npgsql) | Request/response | Credenciales de BD |
| 9 | ms-info | PostgreSQL | Persistir clientes, paquetes y repartidores. | SQL | TCP 5432 (Npgsql) | Request/response | Credenciales de BD |
| 10 | ms-entregas | PostgreSQL | Persistir recorridos, entregas y estados. | SQL | TCP 5432 (Npgsql) | Request/response | Credenciales de BD |
| 11 | ms-mapa *(propuesto)* | MongoDB | Persistir posiciones y trazas. | Documentos BSON | MongoDB Wire Protocol 27017 | Request/response | SCRAM |
| 12 | ms-mapa *(propuesto)* | OSRM / OSM | Calcular rutas y obtener mapas. | Coordenadas / GeoJSON | HTTPS + JSON | Request/response | API key / público |
| 13 | ms-entregas *(propuesto)* | RabbitMQ | Publicar eventos de entrega. | Evento JSON | AMQP 0-9-1 | Asíncrona | Usuario / TLS |
| 14 | RabbitMQ *(propuesto)* | Servicio de notificaciones | Consumir eventos y notificar. | Evento JSON | AMQP 0-9-1 | Asíncrona | Usuario / TLS |
| 15 | Servicio de notificaciones *(propuesto)* | Cliente Web / Móvil | Notificar cambios de estado. | Texto / JSON | WebSocket / SSE / push | Streaming | Token de sesión |

> **Nota:** la fila 7 existe como cliente (`InfoClient`) en `ms-auth`, pero el
> flujo actual de autenticación no lo invoca. Se documenta como capacidad
> disponible para cuando se requiera resolver el repartidor asociado a una
> cuenta.

---

## 4. Catálogo de escenarios

| ID | Escenario | Actores | Módulos implicados | Tipo | Estado |
| --- | --- | --- | --- | --- | --- |
| **E01** | Inicio de sesión y emisión de tokens | Administrador, Repartidor | App, Gateway, ms-auth, PostgreSQL | Síncrono | Implementado |
| **E02** | Renovación y cierre de sesión | Cualquier usuario autenticado | App, Gateway, ms-auth, PostgreSQL | Síncrono | Implementado |
| **E03** | Solicitud autenticada a través del gateway | Cualquier usuario | App, Gateway, microservicio destino | Síncrono | Implementado |
| **E04** | Gestión de clientes | Administrador | App Web, Gateway, ms-info, PostgreSQL | Síncrono | Implementado |
| **E05** | Creación de recorrido y entrega | Administrador / Supervisor | App Web, Gateway, ms-entregas, PostgreSQL | Síncrono | Implementado |
| **E06** | Consulta del contexto de una entrega | Administrador, Repartidor, Cliente | App, Gateway, ms-entregas, ms-info, PostgreSQL | Síncrono | Implementado |
| **E07** | Cambio de estado de la entrega | Repartidor, Administrador | App Móvil/Web, Gateway, ms-entregas, PostgreSQL | Síncrono | Implementado |
| **E08** | Reporte de incidencia y retraso | Repartidor | App Móvil, Gateway, ms-entregas, PostgreSQL | Síncrono | Implementado |
| **E09** | Confirmación de entrega con código | Repartidor, Cliente | App Móvil/Web, Gateway, ms-entregas, PostgreSQL | Síncrono | Implementado |
| **E10** | Monitoreo en tiempo real del repartidor | Repartidor, Cliente | App Móvil/Web, Gateway, ms-mapa, MongoDB, OSRM/OSM | Streaming / síncrono | Propuesto |
| **E11** | Notificación al cliente por incidencia | Cliente | ms-entregas, RabbitMQ, notificaciones, App Web/Móvil | Asíncrono | Propuesto |

---

## 5. Detalle de los escenarios

### E01. Inicio de sesión y emisión de tokens

**Precondiciones:** el usuario existe, está activo y conoce su usuario y clave.
El gateway está disponible y `ms-auth` tiene conexión a `trackfast_auth`.

**Flujo principal:**

1. La App Web o Móvil envía `POST /api/autenticacion/iniciar-sesion` al gateway
   con `{ "usuario": "...", "clave": "..." }`. La ruta es anónima.
2. El gateway aplica CORS y el limitador de tasa, y enruta la petición al
   clúster `auth` (`http://localhost:5081/`) mediante YARP.
3. `AutenticacionController` recibe el DTO y llama a `AutenticacionService`.
4. `AutenticacionService` busca la cuenta por usuario en PostgreSQL, verifica la
   clave con PBKDF2 y comprueba que la cuenta esté activa.
5. Si es válida, actualiza `ultimo_inicio_sesion`, obtiene los permisos del rol y
   genera un **access token JWT** (HS256, 15 minutos) y un **refresh token**
   opaco (7 días).
6. Persiste únicamente el **hash SHA-256** del refresh token y guarda los
   cambios.
7. `ms-auth` responde `200` con `accessToken`, `refreshToken`, `tokenType` y
   `expiraEnSegundos`.
8. El gateway devuelve la respuesta al cliente, incluyendo `X-Correlation-Id`.

**Flujos alternativos y errores:**

| Situación | Resultado |
| --- | --- |
| Usuario o clave incorrectos | `401` con `codigo = autenticacion.credenciales_invalidas` |
| Cuenta inactiva | `403` con `codigo = autenticacion.cuenta_inactiva` |
| DTO inválido | `400` con `codigo = solicitud.invalida` |
| Límite de tasa excedido | `429` en el gateway |
| `ms-auth` no disponible | `502/503` en el gateway |

**Datos emitidos:** JWT con claims `sub`, `unique_name`, `role`, `permiso` y
`jti`; refresh token opaco que solo recibe el cliente.

---

### E02. Renovación y cierre de sesión

**Precondiciones:** el cliente tiene un refresh token vigente para renovar, o un
access token válido para cerrar sesión.

**Flujo de renovación:**

1. La App envía `POST /api/autenticacion/renovar` con `{ "refreshToken": "..." }`.
2. El gateway enruta la petición a `ms-auth`. La ruta es anónima porque el access
   token puede estar expirado.
3. `ms-auth` calcula el hash SHA-256 del token, lo busca en `refresh_token` y
   verifica que no esté revocado ni expirado.
4. Revoca el token anterior, genera un par nuevo y persiste el nuevo hash.
5. Responde `200` con el nuevo `accessToken` y `refreshToken`.

**Flujo de cierre:**

1. La App envía `POST /api/autenticacion/cerrar-sesion` con el access token en
   `Authorization` y el refresh token en el cuerpo.
2. El gateway valida el JWT y enruta a `ms-auth`.
3. `ms-auth` marca el refresh token como revocado. La operación es idempotente.
4. Responde `204 No Content`.

**Errores:**

| Situación | Resultado |
| --- | --- |
| Refresh token inexistente, revocado o expirado | `401` con `codigo = autenticacion.refresh_invalido` |
| Cuenta inactiva | `403` con `codigo = autenticacion.cuenta_inactiva` |
| Token ausente o inválido en el cierre | `401` con `codigo = autenticacion.token_invalido` |

---

### E03. Solicitud autenticada a través del gateway

Este escenario es transversal: describe lo que ocurre en **toda** petición que
no sea login ni renovación.

**Flujo principal:**

1. La App envía la petición al gateway con `Authorization: Bearer <accessToken>`
   y, opcionalmente, `X-Correlation-Id`.
2. `CorrelationIdMiddleware` conserva el identificador recibido o genera uno
   nuevo a partir del `TraceId`.
3. El limitador de tasa de ventana fija permite hasta **200 solicitudes por
   minuto** y una cola de 20.
4. El gateway valida el JWT **localmente**: firma HS256 con la clave compartida,
   emisor `trackfast`, audiencia `trackfast-clients`, expiración y un margen de
   reloj de 30 segundos.
5. La política `authenticated` exige un usuario autenticado en las rutas de
   negocio. El rol `Administrador` se exige en `ms-auth` para las rutas de
   cuentas mediante `[Authorize(Roles = "Administrador")]`.
6. YARP reenvía la petición al microservicio destino conservando
   `Authorization` y `X-Correlation-Id`.
7. El microservicio **vuelve a validar el JWT** de forma local y aplica sus
   propias reglas de autorización.
8. El microservicio procesa la solicitud, persiste si corresponde y responde en
   JSON.
9. El gateway devuelve la respuesta al cliente.

**Errores del borde:**

| Situación | Resultado |
| --- | --- |
| Token ausente, inválido o expirado | `401` con `codigo = autenticacion.token_invalido` |
| Rol insuficiente | `403` con `codigo = autenticacion.permiso_denegado` |
| Tasa excedida | `429` |
| Servicio destino no disponible | `502/503` |

---

### E04. Gestión de clientes

**Precondiciones:** el usuario tiene un JWT válido. `ms-info` tiene conexión a
PostgreSQL.

**Flujo de creación:**

1. La App Web envía `POST /api/informacion/clientes` con cédula, nombres,
   apellidos, correo, celular, dirección y coordenadas.
2. El gateway valida el JWT y enruta al clúster `info` (`http://localhost:5080/`).
3. `ClientesController` valida el modelo de entrada.
4. `ClienteService` valida cédula ecuatoriana, celular, unicidad y ubicación
   dentro de Ecuador; normaliza celulares `+593...` a `09...`.
5. Genera el UUID del cliente y un código alfanumérico de verificación de 12
   caracteres.
6. `ClienteRepository` inserta en PostgreSQL y confirma con `SaveChangesAsync`.
   Los índices únicos protegen ante solicitudes concurrentes.
7. Responde `201 Created`, encabezado `Location` y el cliente con `id` y
   `codVerificacion`.

**Flujo de consulta:**

- `GET /api/informacion/clientes` devuelve la lista.
- `GET /api/informacion/clientes/{id}` acepta UUID o cédula y devuelve `404` si
  no existe.
- El código de verificación **no** aparece en las consultas ni en las
  actualizaciones.

**Flujo de verificación (CU15):**

1. La App envía `POST /api/informacion/clientes/{id}/verificar` con
   `{ "codigo": "CODIGO12CHAR" }`.
2. `ms-info` compara el código y responde `{ "id": "...", "valido": true|false }`.

**Errores:**

| Situación | Resultado |
| --- | --- |
| Datos inválidos | `400` con `codigo = solicitud.invalida` |
| Cliente inexistente | `404` con `codigo = cliente.no_encontrado` |
| Cédula duplicada | `409` con `codigo = cliente.cedula_duplicada` |
| Celular duplicado | `409` con `codigo = cliente.celular_duplicado` |
| Código duplicado | `409` con `codigo = cliente.codigo_duplicado` |

---

### E05. Creación de recorrido y entrega

**Precondiciones:** el repartidor, el paquete y el cliente existen en `ms-info`.
`ms-entregas` tiene conexión a PostgreSQL.

**Flujo de recorrido:**

1. El supervisor envía `POST /api/entregas/recorridos` con `idRepartidorRef`,
   `fecha` y `observaciones`.
2. El gateway valida el JWT y enruta a `ms-entregas` (`http://localhost:5082/`).
3. `RecorridoService` valida la fecha y crea el recorrido con un UUID.
4. Se inserta en PostgreSQL y se responde `201 Created` con `Location`.

**Flujo de entrega:**

1. El supervisor envía `POST /api/entregas` con `idRecorrido`, `idPaqueteRef` e
   `idClienteRef`.
2. `EntregaService` verifica que el recorrido exista.
3. Crea la entrega con estado `Asignada`, fecha `asignada`, y un
   `codigoConfirmacion` aleatorio de 12 caracteres único.
4. Registra el historial en `estado_entrega` y el estado inicial del paquete en
   `estado_paquete`.
5. Guarda y responde `201 Created`.

**Observación de diseño:** al crear la entrega **no se consulta `ms-info`**. Los
identificadores son referencias lógicas y se validan cuando se compone el
contexto (E06). Esto reduce el acoplamiento, pero permite crear entregas con
referencias inexistentes. Se recomienda validar la existencia en `ms-info` o
aplicar una consistencia eventual mediante eventos.

**Errores:**

| Situación | Resultado |
| --- | --- |
| Recorrido inexistente | `404` con `codigo = recorrido.no_encontrado` |
| Datos inválidos | `400` con `codigo = solicitud.invalida` |
| Conflicto de regla de negocio | `409` con `codigo = regla.negocio` |

---

### E06. Consulta del contexto de una entrega

Este es el flujo de **comunicación entre microservicios** más representativo.

**Precondiciones:** la entrega existe en `ms-entregas` y `ms-info` está
disponible.

**Flujo principal:**

1. La App envía `GET /api/entregas/{id}/contexto` al gateway con JWT.
2. El gateway valida el token y enruta a `ms-entregas`.
3. `EntregaService` consulta la entrega y su recorrido en PostgreSQL.
4. Con los identificadores lógicos, `InfoClient` realiza tres llamadas
   **directas** a `ms-info`, sin pasar por el gateway:
   - `GET /api/informacion/clientes/{idClienteRef}`
   - `GET /api/informacion/paquetes/{idPaqueteRef}`
   - `GET /api/informacion/repartidores/{idRepartidorRef}`
5. Cada llamada propaga `Authorization` y `X-Correlation-Id` mediante
   `DelegatingHandler`. Se aplican dos reintentos, timeout de intento de 3 s y
   timeout total de 10 s.
6. `ms-info` consulta su PostgreSQL y devuelve los resúmenes.
7. `ms-entregas` compone `ContextoEntregaDto` y responde `200`.
8. Si `ms-info` devuelve `404`, el campo correspondiente se devuelve como
   `null`. Si no responde, se responde `503` con
   `codigo = servicio.info_no_disponible`.

**Flujos alternativos:**

| Situación | Resultado |
| --- | --- |
| Entrega inexistente | `404` con `codigo = entrega.no_encontrada` |
| Cliente, paquete o repartidor inexistente en `ms-info` | Campo `null` en la respuesta |
| `ms-info` no disponible | `503` con `codigo = servicio.info_no_disponible` |
| `ms-info` responde error no controlado | Error propagado por `EnsureSuccessStatusCode` |

**Observación:** en la rama actual `ms-info` solo implementa el módulo de
clientes. Las rutas de paquetes y repartidores son el contrato esperado por
`ms-entregas`; hasta que se implementen, el contexto devolverá `null` o un error
según la respuesta de `ms-info`.

---

### E07. Cambio de estado de la entrega

**Precondiciones:** la entrega existe y la transición es válida.

**Flujo principal:**

1. El repartidor o supervisor envía `PATCH /api/entregas/{id}/estado` con
   `{ "estado": "En progreso", "observaciones": "..." }`.
2. El gateway valida el JWT y enruta a `ms-entregas`.
3. `EntregaService` normaliza el estado (ignora mayúsculas y espacios) y
   verifica que sea uno de `Asignada`, `En progreso`, `Retrasada`, `Cancelada` o
   `Completada`.
4. Carga la entrega desde PostgreSQL.
5. `EstadoEntregaValidator` valida la transición.
6. Actualiza el estado y las fechas `inicio`/`fin` si corresponde.
7. Inserta un registro en `estado_entrega`.
8. Si el mapeo al estado del paquete cambia, inserta un registro en
   `estado_paquete`.
9. Guarda y responde `200` con la entrega actualizada.

**Errores:**

| Situación | Resultado |
| --- | --- |
| Estado desconocido | `400` con `codigo = solicitud.invalida` |
| Entrega inexistente | `404` con `codigo = entrega.no_encontrada` |
| Transición no permitida | `409` con `codigo = entrega.estado_invalido` |

**Máquina de estados:**

```text
Asignada ──▶ En progreso ──▶ Completada
   │             │  ▲
   │             ▼  │
   └────────▶ Retrasada
   │             │
   ▼             ▼
Cancelada     Cancelada
```

---

### E08. Reporte de incidencia y retraso

**Precondiciones:** la entrega existe y no está `Completada` ni `Cancelada`.

**Flujo principal:**

1. La App Móvil envía `POST /api/entregas/{id}/incidencias` con `tipo` y
   `observaciones`.
2. El gateway valida el JWT y enruta a `ms-entregas`.
3. `EntregaService` valida el tipo y que la entrega no esté finalizada.
4. Crea la incidencia y la asocia a la entrega.
5. Si la entrega estaba `En progreso`, la pasa a `Retrasada` y registra el
   cambio en `estado_entrega` y, si corresponde, en `estado_paquete`.
6. Guarda y responde `201 Created` con la incidencia.

**Flujo propuesto (E11):** además de persistir, `ms-entregas` publicaría un
evento `entrega.incidencia.reportada` para notificar al cliente sin bloquear la
respuesta.

**Errores:**

| Situación | Resultado |
| --- | --- |
| Tipo vacío | `400` con `codigo = solicitud.invalida` |
| Entrega inexistente | `404` con `codigo = entrega.no_encontrada` |
| Entrega finalizada | `409` con `codigo = entrega.estado_invalido` |

---

### E09. Confirmación de entrega con código

**Precondiciones:** la entrega está `En progreso` o `Retrasada` y el cliente
conoce su código de confirmación.

**Flujo principal:**

1. El repartidor escanea el QR del cliente o el cliente envía su código. La App
   llama a `POST /api/entregas/{id}/confirmar` con `{ "codigo": "..." }`.
2. El gateway valida el JWT y enruta a `ms-entregas`.
3. `EntregaService` verifica que la entrega esté `En progreso` o `Retrasada`.
4. Compara el código recibido con `codigoConfirmacion` sin distinguir mayúsculas
   ni minúsculas.
5. Si coincide, aplica el estado `Completada`, registra `fin`, inserta el
   historial y actualiza el estado del paquete a `Entregado`.
6. Responde `200` con la entrega confirmada.

**Flujo alternativo recomendado (CU15):** si el código es el del cliente y no el
de la entrega, `ms-entregas` podría verificar la identidad contra
`POST /api/informacion/clientes/{id}/verificar` antes de confirmar. En la
implementación actual la comparación es local contra el código de la entrega.

**Errores:**

| Situación | Resultado |
| --- | --- |
| Código vacío | `400` con `codigo = solicitud.invalida` |
| Código incorrecto | `400` con `codigo = entrega.codigo_invalido` |
| Entrega ya finalizada | `409` con `codigo = entrega.estado_invalido` |
| Entrega inexistente | `404` con `codigo = entrega.no_encontrada` |

---

### E10. Monitoreo en tiempo real del repartidor *(propuesto)*

**Precondiciones:** existe `ms-mapa`, el repartidor tiene una entrega activa y
la App Móvil tiene permiso de ubicación.

**Flujo de ingesta:**

1. La App Móvil obtiene coordenadas del GPS y las agrupa en lotes.
2. Envía `POST /api/mapa/posiciones` al gateway con JWT del repartidor.
3. El gateway valida el JWT y enruta a `ms-mapa`.
4. `ms-mapa` valida que el repartidor tenga un recorrido activo y escribe los
   documentos en MongoDB (colección de posiciones con índice `2dsphere` y, si
   aplica, colección time-series).
5. `ms-mapa` puede consultar OSRM/OSM por HTTPS/JSON para calcular la ruta y el
   ETA; el resultado se cachea.

**Flujo de consulta:**

1. El cliente envía `GET /api/mapa/entregas/{id}/recorrido` al gateway.
2. El gateway valida el JWT y enruta a `ms-mapa`.
3. `ms-mapa` consulta MongoDB y devuelve la traza y la última posición.
4. Para actualizaciones en vivo se recomienda WebSocket o SSE a través del
   gateway, con reconexión y fallback a polling.

**Errores previstos:** `401` token inválido, `403` repartidor sin recorrido,
`404` entrega sin posiciones, `503` MongoDB u OSRM no disponibles.

> Este escenario **no está implementado**. Las rutas `/api/mapa/...` son una
> propuesta de contrato y no existen en el repositorio. Se documenta porque el
> C4 y el README incluyen `ms-mapa`, MongoDB y OSRM/OSM como parte de la
> arquitectura.

---

### E11. Notificación al cliente por incidencia *(propuesto)*

**Precondiciones:** existe un broker, un servicio de notificaciones y el cliente
tiene un canal de recepción activo.

**Flujo principal:**

1. `ms-entregas` persiste la incidencia y el cambio de estado en PostgreSQL.
2. En la **misma transacción** escribe un evento en la tabla `outbox`.
3. Un publicador lee el outbox y publica en RabbitMQ el evento
   `entrega.incidencia.reportada` con `entregaId`, `clienteId`, `tipo`,
   `ocurrido` y `correlationId`.
4. El servicio de notificaciones consume el evento de forma idempotente.
5. Resuelve el contacto del cliente (por ejemplo, con `ms-info`) y envía la
   notificación por push (FCM), WebSocket o SSE.
6. Si falla el envío, reintenta con backoff; los eventos agotados van a una cola
   de mensajes muertos.

**Ventajas:** desacopla la operación logística de la notificación, evita que un
fallo del canal de notificación bloquee la confirmación de la incidencia y
permite auditar los eventos.

**Errores previstos:** broker no disponible (el outbox conserva el evento),
consumidor caído (reintento), notificación duplicada (clave de idempotencia).

> Este escenario **no está implementado**. La integración actual es síncrona y no
> notifica al cliente.

---

## 6. Reglas transversales

| Regla | Implementación |
| --- | --- |
| **Autenticación** | JWT HS256 con clave compartida; emisor `trackfast`; audiencia `trackfast-clients`; access token de 15 min y refresh de 7 días. |
| **Autorización** | Política `authenticated` en el gateway; rol `Administrador` para cuentas; `[Authorize]` en los microservicios. |
| **Correlación** | `X-Correlation-Id` generado o conservado por el gateway y reenviado en llamadas internas. |
| **Errores** | `application/problem+json` con campo `codigo`. |
| **Resiliencia** | Reintentos y timeouts en `ms-entregas → ms-info`; límite de tasa en el gateway. |
| **Persistencia** | Un esquema PostgreSQL por microservicio; referencias lógicas entre servicios. |
| **Contratos** | JSON y OpenAPI/Swagger en desarrollo. |

---

## 7. Hallazgos y recomendaciones

1. **El C4 está desactualizado en la validación de permisos.** Muestra
   `ms-auth → ms-info` y `ms-auth → ms-entregas` por gRPC/HTTP, pero la
   implementación valida el JWT localmente en el gateway y en cada servicio. Se
   recomienda corregir el diagrama C2.
2. **`ms-auth` tiene un `InfoClient` sin uso.** Puede aprovecharse para resolver
   el repartidor por código de empleado, pero hoy no participa en el login.
3. **`ms-info` solo implementa clientes.** Las rutas de paquetes y repartidores
   que consume `ms-entregas` deben completarse para que el contexto funcione
   plenamente.
4. **La creación de entregas no valida referencias.** Se aceptan UUID de
   paquetes o clientes inexistentes; conviene validar o adoptar consistencia
   eventual.
5. **No hay comunicación asíncrona ni tiempo real.** Para el monitoreo en vivo y
   las notificaciones se recomienda incorporar `ms-mapa`, WebSocket/SSE y un
   broker, tal como se describe en el informe de protocolos.
6. **No se define cómo el cliente recibe el código de confirmación.** La entrega
   genera `codigoConfirmacion`, pero el contrato no especifica el canal seguro
   para hacerlo llegar al cliente. Se recomienda vincularlo al código de
   verificación del cliente o notificarlo por un canal autenticado.
