# Diagrama entidad-relación de Trackfast

El [archivo PlantUML](entidad_relacion.puml) propone un modelo lógico con claves, tipos de datos y cardinalidades en notación pata de cuervo. También está disponible la [vista exportada en SVG](Trackfast_Entidad_Relacion.svg). Se deriva de los requisitos y casos de uso; el repositorio todavía no contiene tablas, migraciones ni modelos implementados. Los atributos técnicos y las restricciones siguientes son decisiones de diseño propuestas, no requisitos textuales aprobados.

## Documentación utilizada

- [Historias de usuario y requisitos](../02-requisitos/Historias_De_Usuario_Y_Requisitos.pdf): RF1-RF9, HU1-HU12 y RN1-RN3; páginas 5-13 del PDF.
- [Casos de uso](Casos_De_Uso.pdf): CU05, CU07, CU08 y CU11; páginas 6-10 del PDF.
- [Arquitectura](Diagrama_arquitectura.pdf) y [README principal](../../README.md): PostgreSQL para negocio y MongoDB para ubicaciones.
- [Acta inicial](../01-inicio/Anexo_1.pdf): seguimiento mediante número de guía y límites del alcance; páginas 2-3 del PDF.

## Entidades y trazabilidad

| Entidades | Propósito | Referencia |
| --- | --- | --- |
| Usuario, Repartidor | Credenciales, rol, identificación, disponibilidad y capacidad del personal | RF2, RF3, RF9; HU2, HU4, HU11, HU12 |
| Cliente, Paquete | Destinatario, dirección geolocalizable y datos del paquete | RF1, RF4; HU1, HU10 |
| Recorrido, Entrega | Agrupar y ordenar las asignaciones diarias de un repartidor | RF4; RN1; HU3, HU4, HU9; CU05, CU08 |
| EstadoPaquete, HistorialEstadoPaquete | Estado actual y trazabilidad de cambios del paquete | RF5, RF8; HU5, HU10 |
| EstadoEntrega, HistorialEstadoEntrega | Progreso de la asignación y sus tiempos | CU05, CU08 |
| CodigoVerificacion, ConfirmacionEntrega | Validar y registrar la recepción con QR o código manual | RF6; HU7; CU05, CU11, CU15 |
| Incidencia, Notificacion | Registrar contratiempos y avisar al supervisor o cliente | RF5, RF8; HU6; CU10, CU13 |
| UbicacionGPS (MongoDB) | Posición actual y trayectoria histórica del repartidor | RF7; RN1, RN3; HU8; CU07, CU12 |

## Relaciones principales

- Un cliente puede recibir cero o muchos paquetes; cada paquete corresponde a un destinatario.
- Un usuario con rol repartidor tiene exactamente un perfil Repartidor. Un supervisor no tiene ese perfil.
- Un repartidor puede realizar muchos recorridos. Cada recorrido pertenece a un único repartidor y puede comenzar vacío antes de recibir asignaciones.
- Un paquete puede existir en bodega sin entrega asignada. En esta propuesta tiene como máximo una entrega; cada entrega corresponde a un paquete y a un recorrido.
- Cada entrega tiene un código de verificación y, hasta validarse, ninguna confirmación. Puede tener como máximo una confirmación exitosa.
- Cada paquete y cada entrega tienen al menos una entrada de historial, creada junto con su registro inicial.
- Una entrega puede tener varias incidencias y notificaciones. Cada notificación tiene un único destinatario, usuario interno o cliente.
- Cada ubicación GPS referencia a un repartidor y, cuando hay un recorrido asociado, también a ese recorrido. Son referencias de aplicación entre motores, sin claves foráneas PostgreSQL-MongoDB.

## Criterios para resolver diferencias entre documentos

1. **Paquete y entrega son entidades distintas.** El paquete es el objeto transportado; Entrega representa su asignación y ejecución. CU05 diferencia expresamente el estado de ambos. No se añade otra entidad Envío o Pedido con el mismo significado, ni un módulo de compras.
2. **Estados del paquete.** Se propone el catálogo `ALMACENADO`, `EN_DISTRIBUCION`, `ENTREGADO`, `CANCELADO`, `DESTRUIDO`, `PERDIDO`, `ROBADO` y `ATRASO`, tomando RF5 como base. “Pendiente de envío” equivale a `ALMACENADO`; “en transporte” equivale a `EN_DISTRIBUCION`. El acta inicial también menciona `NO_ENTREGADO`, que se conserva como posible ampliación pendiente de definición de su diferencia con cancelación o atraso.
3. **Estados de la entrega.** Se conservan `PENDIENTE`, `EN_PROGRESO` y `COMPLETADA` de CU05/CU08. Un paquete cancelado, perdido, robado o destruido puede cerrar una entrega como `COMPLETADA` sin confirmación exitosa; el resultado se conoce por el estado del paquete. Esta interpretación de cierre es una propuesta: los documentos no definen un estado de cancelación de Entrega.
4. **Código por entrega.** HU1 habla de un identificador del cliente, RN2 de un QR por pedido y CU15 de generarlo al salir de bodega. Se sigue el flujo detallado CU05: crear el código al crear la entrega y comunicarlo al comenzar el trayecto. `id_cliente` identifica al cliente; el código presentado verifica su recepción de una entrega concreta. QR y entrada manual representan el mismo secreto, cuyo hash se guarda en `codigo_hash`.
5. **Cliente sin credenciales.** RF9 solo exige autenticación de supervisores y repartidores; el acta contempla consulta por número de guía. Por ello Cliente es independiente de Usuario. El código de rastreo debe ser impredecible y dar acceso únicamente al envío correspondiente, sin exponer el código de confirmación. El canal seguro para entregar este último al cliente no está especificado.
6. **Asignación y destinatario.** Se toma el cliente de RF1/HU1/HU7 como destinatario. CU05 también menciona al cliente que ingresó el paquete; si se confirma que remitente y destinatario son personas distintas que deben registrarse, deberá añadirse `id_cliente_remitente` a Paquete con otra relación a Cliente.
7. **Una entrega por paquete.** No hay un flujo documentado de múltiples intentos o devoluciones. Por eso `Entrega.id_paquete` es único. Si se requieren reintentos, deberá cambiarse a una relación 1:N e imponerse un máximo de una asignación activa por paquete, conservando sus códigos e historiales separados.
8. **Recorrido y disponibilidad.** Recorrido representa la lista diaria ordenada de CU08, no cada punto GPS. `turno_activo` y `capacidad_maxima` implementan el mínimo necesario de HU4; no se añade un módulo de horarios. Las entidades propuestas no incluyen vehículos, pagos, calificaciones, ETA ni múltiples organizaciones.
9. **Notificaciones persistentes.** Los avisos son un requisito; guardarlos con destinatario y fecha de lectura es una decisión propuesta para consultar alertas después de una desconexión. No se presupone envío por correo o SMS.
10. **Retención GPS.** El acta menciona tanto la última semana como registros de más de seis meses en su matriz de riesgos. El diagrama no fija una política TTL hasta resolver esa diferencia.

## Restricciones de integridad y comportamiento

Estas reglas complementan las cardinalidades; el diagrama por sí solo no las implementa.

- `Usuario.rol` admite `SUPERVISOR` o `REPARTIDOR`. El perfil Repartidor debe existir si y solo si el usuario tiene ese último rol. `id_supervisor_asigna` debe referenciar un usuario activo con rol supervisor.
- Solo se asignan entregas a repartidores activos y con turno activo. La capacidad máxima es positiva y se compara con las entregas pendientes o en progreso que tengan paquetes no terminales.
- `UNIQUE (id_recorrido, orden_entrega)` y `orden_entrega > 0` mantienen el orden de la lista. La posición pendiente visible al cliente se calcula con las entregas anteriores aún pendientes; no se almacena un contador independiente.
- Un repartidor tiene como máximo un recorrido en progreso y una entrega en progreso entre todos sus recorridos. Estas reglas requieren validación transaccional y control de concurrencia, pues el repartidor de una entrega se obtiene a través de Recorrido.
- El cliente solo accede al GPS cuando su entrega es la seleccionada `EN_PROGRESO` y su paquete está `EN_DISTRIBUCION` (RN1). Se muestra el tramo desde `Entrega.fecha_inicio` hasta su cierre, sin revelar trayectos de otras entregas. El supervisor consulta las ubicaciones durante el horario laboral (RN3), incluso si no hay un recorrido asociado.
- El paquete inicia en `ALMACENADO` y la entrega en `PENDIENTE`. Los cambios actualizan el estado actual y añaden un evento al historial en la misma transacción. Un paquete `ENTREGADO` no admite cambios posteriores (HU5).
- `ATRASO` no se considera terminal. Si se usa como estado del paquete, debe volver a `EN_DISTRIBUCION` al reanudarse la entrega para habilitar otra vez el rastreo. La incidencia conserva la explicación y sus tiempos.
- Cada estado de paquete terminal cierra la asignación y deshabilita su rastreo. Solo `ENTREGADO` exige una ConfirmacionEntrega exitosa. La selección exacta de los demás estados terminales queda como regla propuesta del catálogo.
- ConfirmacionEntrega usa como PK el identificador de CodigoVerificacion, que también identifica la entrega. Se valida que el repartidor sea el responsable del recorrido, que el código pertenezca a esa entrega y no haya sido consumido, y que el método sea `QR` o `MANUAL`.
- Confirmar actualiza `fecha_uso`, crea la confirmación, cambia el paquete a `ENTREGADO` y la entrega a `COMPLETADA`, fija sus tiempos y agrega los dos eventos de historial de forma atómica. Un código incorrecto no crea una confirmación exitosa.
- Una incidencia debe ser reportada por el repartidor responsable del recorrido de la entrega. Si una notificación referencia una incidencia, ambas deben pertenecer a la misma entrega.
- En Notificacion se exige exactamente uno de `id_usuario_destinatario` e `id_cliente_destinatario` (XOR). El cliente destinatario debe corresponder al paquete de la entrega.
- `id_usuario_actor` es opcional en historiales para eventos automáticos; un valor nulo representa al sistema. Las operaciones humanas registran al usuario autenticado.
- Los UUID de eventos se generan una vez y se conservan al reintentar la sincronización, para evitar duplicados. `fecha_evento`/`fecha_captura` conservan el momento en el móvil y `fecha_sincronizacion`/`fecha_recepcion` el de recepción. La resolución de eventos atrasados debe respetar las transiciones válidas y el estado terminal.
- Las coordenadas se validan en los rangos latitud [-90, 90] y longitud [-180, 180]. El destino del paquete es una copia de la dirección acordada al registrarlo: modificar después el perfil del cliente no altera entregas existentes.
- No se eliminan físicamente usuarios, clientes o paquetes que tengan operaciones históricas asociadas; se bloquea la eliminación o se aplica desactivación según corresponda.

## Persistencia y consultas

Las tablas de negocio se ubican en PostgreSQL, según la arquitectura documentada. El modelo expresa sus relaciones lógicas; la asignación definitiva de esquemas a los microservicios debe acordarse al implementar. No presupone una base separada por microservicio ni transacciones distribuidas.

UbicacionGPS es una colección MongoDB, mostrada como complemento del ER. Un documento por lectura permite consultar la última posición y reconstruir rutas por tiempo. Se proponen índices `(id_repartidor, fecha_captura)` y `(id_recorrido, fecha_captura)`. La aplicación verifica que las referencias y la asociación repartidor-recorrido sean válidas. Una política de expiración se define cuando se acuerde la retención.

Los informes de pendientes, entregados, incidencias y rendimiento se obtienen consultando las entidades e historiales; no se necesita una tabla Reporte. El GPS del móvil y los servicios de mapas son proveedores, no entidades del negocio.

## Uso en PlantUML

Abrir `entidad_relacion.puml` en un visor PlantUML o copiar todo su contenido a un editor compatible. Para exportar con una instalación local:

```bash
plantuml -charset UTF-8 -tsvg docs/03-modelado/entidad_relacion.puml
```

`*` indica un atributo obligatorio; los atributos sin asterisco permiten nulos. `PK`, `FK` y `UK` indican claves primaria, foránea y única. Las líneas discontinuas hacia MongoDB indican referencias lógicas sin FK física.
