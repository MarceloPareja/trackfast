# Reporte de protocolos y tecnologías de comunicación

**Proyecto:** Trackfast  
**Alcance:** comunicación entre aplicaciones cliente, API Gateway,
microservicios, bases de datos y servicios externos.  
**Versión documentada:** rama `feat/18-ms-entregas`, con los contratos de
`feat/19-ms-auth` y `feat/20-gateway`.

---

## 1. Resumen ejecutivo

Trackfast es una arquitectura de microservicios con **persistencia aislada por
servicio** y un **API Gateway** como único punto de entrada para las
aplicaciones Web y Móvil. La comunicación implementada es **HTTP/JSON síncrona**:

- Los clientes usan **HTTPS** (HTTP en desarrollo) y **JWT Bearer**.
- El gateway valida el token **localmente** y enruta con **YARP**.
- Los microservicios se comunican entre sí por **HTTP/JSON** con `HttpClient`
  tipado, propagación de identidad y correlación.
- Cada servicio usa **PostgreSQL** mediante **Npgsql + EF Core**.
- El módulo de mapa, aún no implementado, usaría **MongoDB** y **OSRM/OSM**.

Para las necesidades actuales, HTTP/JSON es suficiente: los volúmenes son
moderados, las operaciones son principalmente CRUD y la simplicidad operativa
pesa más que la latencia extrema. Sin embargo, el **monitoreo en tiempo real** y
las **notificaciones** justifican incorporar, en una etapa posterior:

- **WebSocket o SSE** para actualizaciones hacia el cliente.
- **MongoDB** para posiciones GPS y consultas geoespaciales.
- **RabbitMQ + patrón outbox** para eventos y notificaciones desacopladas.
- **gRPC** solo si alguna llamada interna se vuelve crítica por latencia o
  volumen.

---

## 2. Criterios de selección

Cada tramo se evaluó con los siguientes criterios:

| Criterio | Pregunta que responde |
| --- | --- |
| **Tipo de dato** | ¿Son datos estructurados, documentos, binarios o eventos? |
| **Frecuencia** | ¿Cuántas operaciones por segundo se esperan? |
| **Latencia** | ¿La operación es interactiva, de fondo o en tiempo real? |
| **Criticidad** | ¿Puede fallar sin bloquear el negocio? ¿Requiere reintento? |
| **Acoplamiento** | ¿Conviene comunicación síncrona o desacoplada? |
| **Consistencia** | ¿Se requiere ACID inmediato o consistencia eventual? |
| **Seguridad** | ¿Qué datos viajan y quién debe autenticarse? |
| **Operación** | ¿El equipo puede desplegar y monitorear la tecnología? |
| **Compatibilidad** | ¿Funciona en navegador, Android y el stack .NET? |

---

## 3. Comunicación cliente ↔ API Gateway

### 3.1 Recomendación

| Elemento | Recomendación |
| --- | --- |
| **Protocolo de transporte** | HTTPS con TLS 1.2 o superior |
| **Protocolo de aplicación** | HTTP/1.1 o HTTP/2 |
| **Formato** | JSON (`application/json`) |
| **Estilo** | REST |
| **Autenticación** | JWT Bearer en `Authorization` |
| **Documentación** | OpenAPI/Swagger en desarrollo |
| **Encabezados** | `Authorization`, `Content-Type`, `X-Correlation-Id` |
| **Errores** | `application/problem+json` con campo `codigo` |

### 3.2 Justificación

1. **Compatibilidad total:** React y Kotlin consumen HTTP/JSON sin dependencias
   adicionales. Es el camino de menor fricción para dos plataformas distintas.
2. **Simplicidad:** no requiere contratos binarios ni generación de stubs para
   el cliente.
3. **Seguridad:** TLS protege credenciales y datos personales en tránsito; JWT
   permite identificar al usuario sin mantener sesión en el gateway.
4. **Observabilidad:** HTTP es fácil de registrar, medir y depurar.
5. **Caché y CDN:** las consultas GET pueden beneficiarse de caché y
   compresión.
6. **Evolución:** los contratos JSON pueden versionarse por ruta sin romper a
   todos los clientes a la vez.

### 3.3 Por qué no otras opciones en el borde

| Alternativa | Motivo para no usarla en el borde |
| --- | --- |
| **gRPC** | Excelente para servicios internos, pero requiere HTTP/2 y soporte de stubs; en navegador necesita gRPC-Web y un proxy adicional. Añade complejidad sin beneficio claro para CRUD. |
| **GraphQL** | Útil cuando múltiples clientes necesitan consultas flexibles. Aquí los contratos son acotados y estables; añadiría un servidor y un esquema que mantener. |
| **SOAP** | Verboso, XML y herramientas más pesadas; no aporta ventajas sobre REST/JSON. |
| **WebSocket como único canal** | No reemplaza las operaciones CRUD; se reserva para actualizaciones en vivo. |
| **Mensajería directa desde el cliente** | Expondría el broker y rompería el modelo de seguridad del gateway. |

---

## 4. Comunicación Gateway ↔ microservicios

### 4.1 Recomendación

| Elemento | Recomendación |
| --- | --- |
| **Transporte** | HTTP/1.1 en la implementación actual; HTTP/2 recomendado en producción |
| **Formato** | JSON |
| **Enrutamiento** | YARP por ruta, método y clúster |
| **Autenticación** | Validación JWT local en el gateway y en el servicio destino |
| **Autorización** | Política `authenticated` en el gateway; rol `Administrador` en `ms-auth` para cuentas |
| **Correlación** | `X-Correlation-Id` generado o conservado |
| **Resiliencia** | Rate limiting de 200 solicitudes/minuto y cola de 20 |
| **CORS** | Política `Frontend` configurable por entorno |

### 4.2 Justificación

- **Punto único de entrada:** las apps no conocen puertos ni hosts internos.
- **Validación temprana:** el gateway rechaza tokens inválidos antes de consumir
  recursos de los microservicios.
- **Enrutamiento declarativo:** YARP permite cambiar destinos por entorno sin
  recompilar.
- **Desacoplamiento del cliente:** los microservicios pueden moverse de host o
  puerto sin afectar a las apps.
- **Defensa en profundidad:** el servicio destino vuelve a validar el token, de
  modo que una llamada interna no depende solo del gateway.

### 4.3 Decisión sobre la validación del token

La implementación usa **HS256 con clave simétrica compartida**. Es adecuada para
un equipo pequeño y un despliegue controlado, pero presenta un riesgo: cualquier
servicio con la clave puede emitir tokens.

**Recomendación:** migrar a **RS256 o ES256** con clave privada solo en
`ms-auth` y clave pública en gateway y servicios. Así se separa la capacidad de
emitir de la capacidad de validar. La migración no cambia los contratos: solo la
configuración de claves.

---

## 5. Comunicación microservicio ↔ microservicio

### 5.1 Recomendación implementada

| Elemento | Implementación |
| --- | --- |
| **Protocolo** | HTTP/1.1 + JSON |
| **Cliente** | `HttpClient` tipado (`InfoClient`) |
| **Identidad** | `Authorization` reenviado con `AuthorizationForwardingHandler` |
| **Correlación** | `X-Correlation-Id` con `CorrelationIdHandler` |
| **Resiliencia** | 2 reintentos, timeout de intento 3 s, timeout total 10 s |
| **Errores** | `404` → `null`; `503` → `servicio.info_no_disponible` |
| **Gateway** | **No interviene** en llamadas internas |

### 5.2 Justificación

- El flujo `ms-entregas → ms-info` es una **composición de lectura** de baja
  frecuencia y necesita respuesta inmediata para construir el contexto. HTTP
  síncrono es la opción más simple y suficiente.
- Reutiliza los mismos contratos REST que ya existen; no requiere definir
  `.proto` ni generar código.
- Los `DelegatingHandler` permiten propagar identidad y correlación de forma
  transparente.
- La resiliencia estándar evita que una caída temporal de `ms-info` derribe el
  contexto.

### 5.3 Cuándo migrar a gRPC

gRPC sería preferible si se cumpliera alguno de estos escenarios:

- Llamadas internas de alta frecuencia (miles por segundo).
- Payloads grandes o binarios.
- Necesidad de streaming bidireccional.
- Contratos internos muy estables y equipo dispuesto a mantener `.proto`.

Para el volumen esperado de Trackfast, **no se justifica** todavía. Una
alternativa intermedia es mantener REST para las operaciones de negocio y usar
gRPC solo para el futuro servicio de mapa si la ingesta GPS lo requiere.

### 5.4 Precauciones

| Riesgo | Mitigación |
| --- | --- |
| Caída en cascada | Timeouts, reintentos con backoff, circuit breaker. |
| Reintentos duplicados | Operaciones idempotentes o claves de idempotencia. |
| Pérdida de trazabilidad | `X-Correlation-Id` obligatorio en llamadas internas. |
| Acoplamiento por contrato | Versionado de DTO y pruebas de contrato. |
| Latencia acumulada | Llamadas en paralelo cuando sean independientes. |
| Datos inconsistentes | Validar referencias o adoptar consistencia eventual. |

> En la implementación actual, `EntregaService` realiza las tres consultas a
> `ms-info` de forma secuencial. Si la latencia importa, pueden ejecutarse en
> paralelo con `Task.WhenAll`, ya que son independientes.

---

## 6. Comunicación microservicio ↔ PostgreSQL

### 6.1 Recomendación

| Elemento | Recomendación |
| --- | --- |
| **Motor** | PostgreSQL 16 |
| **Protocolo** | PostgreSQL Wire Protocol sobre TCP 5432 |
| **Driver** | Npgsql |
| **ORM** | EF Core |
| **Esquema** | Uno por microservicio (`trackfast_auth`, `trackfast`, `trackfast_entregas`) |
| **Migraciones** | EF Core Migrations o scripts versionados |
| **Transacciones** | ACID por servicio |
| **Pooling** | Pool de conexiones de Npgsql |

### 6.2 Justificación

- Los datos de cuentas, clientes, entregas y estados son **estructurados y
  relacionales**.
- Se requieren **transacciones** para crear una entrega junto con su historial
  de estados.
- Los **índices únicos** protegen la unicidad de cédula, celular, correo y
  código de confirmación ante concurrencia.
- PostgreSQL ofrece integridad referencial, tipos ricos, buen rendimiento y
  herramientas maduras.
- **Database per Service** evita acoplamiento entre esquemas y permite evolución
  independiente.

### 6.3 Reglas de uso

1. Ningún microservicio accede a la base de otro.
2. Las referencias entre servicios son **UUID lógicos**, no claves foráneas.
3. Las escrituras se confirman con una sola operación por caso de uso cuando sea
   posible.
4. Las credenciales se inyectan por variables de entorno y nunca se versionan.
5. En producción se recomienda conexión con TLS (`SslMode=Require`) y réplicas
   de lectura si el volumen lo exige.

---

## 7. Comunicación microservicio ↔ MongoDB *(propuesto)*

### 7.1 Recomendación

| Elemento | Recomendación |
| --- | --- |
| **Motor** | MongoDB |
| **Protocolo** | MongoDB Wire Protocol sobre TCP 27017 |
| **Driver** | MongoDB .NET Driver |
| **Modelo** | Documentos de posición y traza |
| **Índices** | `2dsphere` para consultas geoespaciales; time-series para posiciones |
| **Consistencia** | Eventual, suficiente para trazas |
| **Replica set** | Recomendado en producción |

### 7.2 Justificación

- Las posiciones GPS son **datos semiestructurados y de alto volumen**, con
  escritura frecuente y lecturas por rango temporal o proximidad.
- El esquema flexible tolera cambios en los campos de telemetría.
- Los índices geoespaciales permiten consultas del tipo “posiciones dentro de un
  área” o “recorrido de un repartidor”.
- Las colecciones **time-series** reducen el costo de almacenamiento y mejoran
  las consultas por tiempo.
- No se requiere una transacción distribuida entre PostgreSQL y MongoDB: la
  trazabilidad es un dominio separado.

### 7.3 Cuándo no usar MongoDB

Si las posiciones se pudieran modelar como una tabla relacional pequeña y las
consultas geoespaciales fueran simples, PostgreSQL con PostGIS sería suficiente.
MongoDB se justifica por el volumen, la flexibilidad y la facilidad de escalar
horizontalmente la ingesta.

---

## 8. Comunicación con servicios externos de mapas *(propuesto)*

### 8.1 Recomendación

| Elemento | Recomendación |
| --- | --- |
| **Protocolo** | HTTPS |
| **Formato** | JSON / GeoJSON |
| **Servicios** | OSRM para rutas; OpenStreetMap para teselas y datos |
| **Caché** | Caché local de rutas y teselas |
| **Resiliencia** | Timeout, reintentos limitados y fallback |
| **Clave** | API key o instancia propia de OSRM |

### 8.2 Justificación

- Son servicios HTTP estándar, ampliamente documentados y compatibles con
  cualquier cliente.
- OSRM puede desplegarse en infraestructura propia si se requiere evitar
  dependencia externa.
- Las rutas calculadas cambian poco en el corto plazo, por lo que el caché
  reduce latencia y consumo.
- Se debe evitar llamar a OSRM en cada posición GPS: conviene agrupar y calcular
  la ruta cada cierto intervalo o cuando cambie el destino.

---

## 9. Comunicación en tiempo real hacia el cliente *(propuesto)*

### 9.1 Opciones evaluadas

| Tecnología | Dirección | Ventajas | Limitaciones | Uso recomendado |
| --- | --- | --- | --- | --- |
| **Polling HTTP** | Cliente → servidor | Simple, compatible | Latencia y tráfico innecesario | Fallback |
| **SSE** | Servidor → cliente | Simple, reconexión automática, HTTP estándar | Solo unidireccional | Seguimiento del mapa |
| **WebSocket** | Bidireccional | Baja latencia, canal persistente | Más complejo de operar y escalar | App del repartidor y notificaciones interactivas |
| **MQTT** | Publicación/suscripción | Eficiente para dispositivos IoT | Requiere broker y clientes específicos | No necesario para móviles modernos |
| **Push (FCM/APNs)** | Servidor → dispositivo | Funciona con la app en segundo plano | No sirve para actualización continua del mapa | Notificaciones |

### 9.2 Recomendación

- **SSE** para que el cliente web reciba posiciones y cambios de estado del
  paquete en tiempo real. Es más simple que WebSocket y encaja con un flujo
  unidireccional.
- **WebSocket** si se requiere interacción bidireccional (por ejemplo, chat o
  confirmaciones en vivo) o para la app del repartidor.
- **Polling** como fallback cuando el canal en vivo no esté disponible.
- **Push** para notificaciones cuando la app no está abierta.

El gateway debe actuar como punto de entrada también para estos canales,
validando el JWT durante el *handshake* y aplicando límites de conexión.

---

## 10. Comunicación asíncrona y eventos *(propuesto)*

### 10.1 Recomendación

| Elemento | Recomendación |
| --- | --- |
| **Broker** | RabbitMQ |
| **Protocolo** | AMQP 0-9-1 |
| **Formato** | JSON con sobre de evento (`eventId`, `type`, `occurredAt`, `correlationId`, `payload`) |
| **Patrón de publicación** | Transactional Outbox |
| **Entrega** | At-least-once con consumidores idempotentes |
| **Errores** | Reintentos con backoff y cola de mensajes muertos |

### 10.2 Justificación

- Las notificaciones no deben bloquear la operación del repartidor. Si el canal
  de notificación falla, la incidencia igualmente debe quedar registrada.
- RabbitMQ es más sencillo de operar que Kafka para el volumen esperado y cubre
  enrutamiento por *exchange* y *routing key*.
- El patrón **outbox** evita perder eventos cuando la transacción de base de
  datos se confirma pero la publicación falla.
- La idempotencia evita notificaciones duplicadas por reintentos.

### 10.3 RabbitMQ vs Kafka

| Criterio | RabbitMQ | Kafka |
| --- | --- | --- |
| Complejidad operativa | Baja/media | Alta |
| Throughput | Medio | Muy alto |
| Retención de eventos | Baja | Alta |
| Casos ideales | Tareas, notificaciones, colas de trabajo | Streaming, auditoría, eventos masivos |
| Recomendación para Trackfast | **Sí** | Solo si crece el volumen analítico |

---

## 11. Matriz resumen de decisiones

| Tramo | Tecnología recomendada | Justificación corta |
| --- | --- | --- |
| Cliente ↔ Gateway | HTTPS + REST/JSON + JWT | Compatibilidad, seguridad y simplicidad |
| Gateway ↔ microservicios | HTTP/JSON + YARP | Enrutamiento declarativo y validación en el borde |
| Microservicio ↔ microservicio | HTTP/JSON con resiliencia | Bajo volumen y contratos ya existentes |
| Microservicio ↔ PostgreSQL | Npgsql + EF Core | ACID, integridad y unicidad |
| Microservicio ↔ MongoDB | MongoDB .NET Driver | Volumen, flexibilidad y geoespacial |
| Microservicio ↔ OSRM/OSM | HTTPS + JSON | Servicios externos estándar |
| Cliente en tiempo real | SSE (preferido) o WebSocket | Push eficiente sin polling |
| Eventos y notificaciones | RabbitMQ + Outbox | Desacoplamiento y confiabilidad |
| Observabilidad | OpenTelemetry + correlación | Trazabilidad entre módulos |
| Seguridad de tokens | RS256/ES256 a futuro | Separar emisión de validación |

---

## 12. Seguridad de la comunicación

| Control | Estado actual | Recomendación |
| --- | --- | --- |
| **TLS en el borde** | HTTPS en `10070`; HTTP en desarrollo | Obligatorio en todos los entornos desplegados |
| **TLS interno** | HTTP en desarrollo | mTLS o red privada en producción |
| **JWT** | HS256 con clave compartida | RS256/ES256 con clave privada solo en `ms-auth` |
| **Expiración** | Access 15 min; refresh 7 días | Mantener y rotar refresh tokens |
| **Secretos** | Variables de entorno | Bóveda de secretos (Vault, Kubernetes Secrets) |
| **Rate limiting** | 200 req/min en gateway | Ajustar por ruta y usuario |
| **CORS** | Orígenes configurables | Lista blanca estricta en producción |
| **Errores** | `problem+json` sin trazas internas | Evitar filtrar detalles de infraestructura |
| **Datos personales** | JSON en tránsito | Minimizar logs con cédula, celular o dirección |
| **Validación** | DTO + reglas de dominio | Validar también en el servicio, no solo en el controlador |

---

## 13. Resiliencia y observabilidad

### 13.1 Resiliencia

- **Timeouts:** siempre menores que el timeout del cliente.
- **Reintentos:** solo para operaciones idempotentes o seguras; backoff
  exponencial con jitter.
- **Circuit breaker:** corta llamadas a un servicio caído y evita cascadas.
- **Bulkhead:** limita recursos por dependencia.
- **Idempotencia:** claves en confirmaciones, pagos o reintentos de escritura.
- **Cola de mensajes muertos:** para eventos que no se pueden procesar.

### 13.2 Observabilidad

| Pilar | Herramienta recomendada |
| --- | --- |
| **Logs** | Serilog o ILogger con formato estructurado |
| **Trazas** | OpenTelemetry + `X-Correlation-Id` |
| **Métricas** | OpenTelemetry, Prometheus y Grafana |
| **Salud** | `/health` en gateway y microservicios |
| **Alertas** | Tasa de error, latencia, saturación y colas |

El `X-Correlation-Id` ya se propaga desde el gateway. Se recomienda incluirlo
también en los logs de cada microservicio y en las llamadas internas.

---

## 14. Consistencia de datos entre módulos

Trackfast aplica **Database per Service**. Esto implica:

- No hay transacciones distribuidas entre `ms-info`, `ms-entregas` y `ms-mapa`.
- Las referencias entre servicios son lógicas.
- La consistencia es **inmediata dentro de un servicio** y **eventual entre
  servicios**.

Recomendaciones:

1. Validar referencias al crear una entrega, o aceptar la consistencia eventual
   y reconciliar por eventos.
2. Usar **Saga** solo si un caso de uso abarca varios servicios con
   compensaciones.
3. Usar **Outbox** para publicar eventos de forma confiable.
4. Exponer endpoints de consulta idempotentes para que los reintentos no
   dupliquen datos.

---

## 15. Plan de evolución sugerido

| Fase | Acción | Beneficio |
| --- | --- | --- |
| **Corto plazo** | Completar endpoints de paquetes y repartidores en `ms-info`. | El contexto de entrega funciona completo. |
| **Corto plazo** | Validar referencias al crear entregas. | Evita datos huérfanos. |
| **Corto plazo** | Unificar la validación de JWT y documentar claves por entorno. | Menos errores de configuración. |
| **Mediano plazo** | Incorporar `ms-mapa` con MongoDB y OSRM/OSM. | Monitoreo real. |
| **Mediano plazo** | Añadir SSE/WebSocket en el gateway. | Seguimiento en vivo sin polling. |
| **Mediano plazo** | Implementar RabbitMQ + Outbox para notificaciones. | Desacoplamiento y confiabilidad. |
| **Largo plazo** | Migrar a RS256/ES256 y mTLS interno. | Mayor seguridad y separación de responsabilidades. |
| **Largo plazo** | Evaluar gRPC para ingesta GPS de alto volumen. | Menor latencia y payload. |

---

## 16. Conclusión

La combinación **HTTPS + REST/JSON + JWT + API Gateway** es adecuada para la
operación actual de Trackfast: prioriza compatibilidad, simplicidad y seguridad
sin introducir complejidad innecesaria. La separación de bases de datos y el uso
de referencias lógicas permiten que los microservicios evolucionen de forma
independiente.

Las necesidades de **tiempo real** y **notificaciones** no se resuelven bien con
el esquema síncrono actual. Por eso se recomienda incorporar de forma gradual
**MongoDB**, **SSE/WebSocket** y **RabbitMQ con Outbox**, manteniendo HTTP/JSON
para las operaciones de negocio y reservando gRPC para casos de alto rendimiento.
