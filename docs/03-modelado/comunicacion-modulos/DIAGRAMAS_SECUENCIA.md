# Diagramas de secuencia

Este documento contiene los diagramas de secuencia de los escenarios de
comunicación de Trackfast en formato **Mermaid**. Cada diagrama tiene su
equivalente editable en **PlantUML**, dentro de la carpeta [`diagramas/`](diagramas/).

| # | Escenario | Mermaid | PlantUML |
| --- | --- | --- | --- |
| E01 | Inicio de sesión | [Ver](#e01-inicio-de-sesión) | [`01-inicio-sesion.puml`](diagramas/01-inicio-sesion.puml) |
| E02 | Renovación y cierre de sesión | [Ver](#e02-renovación-y-cierre-de-sesión) | [`02-renovacion-cierre-sesion.puml`](diagramas/02-renovacion-cierre-sesion.puml) |
| E03 | Solicitud autenticada por el gateway | [Ver](#e03-solicitud-autenticada-por-el-gateway) | [`03-solicitud-autenticada.puml`](diagramas/03-solicitud-autenticada.puml) |
| E04 | Gestión de clientes | [Ver](#e04-gestión-de-clientes) | [`04-gestion-cliente.puml`](diagramas/04-gestion-cliente.puml) |
| E05 | Creación de recorrido y entrega | [Ver](#e05-creación-de-recorrido-y-entrega) | [`05-creacion-recorrido-entrega.puml`](diagramas/05-creacion-recorrido-entrega.puml) |
| E06 | Consulta del contexto de entrega | [Ver](#e06-consulta-del-contexto-de-entrega) | [`06-consulta-contexto-entrega.puml`](diagramas/06-consulta-contexto-entrega.puml) |
| E07 | Cambio de estado de la entrega | [Ver](#e07-cambio-de-estado-de-la-entrega) | [`07-cambio-estado-entrega.puml`](diagramas/07-cambio-estado-entrega.puml) |
| E08 | Reporte de incidencia | [Ver](#e08-reporte-de-incidencia) | [`08-reporte-incidencia.puml`](diagramas/08-reporte-incidencia.puml) |
| E09 | Confirmación de entrega | [Ver](#e09-confirmación-de-entrega) | [`09-confirmacion-entrega.puml`](diagramas/09-confirmacion-entrega.puml) |
| E10 | Monitoreo en tiempo real *(propuesto)* | [Ver](#e10-monitoreo-en-tiempo-real-propuesto) | [`10-monitoreo-mapa.puml`](diagramas/10-monitoreo-mapa.puml) |
| E11 | Notificación asíncrona *(propuesto)* | [Ver](#e11-notificación-asíncrona-propuesto) | [`11-notificacion-asincrona.puml`](diagramas/11-notificacion-asincrona.puml) |

---

## E01. Inicio de sesión

```mermaid
sequenceDiagram
    autonumber
    actor U as Usuario
    participant WEB as App Web / Móvil
    participant GW as API Gateway
    participant AUTH as ms-auth
    participant DB as PostgreSQL auth

    U->>WEB: Ingresa usuario y clave
    WEB->>GW: POST /api/autenticacion/iniciar-sesion
    Note over GW: Ruta anónima<br/>CORS + rate limit
    GW->>AUTH: YARP reenvía la petición
    AUTH->>DB: Buscar cuenta, rol y permisos
    DB-->>AUTH: Cuenta y permisos
    AUTH->>AUTH: Verifica PBKDF2 y cuenta activa

    alt Credenciales válidas
        AUTH->>DB: Actualiza último inicio de sesión
        AUTH->>AUTH: Genera JWT (15 min) y refresh token (7 días)
        AUTH->>DB: Guarda hash SHA-256 del refresh token
        DB-->>AUTH: OK
        AUTH-->>GW: 200 TokenDto
        GW-->>WEB: 200 accessToken + refreshToken
        WEB-->>U: Sesión iniciada
    else Credenciales inválidas
        AUTH-->>GW: 401 autenticacion.credenciales_invalidas
        GW-->>WEB: 401 problem+json
    end
```

---

## E02. Renovación y cierre de sesión

```mermaid
sequenceDiagram
    autonumber
    actor U as Usuario
    participant WEB as App Web / Móvil
    participant GW as API Gateway
    participant AUTH as ms-auth
    participant DB as PostgreSQL auth

    alt Renovar tokens
        WEB->>GW: POST /api/autenticacion/renovar {refreshToken}
        Note over GW: Ruta anónima<br/>El access token puede estar expirado
        GW->>AUTH: YARP reenvía la petición
        AUTH->>DB: Buscar hash del refresh token
        DB-->>AUTH: Token encontrado
        AUTH->>AUTH: Verifica revocación y expiración
        alt Refresh token vigente
            AUTH->>DB: Revoca el anterior y guarda el nuevo hash
            AUTH-->>GW: 200 nuevo accessToken + refreshToken
            GW-->>WEB: 200 TokenDto
            WEB-->>U: Sesión renovada
        else Refresh token inválido
            AUTH-->>GW: 401 autenticacion.refresh_invalido
            GW-->>WEB: 401 problem+json
        end
    else Cerrar sesión
        WEB->>GW: POST /api/autenticacion/cerrar-sesion + Bearer
        GW->>GW: Valida JWT localmente
        GW->>AUTH: Reenvía la petición
        AUTH->>DB: Marca refresh token como revocado
        DB-->>AUTH: OK
        AUTH-->>GW: 204 No Content
        GW-->>WEB: 204 No Content
        WEB-->>U: Sesión cerrada
    end
```

---

## E03. Solicitud autenticada por el gateway

```mermaid
sequenceDiagram
    autonumber
    actor U as Usuario
    participant APP as App Web / Móvil
    participant GW as API Gateway
    participant MS as Microservicio destino
    participant DB as PostgreSQL del servicio

    U->>APP: Ejecuta una operación
    APP->>GW: Petición + Bearer + X-Correlation-Id
    GW->>GW: CorrelationIdMiddleware
    GW->>GW: Rate limit 200 req/min

    alt Token inválido o ausente
        GW-->>APP: 401 autenticacion.token_invalido
    else Token válido
        GW->>GW: Valida firma, emisor, audiencia y expiración
        alt Rol insuficiente
            GW-->>APP: 403 autenticacion.permiso_denegado
        else Autorizado
            GW->>MS: YARP reenvía Authorization y correlación
            MS->>MS: Vuelve a validar el JWT localmente
            MS->>DB: Consulta o escribe
            DB-->>MS: Resultado
            MS-->>GW: 200 JSON
            GW-->>APP: 200 JSON + X-Correlation-Id
            APP-->>U: Resultado
        end
    end
```

---

## E04. Gestión de clientes

```mermaid
sequenceDiagram
    autonumber
    actor A as Administrador
    participant WEB as App Web
    participant GW as API Gateway
    participant INFO as ms-info
    participant DB as PostgreSQL info

    A->>WEB: Completa el formulario de cliente
    WEB->>GW: POST /api/informacion/clientes + JWT
    GW->>GW: Valida JWT
    GW->>INFO: YARP reenvía la petición
    INFO->>INFO: Valida cédula, celular y ubicación

    alt Datos inválidos
        INFO-->>GW: 400 solicitud.invalida
        GW-->>WEB: 400 problem+json
    else Datos válidos
        INFO->>DB: INSERT cliente + índices únicos
        alt Conflicto de unicidad
            DB-->>INFO: Violación de índice único
            INFO-->>GW: 409 cliente.cedula_duplicada / celular_duplicado
            GW-->>WEB: 409 problem+json
        else Inserción correcta
            DB-->>INFO: Cliente persistido
            INFO-->>GW: 201 Created + Location + codVerificacion
            GW-->>WEB: 201 Created
            WEB-->>A: Cliente registrado
        end
    end

    Note over INFO,DB: El código de verificación solo se devuelve al crear.<br/>Las consultas no lo incluyen.
```

---

## E05. Creación de recorrido y entrega

```mermaid
sequenceDiagram
    autonumber
    actor S as Supervisor
    participant WEB as App Web
    participant GW as API Gateway
    participant ENT as ms-entregas
    participant DB as PostgreSQL entregas

    S->>WEB: Crea un recorrido diario
    WEB->>GW: POST /api/entregas/recorridos + JWT
    GW->>ENT: YARP reenvía la petición
    ENT->>DB: INSERT recorrido
    DB-->>ENT: OK
    ENT-->>GW: 201 Created + Location
    GW-->>WEB: 201 Created

    S->>WEB: Asigna paquete y cliente
    WEB->>GW: POST /api/entregas + JWT
    GW->>ENT: YARP reenvía la petición
    ENT->>DB: Verifica que el recorrido exista
    alt Recorrido inexistente
        ENT-->>GW: 404 recorrido.no_encontrado
        GW-->>WEB: 404 problem+json
    else Recorrido válido
        ENT->>ENT: Genera codigoConfirmacion de 12 caracteres
        ENT->>DB: INSERT entrega + estado_entrega + estado_paquete
        DB-->>ENT: OK
        ENT-->>GW: 201 Created EntregaDto
        GW-->>WEB: 201 Created
        WEB-->>S: Entrega asignada
    end

    Note over ENT,DB: Los UUID de cliente y paquete son referencias lógicas.<br/>No se consulta ms-info en este flujo.
```

---

## E06. Consulta del contexto de entrega

```mermaid
sequenceDiagram
    autonumber
    actor U as Usuario
    participant APP as App Web / Móvil
    participant GW as API Gateway
    participant ENT as ms-entregas
    participant DBE as PostgreSQL entregas
    participant INFO as ms-info
    participant DBI as PostgreSQL info

    U->>APP: Consulta el detalle de una entrega
    APP->>GW: GET /api/entregas/{id}/contexto + JWT
    GW->>ENT: YARP reenvía la petición
    ENT->>DBE: SELECT entrega + recorrido
    DBE-->>ENT: Entrega y recorrido

    Note over ENT,INFO: Llamada interna directa.<br/>No pasa por el gateway.

    ENT->>INFO: GET /api/informacion/clientes/{id}<br/>Authorization + X-Correlation-Id
    INFO->>DBI: SELECT cliente
    DBI-->>INFO: Cliente
    INFO-->>ENT: 200 ClienteResumen

    ENT->>INFO: GET /api/informacion/paquetes/{id}
    INFO->>DBI: SELECT paquete
    DBI-->>INFO: Paquete
    INFO-->>ENT: 200 / 404 PaqueteResumen

    ENT->>INFO: GET /api/informacion/repartidores/{id}
    INFO->>DBI: SELECT repartidor
    DBI-->>INFO: Repartidor
    INFO-->>ENT: 200 / 404 RepartidorResumen

    alt ms-info no responde
        ENT-->>GW: 503 servicio.info_no_disponible
        GW-->>APP: 503 problem+json
    else Respuesta completa
        ENT->>ENT: Compone ContextoEntregaDto
        ENT-->>GW: 200 contexto
        GW-->>APP: 200 JSON
        APP-->>U: Muestra entrega, cliente, paquete y repartidor
    end
```

---

## E07. Cambio de estado de la entrega

```mermaid
sequenceDiagram
    autonumber
    actor R as Repartidor
    participant APP as App Móvil / Web
    participant GW as API Gateway
    participant ENT as ms-entregas
    participant DB as PostgreSQL entregas

    R->>APP: Cambia el estado de la entrega
    APP->>GW: PATCH /api/entregas/{id}/estado + JWT
    GW->>ENT: YARP reenvía la petición
    ENT->>ENT: Normaliza el estado recibido

    alt Estado desconocido
        ENT-->>GW: 400 solicitud.invalida
        GW-->>APP: 400 problem+json
    else Estado conocido
        ENT->>DB: SELECT entrega
        alt Entrega inexistente
            ENT-->>GW: 404 entrega.no_encontrada
            GW-->>APP: 404 problem+json
        else Entrega existe
            ENT->>ENT: Valida la transición
            alt Transición inválida
                ENT-->>GW: 409 entrega.estado_invalido
                GW-->>APP: 409 problem+json
            else Transición válida
                ENT->>DB: UPDATE entrega + INSERT estado_entrega
                opt Cambia el estado del paquete
                    ENT->>DB: INSERT estado_paquete
                end
                DB-->>ENT: OK
                ENT-->>GW: 200 EntregaDto
                GW-->>APP: 200 JSON
                APP-->>R: Estado actualizado
            end
        end
    end
```

---

## E08. Reporte de incidencia

```mermaid
sequenceDiagram
    autonumber
    actor R as Repartidor
    participant APP as App Móvil
    participant GW as API Gateway
    participant ENT as ms-entregas
    participant DB as PostgreSQL entregas

    R->>APP: Reporta una incidencia
    APP->>GW: POST /api/entregas/{id}/incidencias + JWT
    GW->>ENT: YARP reenvía la petición
    ENT->>DB: SELECT entrega

    alt Entrega inexistente
        ENT-->>GW: 404 entrega.no_encontrada
        GW-->>APP: 404 problem+json
    else Entrega finalizada
        ENT-->>GW: 409 entrega.estado_invalido
        GW-->>APP: 409 problem+json
    else Entrega abierta
        ENT->>DB: INSERT incidencia
        opt La entrega estaba En progreso
            ENT->>DB: UPDATE a Retrasada + INSERT estado_entrega + estado_paquete
        end
        DB-->>ENT: OK
        ENT-->>GW: 201 Created IncidenciaDto
        GW-->>APP: 201 Created
        APP-->>R: Incidencia registrada
    end

    Note over ENT,DB: Flujo propuesto E11: publicar un evento<br/>para notificar al cliente sin bloquear la respuesta.
```

---

## E09. Confirmación de entrega

```mermaid
sequenceDiagram
    autonumber
    actor R as Repartidor / Cliente
    participant APP as App Móvil / Web
    participant GW as API Gateway
    participant ENT as ms-entregas
    participant DB as PostgreSQL entregas

    R->>APP: Escanea el QR o ingresa el código
    APP->>GW: POST /api/entregas/{id}/confirmar + JWT
    GW->>ENT: YARP reenvía la petición
    ENT->>DB: SELECT entrega

    alt Entrega inexistente
        ENT-->>GW: 404 entrega.no_encontrada
    else Estado no permitido
        ENT-->>GW: 409 entrega.estado_invalido
    else Código incorrecto
        ENT-->>GW: 400 entrega.codigo_invalido
    else Código correcto
        ENT->>DB: UPDATE a Completada + estado_entrega + estado_paquete Entregado
        DB-->>ENT: OK
        ENT-->>GW: 200 EntregaDto
        GW-->>APP: 200 JSON
        APP-->>R: Entrega confirmada
    end

    Note over ENT,DB: La comparación es local contra codigoConfirmacion.<br/>La verificación del código del cliente en ms-info es una mejora propuesta.
```

---

## E10. Monitoreo en tiempo real *(propuesto)*

```mermaid
sequenceDiagram
    autonumber
    actor R as Repartidor
    actor C as Cliente
    participant MOVIL as App Móvil
    participant WEB as App Web
    participant GW as API Gateway
    participant MAPA as ms-mapa (propuesto)
    participant MONGO as MongoDB
    participant OSRM as OSRM / OSM

    R->>MOVIL: Captura posiciones GPS
    MOVIL->>GW: POST /api/mapa/posiciones + JWT
    GW->>MAPA: YARP reenvía la petición
    MAPA->>MONGO: INSERT posiciones (BSON)
    MONGO-->>MAPA: OK

    opt Cálculo de ruta
        MAPA->>OSRM: HTTPS/JSON GET /route
        OSRM-->>MAPA: Ruta + ETA
        MAPA->>MONGO: Guarda ruta calculada
    end

    MAPA-->>GW: 202 Accepted
    GW-->>MOVIL: 202 Accepted

    C->>WEB: Abre el seguimiento del paquete
    WEB->>GW: GET /api/mapa/entregas/{id}/recorrido + JWT
    GW->>MAPA: YARP reenvía la petición
    MAPA->>MONGO: Consulta posiciones y ruta
    MONGO-->>MAPA: Traza
    MAPA-->>GW: 200 GeoJSON
    GW-->>WEB: 200 GeoJSON
    WEB-->>C: Dibuja el recorrido

    opt Actualización en vivo
        MAPA-->>GW: SSE / WebSocket
        GW-->>WEB: Posiciones en tiempo real
    end

    Note over MAPA: Módulo propuesto.<br/>No existe código en el repositorio actual.
```

---

## E11. Notificación asíncrona *(propuesto)*

```mermaid
sequenceDiagram
    autonumber
    participant ENT as ms-entregas
    participant DB as PostgreSQL entregas
    participant OUT as Outbox Publisher
    participant MQ as RabbitMQ
    participant NOTI as Servicio de notificaciones
    participant CLIENTE as App Web / Móvil

    ENT->>DB: Transacción: incidencia + estado + evento outbox
    DB-->>ENT: COMMIT
    OUT->>DB: Lee eventos pendientes
    OUT->>MQ: Publica entrega.incidencia.reportada
    MQ-->>NOTI: Entrega el evento
    NOTI->>NOTI: Valida idempotencia por eventId
    NOTI->>MQ: ACK

    alt Envío exitoso
        NOTI-->>CLIENTE: Push / SSE / WebSocket
    else Falla el envío
        NOTI->>MQ: Reintento con backoff
        MQ-->>NOTI: Reentrega
    end

    Note over ENT,MQ: Patrón Transactional Outbox.<br/>Flujo propuesto, no implementado.
```

---

## Vista general de enrutamiento

```mermaid
flowchart LR
    subgraph Clientes
        WEB["App Web<br/>React"]
        MOVIL["App Móvil<br/>Kotlin"]
    end

    GW["API Gateway<br/>YARP + JWT + CORS<br/>10069 / 10070"]

    subgraph MS["Microservicios"]
        AUTH["ms-auth<br/>5081"]
        INFO["ms-info<br/>5080"]
        ENT["ms-entregas<br/>5082"]
        MAPA["ms-mapa<br/>propuesto"]
    end

    subgraph DB["Persistencia"]
        PGA[("PostgreSQL<br/>trackfast_auth")]
        PGI[("PostgreSQL<br/>trackfast")]
        PGE[("PostgreSQL<br/>trackfast_entregas")]
        MONGO[("MongoDB<br/>trackfast")]
    end

    EXT["OSRM / OSM<br/>propuesto"]

    WEB -->|"HTTPS/JSON"| GW
    MOVIL -->|"HTTPS/JSON"| GW
    GW -->|"HTTP/JSON"| AUTH
    GW -->|"HTTP/JSON"| INFO
    GW -->|"HTTP/JSON"| ENT
    GW -.->|"HTTP/JSON"| MAPA
    AUTH --> PGA
    INFO --> PGI
    ENT --> PGE
    ENT -->|"HTTP/JSON interno"| INFO
    MAPA -.-> MONGO
    MAPA -.->|"HTTPS/JSON"| EXT
```

---

## Persistencia aislada por microservicio

```mermaid
flowchart TD
    subgraph Auth["Dominio de autenticación"]
        AUTH["ms-auth"]
        DBA[("PostgreSQL<br/>trackfast_auth<br/>cuenta, rol, permiso, refresh_token")]
    end

    subgraph Info["Dominio de información"]
        INFO["ms-info"]
        DBI[("PostgreSQL<br/>trackfast<br/>cliente, paquete, repartidor")]
    end

    subgraph Ent["Dominio de entregas"]
        ENT["ms-entregas"]
        DBE[("PostgreSQL<br/>trackfast_entregas<br/>recorrido, entrega, estado, incidencia")]
    end

    subgraph Mapa["Dominio de mapa (propuesto)"]
        MAPA["ms-mapa"]
        DBM[("MongoDB<br/>trackfast<br/>posiciones y trazas")]
    end

    AUTH --> DBA
    INFO --> DBI
    ENT --> DBE
    ENT -.->|"referencias lógicas<br/>por HTTP"| INFO
    MAPA -.-> DBM

    Note["No hay claves foráneas entre bases.<br/>Cada servicio es dueño de su esquema."]
```
