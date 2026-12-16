# Herramientas del proceso: GitHub Spec Kit

Este documento describe cómo se usa **GitHub Spec Kit** en Trackfast: qué comandos están disponibles, qué artefactos generan y cómo se integran con el flujo Scrum, las ramas, los pull request y la constitución del repositorio definidos en [`PROCESO.md`](PROCESO.md).

> [!IMPORTANT]
> En este repositorio Spec Kit **ya está inicializado**. No es necesario (ni recomendable) volver a ejecutar `specify init` sobre el proyecto; para actualizarlo se usan los comandos de la sección [Instalación y actualización](#instalación-y-actualización).

## ¿Qué es Spec Kit y para qué se usa?

Spec Kit es un conjunto de herramientas de GitHub para **Desarrollo Guiado por Especificaciones (Spec-Driven Development, SDD)**: primero se escribe y valida qué debe hacer una funcionalidad, luego cómo se construirá, después las tareas concretas y finalmente el código. Los comandos se ejecutan **dentro del agente de IA** (en este caso OpenCode), no en la terminal, y cada uno genera artefactos versionables.

En Trackfast se usa para cumplir el principio **I. Documentación como Fuente de Verdad** de la [constitución](../../.specify/memory/constitution.md):

- Ninguna funcionalidad se implementa sin una especificación que la respalde.
- Los artefactos `spec`, `plan` y `tasks` preceden a la implementación y se versionan en la rama del issue.
- La constitución y la documentación aprobada (`docs/`) siguen siendo el contrato con el cliente; Spec Kit ayuda a traducirlas en un plan ejecutable y trazable.

## Estado en el repositorio

| Elemento | Valor actual |
| --- | --- |
| Versión de Spec Kit | `1.2.0` (según `.specify/init-options.json` e `.specify/integrations/opencode.manifest.json`) |
| Agente integrado | OpenCode (`integration: opencode`) |
| Scripts | PowerShell (`script: ps`) |
| Numeración de funcionalidades | Secuencial (`001`, `002`, …) |
| Constitución | `.specify/memory/constitution.md` (versión 1.0.0) |
| Comandos disponibles | `.opencode/commands/speckit.*.md` |
| Plantillas | `.specify/templates/` |
| Scripts auxiliares | `.specify/scripts/powershell/` |
| Workflow incluido | `.specify/workflows/speckit/workflow.yml` (`Full SDD Cycle`, versión 1.0.1) |

La especificación activa se registra en `.specify/feature.json`, que apunta a la carpeta de la funcionalidad en curso.

## Requisitos e instalación

### Requisitos para usar la CLI `specify`

Solo se necesitan si hay que instalar, actualizar o gestionar extensiones y workflows. Los comandos `/speckit.*` dentro de OpenCode funcionan con los archivos ya presentes en `.opencode/commands/`.

| Requisito | Nota |
| --- | --- |
| Python 3.11 o superior | Necesario para la CLI. |
| `uv` | Gestor de instalación recomendado por Spec Kit. |
| PowerShell 7 o superior | En Windows, porque los scripts del proyecto son de PowerShell. |
| Git | El repositorio ya lo requiere. |

Instalación de la CLI (referencia, no hay que repetirla en cada equipo si ya está instalada):

```powershell
uv tool install specify-cli
```

Inicialización de un proyecto **nuevo** (solo como referencia; no ejecutar en este repositorio):

```powershell
specify init --here --integration opencode --script ps
```

### Instalación y actualización

Para actualizar la CLI y los archivos del proyecto sin perder la constitución ni las especificaciones:

```powershell
# 1. Actualizar la CLI
specify self check
specify self upgrade

# 2. Revisar el estado de la integración
specify integration status

# 3. Actualizar los archivos de la integración OpenCode
specify integration upgrade opencode

# 4. Actualizar extensiones instaladas, si las hay
specify extension update
```

> [!NOTE]
> En Windows, si `specify self upgrade` instaló la CLI con `uv`, el propio comando imprime la instrucción exacta que debe ejecutarse después de que termine. `specify integration upgrade` no modifica `.specify/memory/constitution.md` ni la carpeta `specs/`. Si se personalizaron plantillas o scripts, conviene confirmar los cambios con `git diff` antes de continuar. Evitar `specify init --here --force` salvo como recuperación y con los cambios ya confirmados en Git.

## Comandos disponibles

Los comandos se escriben en el chat de OpenCode con el prefijo `/speckit.` seguido del nombre del archivo en `.opencode/commands/`. El texto entre corchetes es el argumento (`$ARGUMENTS`) que se pasa al comando.

| Comando | Para qué sirve | Cuándo usarlo | Artefactos que produce o modifica |
| --- | --- | --- | --- |
| `/speckit.constitution [principios o cambio]` | Crear o actualizar la constitución del proyecto. | Al inicio del proyecto o cuando se apruebe una enmienda. | `.specify/memory/constitution.md` y su reporte de impacto. |
| `/speckit.specify [descripción funcional]` | Crear la especificación de una funcionalidad a partir de una descripción en lenguaje natural. | Al iniciar una funcionalidad o un issue de tipo historia. | `specs/NNN-nombre/spec.md`, `checklists/requirements.md`, `.specify/feature.json`. |
| `/speckit.clarify [áreas opcionales]` | Detectar ambigüedades en la especificación y resolverlas con hasta 5 preguntas dirigidas. | Después de `specify` y antes de `plan`. | Actualiza `spec.md` con las respuestas. |
| `/speckit.checklist [dominio]` | Generar una lista de verificación de **calidad de los requisitos** (no de pruebas de implementación). | Durante la revisión de una especificación, por ejemplo antes de `plan`. | `specs/NNN-nombre/checklists/<dominio>.md`. |
| `/speckit.plan [restricciones técnicas]` | Elaborar el plan de implementación y el diseño técnico. | Después de cerrar la especificación. | `plan.md`, `research.md`, `data-model.md`, `contracts/`, `quickstart.md`. |
| `/speckit.tasks` | Desglosar el plan en tareas ordenadas por dependencias. | Después de aprobar el plan. | `specs/NNN-nombre/tasks.md`. |
| `/speckit.analyze` | Revisar de forma no destructiva la consistencia entre `spec.md`, `plan.md`, `tasks.md` y la constitución. | Después de `tasks` y antes de `implement`. | Reporte de hallazgos; no modifica archivos. |
| `/speckit.implement` | Ejecutar las tareas de `tasks.md` en el código del proyecto. | Cuando las tareas están revisadas y aprobadas. | Código fuente, pruebas, documentación y casillas marcadas en `tasks.md`. |
| `/speckit.converge` | Comparar el código actual con `spec.md`, `plan.md` y `tasks.md` y añadir a `tasks.md` el trabajo pendiente. | Cuando la implementación quedó incompleta o se desvió de la especificación. | Tareas nuevas en `tasks.md`; después se ejecuta de nuevo `implement`. |
| `/speckit.taskstoissues` | **Obsoleto.** Convertir tareas en issues de GitHub. | Solo si se necesita el comportamiento antiguo. | Reemplazo recomendado: `specify extension add github` y `/speckit.github.taskstoissues`. |

### Notas por comando

- **`constitution`**: solo debe modificar la constitución. Según su gobernanza, una enmienda se propone con la plantilla de propuestas de `.github/ISSUE_TEMPLATE/`, requiere aprobación del líder y revisión de otro integrante, y entra por pull request.
- **`specify`**: describe el **qué** y el **para qué** en español y con la terminología del dominio (cliente, paquete, envío, repartidor, supervisor, recorrido, incidencia, entrega, código de verificación). No impongas detalles de implementación en este paso; para eso está `plan`.
- **`clarify`**: responde las preguntas en el chat. Si el requisito ya está claro en la documentación aprobada, puede omitirse, pero no debe saltarse cuando la especificación tenga huecos.
- **`checklist`**: es una revisión de la redacción de los requisitos (completitud, claridad, consistencia, cobertura). Sus casillas las marca quien revisa; el comando no las marca automáticamente.
- **`plan`**: aquí sí se indican restricciones técnicas: C#/.NET, PostgreSQL, MongoDB, YARP, JWT, React, Kotlin, Docker, Kubernetes, etc., respetando la constitución y la [arquitectura](../../README.md#descripción-de-la-arquitectura).
- **`tasks`**: las tareas se numeran y ordenan por fases y dependencias; las que pueden ejecutarse en paralelo se marcan con `[P]`.
- **`analyze`**: úsalo antes de implementar para detectar requisitos duplicados, tareas sin cobertura o contradicciones con la constitución. No sustituye la revisión humana.
- **`implement`**: ejecuta el plan; si una tarea no se puede completar, debe quedar documentada y no marcarse como terminada.
- **`converge`**: se repite el ciclo `converge` → `implement` hasta que no queden tareas pendientes.

## Estructura de artefactos

```text
trackfast/
├── .specify/
│   ├── memory/
│   │   └── constitution.md        # Constitución del proyecto (fuente de principios)
│   ├── scripts/powershell/        # Scripts de apoyo (numeración, prerrequisitos, plan, tareas)
│   ├── templates/                 # Plantillas de spec, plan, tasks, checklist y constitución
│   ├── workflows/speckit/         # Workflow "Full SDD Cycle" con puertas de revisión
│   ├── integrations/              # Manifiestos de las integraciones instaladas
│   ├── feature.json               # Funcionalidad activa (lo actualiza /speckit.specify)
│   ├── init-options.json          # Opciones de inicialización (versión, integración, scripts)
│   └── integration.json
├── .opencode/
│   └── commands/
│       └── speckit.*.md           # Comandos disponibles en OpenCode
└── specs/
    └── NNN-nombre-funcionalidad/  # Una carpeta por funcionalidad, numeración secuencial
        ├── spec.md                # Especificación (obligatoria)
        ├── plan.md                # Plan técnico
        ├── research.md            # Decisiones e investigación técnica
        ├── data-model.md          # Modelo de datos de la funcionalidad
        ├── quickstart.md          # Guía de validación / escenarios de prueba
        ├── contracts/             # Contratos de API u otros artefactos de interfaz
        ├── checklists/            # Listas de calidad de requisitos
        └── tasks.md               # Tareas ordenadas y ejecutables
```

No todos los archivos se generan siempre: dependen de la funcionalidad y del tipo de proyecto. Los mínimos para implementar son `spec.md`, `plan.md` y `tasks.md`.

## Flujo de acciones

```mermaid
flowchart LR
    A["/speckit.specify<br/>descripción funcional"] --> B["/speckit.clarify<br/>resolver ambigüedades"]
    B --> C["/speckit.checklist<br/>(opcional)"]
    C --> D["/speckit.plan<br/>diseño técnico"]
    D --> E["/speckit.tasks<br/>desglose de tareas"]
    E --> F["/speckit.analyze<br/>consistencia"]
    F --> G{"¿Sin hallazgos<br/>bloqueantes?"}
    G -- "No: corregir<br/>spec / plan / tasks" --> D
    G -- Sí --> H["/speckit.implement<br/>ejecutar tareas"]
    H --> I["/speckit.converge<br/>verificar avance real"]
    I --> J{"¿Convergió?"}
    J -- No --> H
    J -- Sí --> K["Revisión, PR<br/>e integración"]
```

### Flujo recomendado paso a paso

1. **Preparar el trabajo** (según [`PROCESO.md`](PROCESO.md)):
   - Tener un issue con la plantilla de historia (`.github/ISSUE_TEMPLATE/historia.md`) y trazabilidad con requisitos o casos de uso.
   - Crear la rama con la convención `tipo/número-descripción`, por ejemplo `feat/12-registrar-incidencia`.
   - Revisar que la constitución y la documentación de `docs/` cubran el requisito.

2. **Especificar** (dentro de OpenCode, en la rama del issue):

   ```text
   /speckit.specify Registrar una incidencia durante la entrega: el repartidor indica tipo y descripción, la incidencia queda asociada al envío y al recorrido, y el supervisor puede consultarla.
   ```

   Revisar `specs/NNN-nombre/spec.md` y complementar con `checklists/requirements.md`.

3. **Aclarar**:

   ```text
   /speckit.clarify
   ```

   Responder las preguntas y verificar que las respuestas quedaron registradas en `spec.md`.

4. **Revisar la calidad de los requisitos** (opcional pero recomendado para funcionalidades nuevas o con reglas de negocio):

   ```text
   /speckit.checklist seguridad y validaciones
   ```

5. **Planificar**:

   ```text
   /speckit.plan Usar .NET con PostgreSQL para ms-entregas, exponer el endpoint a través del gateway y seguir los principios de la constitución.
   ```

   Revisar `plan.md`, `data-model.md`, `contracts/` y `research.md`. Corregir el plan si contradice la constitución o la arquitectura.

6. **Generar tareas**:

   ```text
   /speckit.tasks
   ```

7. **Analizar consistencia**:

   ```text
   /speckit.analyze
   ```

   Resolver los hallazgos antes de pasar a la implementación.

8. **Implementar**:

   ```text
   /speckit.implement
   ```

9. **Converger**:

   ```text
   /speckit.converge
   ```

   Si añade tareas pendientes, ejecutar de nuevo `/speckit.implement` y repetir hasta que el reporte indique que convergió.

10. **Cerrar el ciclo**:
    - Confirmar que `spec.md`, `plan.md`, `tasks.md` y la documentación afectada de `docs/` quedaron actualizados.
    - Abrir el pull request con la plantilla de `.github/pull_request_template.md`, enlazando el issue en `Closes`.
    - Cumplir la Definición de Terminado de [`CONTRIBUTING.md`](../../CONTRIBUTING.md): aprobación del equipo y del cliente, pruebas en verde, sin funciones pendientes y revisión de otro integrante.

### Flujo para cambios pequeños

Para un ajuste acotado o un defecto con causa clara se puede acortar el ciclo:

```text
/speckit.specify <descripción del cambio>
/speckit.plan <restricciones necesarias>
/speckit.tasks
/speckit.analyze
/speckit.implement
```

Aun así, `spec.md`, `plan.md` y `tasks.md` deben quedar en la rama del issue y la documentación afectada debe actualizarse en el mismo pull request.

### Workflow automatizado `Full SDD Cycle`

El repositorio incluye el workflow `speckit` en `.specify/workflows/speckit/workflow.yml`. Encadena `specify` → puerta de revisión de la especificación → `plan` → puerta de revisión del plan → `tasks` → `implement`. Las puertas permiten aprobar o rechazar; un rechazo aborta la ejecución.

Comandos de la CLI (desde la raíz del proyecto):

```powershell
# Ver workflows disponibles y el detalle del workflow
specify workflow search
specify workflow info speckit

# Instalar o actualizar el workflow incluido
specify workflow add speckit

# Iniciar una ejecución con la descripción de la funcionalidad
specify workflow run speckit --input spec="Registrar una incidencia durante la entrega"

# Consultar estado y reanudar una ejecución pausada en una puerta de revisión
specify workflow status
specify workflow status <run_id>
specify workflow resume <run_id>
```

- Cada ejecución tiene su propio `run_id` y estado persistido.
- En una terminal interactiva, la puerta pide el veredicto; si no la hay, la ejecución se pausa hasta `resume`.
- La versión del workflow instalada en el repositorio es `1.0.1`. En versiones `1.0.2+` del workflow con CLI `0.15.1+` se pueden pasar veredictos directamente, por ejemplo `specify workflow resume <run_id> --input speckit_review_spec_verdict=approve` y `--input speckit_review_plan_verdict=approve`.
- Si el proyecto aún no tiene el workflow instalado, se añade con `specify workflow add speckit`.

El workflow automatizado no reemplaza la revisión humana ni los pasos de `PROCESO.md`: sirve para ejecutar el ciclo SDD de forma repetible y con puertas explícitas.

## Integración con el proceso de Trackfast

| Fase de `PROCESO.md` | Uso de Spec Kit |
| --- | --- |
| 1. Planificar el Sprint | El issue de historia y su trazabilidad alimentan `/speckit.specify`. La rama `tipo/número-descripción` se crea antes de generar artefactos. |
| 2. Desarrollar en Ramas | Se ejecutan `specify`, `clarify`, `plan`, `tasks`, `analyze` e `implement` en la rama del issue. Los artefactos de `specs/NNN-nombre/` se confirman junto con el código. |
| 3. Revisar e Integrar | El pull request incluye la especificación, el plan, las tareas y la documentación actualizada. La revisión del líder y de otro integrante valida también el cumplimiento de la constitución. |
| 4. Revisar el Sprint | El incremento se valida contra los criterios de aceptación del issue y de `spec.md`. |
| 5. Retrospectiva | Las lecciones sobre el uso de la herramienta se registran en `docs/proceso/retros/` y las mejoras se incorporan al backlog. |

Reglas prácticas:

- **Una funcionalidad, un issue, una rama, una carpeta `specs/NNN-nombre/`.** No mezclar funcionalidades distintas en la misma especificación.
- **Commits** con la convención `tipo(alcance):descripción` (por ejemplo `docs(proceso):documentar Spec Kit` o `feat(ms-entregas):registrar incidencia`).
- **Idioma**: especificaciones, planes, tareas y prompts en español, con la terminología del dominio.
- **Documentación**: si la implementación cambia un contrato, un diagrama o un modelo, se actualiza el documento correspondiente de `docs/` en el mismo pull request.
- **Constitución**: prevalece sobre cualquier preferencia. Si una especificación o un plan la contradice, se corrige el artefacto o se tramita una enmienda según su sección de gobernanza.
- **Trazabilidad**: enlazar el issue en el pull request y, cuando aplique, los requisitos o casos de uso que cubre la funcionalidad.

## Buenas prácticas y errores comunes

- **Revisar cada artefacto antes de avanzar.** Especialmente `spec.md` antes de `plan` y `tasks.md` antes de `implement`.
- **No saltar `clarify` cuando hay dudas.** Las ambigüedades que llegan a la implementación se convierten en retrabajo.
- **No mezclar el qué con el cómo.** La tecnología y las restricciones van en `plan`, no en `specify`.
- **No editar `tasks.md` a mano sin actualizar `spec.md` o `plan.md`.** Si cambia el alcance, se actualiza el artefacto que corresponda y se regenera o ajusta lo necesario.
- **No ejecutar `specify init --here --force` sin revisar el diff.** Para actualizar archivos administrados se usa `specify integration upgrade opencode`.
- **No versionar secretos ni datos personales reales** en especificaciones, planes o ejemplos; usar datos ficticios como los de [`DECISIONES.md`](DECISIONES.md).
- **No dejar tareas sin marcar como terminadas si no hay evidencia**: pruebas en verde y documentación actualizada son parte de la Definición de Terminado.

## Referencias

- Repositorio oficial de GitHub Spec Kit: <https://github.com/github/spec-kit>
- Documentación oficial de Spec Kit: <https://github.github.io/spec-kit/>
- Guía de actualización de Spec Kit: <https://github.github.io/spec-kit/upgrade.html>
- Workflows de Spec Kit: <https://github.github.io/spec-kit/workflows/overview.html>
- Constitución de Trackfast: [`.specify/memory/constitution.md`](../../.specify/memory/constitution.md)
- Proceso Scrum: [`PROCESO.md`](PROCESO.md)
- Entornos y variables: [`ENTORNOS.md`](ENTORNOS.md)
- Reglas de contribución y Definición de Terminado: [`CONTRIBUTING.md`](../../CONTRIBUTING.md)
