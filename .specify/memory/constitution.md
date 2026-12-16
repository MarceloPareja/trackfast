<!--
Sync Impact Report
==================
Version change: (plantilla sin ratificar) → 1.0.0
Tipo de cambio: MAJOR inicial — primera ratificación del documento.

Principios definidos (antes eran marcadores de la plantilla):
- I.   Documentación como Fuente de Verdad (NON-NEGOTIABLE)
- II.  Microservicios con Límites de Dominio Explícitos
- III. Idioma Español y Terminología del Dominio
- IV.  Trazabilidad y Verificación de la Entrega
- V.   Calidad, Pruebas y Seguridad antes de Integrar (NON-NEGOTIABLE)

Secciones añadidas:
- Restricciones Técnicas y de Seguridad (antes sección 2 vacía)
- Flujo de Desarrollo y Puertas de Calidad (antes sección 3 vacía)
- Governance (antes reglas de gobernanza vacías)

Secciones eliminadas: ninguna.

Ajustes de plantilla:
- Se conservan los encabezados fijos de la plantilla (`## Core Principles`,
  `## Governance`); el contenido y las secciones 2 y 3 se redactan en español.
- Se retiran los comentarios de ejemplo del scaffold una vez reemplazados.

Elementos diferidos (TODO):
- Ninguno. La fecha de ratificación corresponde a la adopción inicial de este
  documento (2026-12-13); si el equipo registró una fecha de constitución
  anterior, debe corregirse aquí y en la línea de versión.

Dependencias de contexto usadas para derivar los principios:
- README.md (visión, actores, arquitectura, tecnologías)
- CONTRIBUTING.md y .github/pull_request_template.md (Definición de Terminado,
  convenciones de rama y commit)
- docs/proceso/PROCESO.md, docs/proceso/ENTORNOS.md, docs/proceso/DECISIONES.md
- docs/03-modelado/arquitectura_c4.md y docs/04-propuestas/Propuesta_Arquitectura_Sistema.md
-->

# TrackFast Constitution

## Core Principles

### I. Documentación como Fuente de Verdad (NON-NEGOTIABLE)

Toda funcionalidad DEBE originarse en la documentación aprobada del proyecto antes de
escribirse código. La documentación es el contrato con el cliente y la base de la
evaluación del avance.

- Ningún cambio de comportamiento se integra sin un requisito, historia de usuario o caso
  de uso que lo respalde, con trazabilidad declarada en el issue y el pull request.
- Los artefactos de especificación (`spec`, `plan`, `tasks`) preceden a la implementación;
  cualquier desviación DEBE reflejarse en la documentación dentro del mismo pull request.
- Los diagramas y modelos (C4, casos de uso, modelo E-R lógico y conceptual) se mantienen
  sincronizados con el código; un cambio de contrato o de modelo actualiza su documento.
- La documentación afectada se actualiza como parte de la Definición de Terminado, no como
  tarea posterior.

**Rationale**: el equipo es pequeño, las iteraciones duran de una a dos semanas y el cliente
valida entregables por reunión. Si el código adelanta a la documentación, se pierde la
trazabilidad que sostiene la aceptación del incremento.

### II. Microservicios con Límites de Dominio Explícitos

El sistema se construye como microservicios independientes; la autonomía de cada servicio es
una restricción de diseño, no una recomendación.

- Cada microservicio (`ms-auth`, `ms-info`, `ms-entregas`, microservicio de mapa) es dueño
  exclusivo de su base de datos. Está prohibido leer o escribir directamente la base de datos
  de otro servicio.
- Toda comunicación desde los clientes web y móvil pasa por el API Gateway (YARP); los
  servicios no exponen rutas públicas directas.
- La comunicación entre servicios usa HTTP/gRPC con contratos JSON versionados. No se
  comparten modelos de persistencia ni entidades de base de datos entre servicios.
- Cada servicio expone health checks, puede desplegarse de forma independiente y no requiere
  el despliegue simultáneo de los demás para arrancar.
- La autenticación y autorización por roles (JWT) se valida en el gateway y se revalida en el
  servicio destino. Solo los endpoints declarados como públicos (inicio de sesión y consulta
  de seguimiento del cliente) pueden omitir el control de acceso.
- Los servicios de dominio no dependen de servicios externos de mapas para operar; OSRM y
  OpenStreetMap se consumen desde el servicio de mapa detrás de una capa de abstracción.

**Rationale**: la arquitectura se eligió por tolerancia a fallos, despliegue y escalado
independientes. Compartir tablas o saltarse el gateway anula esas ventajas y convierte la
solución en un monolito distribuido.

### III. Idioma Español y Terminología del Dominio

Todo el código y la documentación se escriben en español, con terminología de dominio
uniforme entre servicios, interfaces y documentos.

- Nombres de clases, variables, métodos, endpoints, mensajes de error, comentarios, textos de
  interfaz y documentación se redactan en español.
- Los términos del dominio se usan de forma consistente: cliente, paquete, envío, repartidor,
  supervisor, recorrido, incidencia, entrega y código de verificación. No se admiten
  sinónimos improvisados para el mismo concepto.
- Las rutas de API se expresan en español y en plural bajo el patrón `/api/<dominio>/...`
  (por ejemplo, `/api/informacion/clientes`).
- Se admiten en inglés únicamente las palabras reservadas del lenguaje, los nombres de
  librerías y APIs de terceros, y los prefijos acordados de ramas y commits (`feat/`, `fix/`,
  `docs:`, `feat(Servicio-Modulo):`, etc.).
- Los identificadores de código se escriben sin tildes ni `ñ` para evitar problemas de
  codificación, conservando la palabra en español.

**Rationale**: el equipo, el cliente y la documentación comparten el español. Unificar el
lenguaje del dominio reduce ambigüedades en revisiones, pruebas y aceptación del entregable.

### IV. Trazabilidad y Verificación de la Entrega

El valor central del sistema es saber dónde está cada paquete y demostrar que llegó a su
destino. Todo cambio de estado DEBE ser auditable.

- Cada cambio de estado de paquete o envío registra estado anterior, estado nuevo, fecha y
  hora, actor responsable y motivo. El historial es de solo adición: no se sobrescriben ni se
  eliminan registros de estado.
- Toda incidencia reportada por el repartidor queda asociada a su envío y recorrido, con
  fecha, tipo y descripción, y es visible para el supervisor.
- Una entrega solo puede marcarse como completada si existe la verificación del código del
  cliente registrada con fecha y hora. No se admite cierre manual sin esa evidencia.
- Las ubicaciones se almacenan con marca de tiempo y se validan geográficamente (coordenadas
  dentro del territorio ecuatoriano) antes de persistirse.
- El seguimiento en tiempo real se limita a los envíos del cliente autenticado; ningún
  endpoint de monitoreo expone datos de clientes ajenos.

**Rationale**: sin historial inmutable ni verificación registrada, el sistema no puede
resolver disputas de entrega ni demostrar el avance que el cliente contrata.

### V. Calidad, Pruebas y Seguridad antes de Integrar (NON-NEGOTIABLE)

Ningún cambio llega a la rama principal sin evidencia de que funciona y de que no expone
datos sensibles.

- Todo pull request requiere pruebas automatizadas que pasen. La lógica de negocio nueva
  incluye pruebas unitarias y, cuando cruza servicios o contratos, pruebas de integración.
- Se cumplen las convenciones de rama y commit del repositorio, la revisión de al menos otro
  integrante del equipo y los criterios de la Definición de Terminado.
- Ningún secreto, credencial real o dato personal de cliente se versiona. La configuración se
  inyecta mediante variables de entorno o secretos del entorno de despliegue.
- Toda entrada externa se valida antes de persistirse: cédula ecuatoriana válida y única,
  celular único, correo con formato válido, coordenadas válidas y código de verificación
  único y aleatorio.
- No se integra código comentado, funciones incompletas ni marcadores de trabajo pendiente
  que afecten el comportamiento acordado para la iteración.

**Rationale**: la Definición de Terminado exige ausencia de ambigüedades y funciones
incompletas. Las pruebas y la revisión cruzada son el único mecanismo realista para cumplirlo
en un equipo de tres personas con entregas semanales.

## Restricciones Técnicas y de Seguridad

Estas restricciones derivan de la arquitectura aprobada y no pueden modificarse sin una
enmienda a esta constitución.

- **Backend**: C# sobre .NET (versión LTS fijada en `global.json` por el equipo). Endpoints
  REST documentados con OpenAPI/Swagger.
- **Frontend**: aplicación web en React.js para supervisores y clientes; aplicación móvil
  Android en Kotlin para repartidores.
- **Gateway**: YARP como único punto de entrada, con validación de JWT, CORS restringido a
  orígenes conocidos y limitación de peticiones.
- **Persistencia**: PostgreSQL para datos transaccionales (autenticación, información,
  entregas) y MongoDB para ubicaciones y trazas de rutas. Cada servicio administra su propia
  base de datos.
- **Despliegue**: contenedores Docker; orquestación con Kubernetes (Minikube en producción
  del curso) y Docker Compose para preproducción local. Las imágenes usan etiquetas de
  versión explícitas, nunca `latest`.
- **Entornos**: `Development`, `Testing`, `Staging` y `Production`, seleccionados con
  `ASPNETCORE_ENVIRONMENT`; los archivos `appsettings` de staging y producción no contienen
  valores reales.
- **Identificadores**: UUID para claves primarias y códigos de verificación generados de
  forma aleatoria y única por cliente.
- **Trazabilidad operativa**: cada servicio expone health checks y registra eventos con
  identificador de correlación para diagnosticar fallos en preproducción y producción.

## Flujo de Desarrollo y Puertas de Calidad

- **Metodología**: Scrum híbrido ágil/incremental con iteraciones de una a dos semanas,
  revisión semanal de avance con el cliente y retrospectiva al cierre del sprint.
- **Trabajo en ramas**: una rama por issue, con el patrón `tipo/número-descripcion`
  (`feat/`, `fix/`, `docs/`, `test/`, `refact/`, `chore/`, `misc/`). La rama principal se
  actualiza solo por pull request aprobado.
- **Commits**: convención `tipo(alcance):descripción` con alcance de servicio o módulo, por
  ejemplo `feat(ms-entregas):registrar incidencia`.
- **Puertas de calidad**: compilación sin errores, pruebas en verde, documentación afectada
  actualizada, revisión de otro integrante y aprobación del líder antes de integrar.
- **Definición de Terminado**: se aplica la tabla de `CONTRIBUTING.md`; el incremento se
  considera terminado solo con aprobación del equipo y del cliente, dentro del tiempo
  acordado y sin funciones pendientes de la planificación.
- **Despliegue**: ningún cambio llega a preproducción sin pasar por el entorno de pruebas;
  ningún cambio llega a producción sin validación en preproducción.
- **Retrospectiva**: las lecciones aprendidas se registran en `docs/proceso/retros/` y sus
  acciones se incorporan al backlog del siguiente sprint.

## Governance

Esta constitución prevalece sobre cualquier otra práctica o preferencia individual del
equipo. Cuando una guía de proceso, una plantilla o una convención contradiga un principio
aquí definido, prevalece la constitución y la guía debe corregirse.

- **Enmiendas**: cualquier integrante puede proponer una enmienda mediante un issue con la
  plantilla de propuestas, indicando el principio afectado, la justificación y el impacto en
  el código y la documentación existentes. La enmienda requiere aprobación del líder del
  proyecto y revisión de al menos otro integrante, y se integra por pull request sobre este
  archivo.
- **Versionado**: se aplica versionado semántico. MAJOR ante eliminación o redefinición
  incompatible de un principio; MINOR ante un principio nuevo o una expansión material de la
  guía; PATCH ante aclaraciones y correcciones que no cambian el significado.
- **Revisión de cumplimiento**: cada pull request verifica explícitamente el cumplimiento de
  los principios aplicables en su lista de verificación. La retrospectiva de cada sprint
  revisa desviaciones detectadas y su resolución. Toda excepción debe justificarse por
  escrito en el issue o pull request y aprobarse por el líder del proyecto.
- **Documentos de apoyo**: `README.md` (visión y arquitectura), `CONTRIBUTING.md`
  (Definición de Terminado), `docs/proceso/PROCESO.md` (flujo Scrum),
  `docs/proceso/ENTORNOS.md` (entornos y variables) y
  `docs/03-modelado/arquitectura_c4.md` (arquitectura C4).

**Version**: 1.0.0 | **Ratified**: 2026-12-13 | **Last Amended**: 2026-12-13
