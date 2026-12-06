# Comunicación entre módulos de Trackfast

Este directorio documenta **cómo se comunican los módulos de Trackfast**, qué
datos intercambian, qué escenarios se presentan y qué protocolos y tecnologías
son adecuados para cada tramo de comunicación.

El análisis distingue de forma explícita entre lo **implementado** en el
repositorio y lo **propuesto** para etapas posteriores. Esta separación evita
presentar como existente un módulo que todavía no tiene código, como `ms-mapa` o
los mecanismos de notificación asíncrona.

---

## 1. Contenido del directorio

| Archivo | Descripción |
| --- | --- |
| [`FLUJOS_INTERACCION.md`](FLUJOS_INTERACCION.md) | Inventario de módulos, matriz de interacción, catálogo de escenarios y paso a paso de cada flujo. |
| [`REPORTE_PROTOCOLOS_COMUNICACION.md`](REPORTE_PROTOCOLOS_COMUNICACION.md) | Informe técnico de protocolos y tecnologías recomendados, con justificación y alternativas descartadas. |
| [`DIAGRAMAS_SECUENCIA.md`](DIAGRAMAS_SECUENCIA.md) | Diagramas de secuencia en Mermaid de todos los escenarios, más vistas generales de enrutamiento y persistencia. |
| [`diagramas/`](diagramas/) | Diagramas de secuencia en PlantUML (`.puml`), editables y exportables a PNG/SVG. |

---

## 2. Módulos y puertos

| Módulo | Responsabilidad | Puerto local | Persistencia | Estado |
| --- | --- | --- | --- | --- |
| **Aplicación Web (React)** | Gestión administrativa y seguimiento del cliente. | `5173` (desarrollo) | — | Implementado |
| **Aplicación Móvil (Kotlin)** | Operación del repartidor: recorridos, estados, incidencias y confirmación. | — | — | Implementado |
| **API Gateway (YARP)** | Punto de entrada único, validación JWT, CORS, límite de tasa y enrutamiento. | `10069` HTTP / `10070` HTTPS | Sin persistencia | Implementado |
| **ms-auth** | Autenticación, tokens, cuentas, roles y permisos. | `5081` | PostgreSQL `trackfast_auth` (5432) | Implementado |
| **ms-info** | Datos maestros: clientes, paquetes y repartidores. | `5080` | PostgreSQL `trackfast` (5432) | Implementado |
| **ms-entregas** | Recorridos, entregas, estados, incidencias y confirmación. | `5082` | PostgreSQL `trackfast_entregas` (5432) | Implementado |
| **ms-mapa** | Recolección GPS, trazabilidad y rutas. | No definido | MongoDB `trackfast` (27017) | Propuesto |
| **OSRM / OpenStreetMap** | Cálculo de rutas y datos geográficos. | Externo (HTTPS) | — | Propuesto |

> `ms-auth` y `gateway` viven en las ramas `feat/19-ms-auth` y `feat/20-gateway`.
> Sus contratos se usaron como fuente para este modelado.

---

## 3. Regla de comunicación general

```mermaid
flowchart LR
    subgraph Clientes["Aplicaciones cliente"]
        WEB["Aplicación Web<br/>React"]
        MOVIL["Aplicación Móvil<br/>Kotlin"]
    end

    GW["API Gateway<br/>YARP · JWT · CORS · Rate limit<br/>10069 / 10070"]

    subgraph Servicios["Microservicios C# / .NET"]
        AUTH["ms-auth<br/>5081"]
        INFO["ms-info<br/>5080"]
        ENT["ms-entregas<br/>5082"]
        MAPA["ms-mapa<br/>propuesto"]
    end

    subgraph Datos["Persistencia aislada"]
        PG_AUTH[("PostgreSQL<br/>trackfast_auth")]
        PG_INFO[("PostgreSQL<br/>trackfast")]
        PG_ENT[("PostgreSQL<br/>trackfast_entregas")]
        MONGO[("MongoDB<br/>trackfast")]
    end

    EXT["OSRM / OpenStreetMap<br/>propuesto"]

    WEB -->|"HTTPS + JSON + JWT"| GW
    MOVIL -->|"HTTPS + JSON + JWT"| GW

    GW -->|"HTTP/JSON"| AUTH
    GW -->|"HTTP/JSON"| INFO
    GW -->|"HTTP/JSON"| ENT
    GW -.->|"HTTP/JSON"| MAPA

    AUTH --> PG_AUTH
    INFO --> PG_INFO
    ENT --> PG_ENT
    ENT -->|"HTTP/JSON interno<br/>sin gateway"| INFO
    MAPA -.-> MONGO
    MAPA -.->|"HTTPS/JSON"| EXT
```

La regla central es:

1. **Todo el tráfico de clientes pasa por el gateway.** Las aplicaciones Web y
   Móvil no conocen las direcciones internas de los microservicios.
2. **Las llamadas entre microservicios no pasan por el gateway.** `ms-entregas`
   llama directamente a `ms-info` con un `HttpClient` tipado.
3. **Cada microservicio es dueño de su esquema.** No hay claves foráneas entre
   bases; las referencias son lógicas y se resuelven por HTTP.
4. **La validación del token es local.** El gateway y cada microservicio validan
   firma, emisor, audiencia y expiración con la clave compartida; no hay
   introspección por petición.
5. **Toda integración es síncrona y HTTP/JSON en la versión implementada.** Las
   propuestas de mensajería y tiempo real se documentan aparte.

---

## 4. Cómo visualizar los diagramas

### Mermaid

Los diagramas de [`DIAGRAMAS_SECUENCIA.md`](DIAGRAMAS_SECUENCIA.md) se renderizan
directamente en GitHub, GitLab o VS Code con la extensión de Markdown.

### PlantUML

Cada diagrama tiene su archivo `.puml` en [`diagramas/`](diagramas/).

- **VS Code:** instalar la extensión `jebbs.plantuml` y presionar `Alt + D`.
- **Navegador:** pegar el contenido en <https://www.planttext.com/> o en el
  servidor oficial de PlantUML.
- **Línea de comandos:**

  ```bash
  plantuml diagramas/01-inicio-sesion.puml
  ```

---

## 5. Convenciones de este documento

| Convención | Significado |
| --- | --- |
| **Implementado** | Existe en el código de la rama actual o en las ramas `feat/19-ms-auth` y `feat/20-gateway`. |
| **Propuesto** | Diseño recomendado para una etapa posterior; no hay código todavía. |
| **Contrato** | Ruta, método, DTO o código de error tomado de la documentación o del código del módulo. |
| **Referencia lógica** | Identificador UUID que apunta a una entidad de otro microservicio, sin FK entre bases. |
