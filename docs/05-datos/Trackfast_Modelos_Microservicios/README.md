# Modelos de datos de los microservicios

Modelos entidad-relación de los microservicios construidos para Trackfast,
elaborados en formato **PowerDesigner 16.x**. Cada servicio tiene un modelo
conceptual (`.cdm`) y su modelo lógico (`.ldm`), listos para abrir, revisar o
generar el script físico desde PowerDesigner.

| Archivo | Servicio | Nivel |
| --- | --- | --- |
| `ER_MS_Auth_Conceptual.cdm` | `ms-auth` | Conceptual |
| `ER_MS_Auth_Logico.ldm` | `ms-auth` | Lógico |
| `ER_MS_Entregas_Conceptual.cdm` | `ms-entregas` | Conceptual |
| `ER_MS_Entregas_Logico.ldm` | `ms-entregas` | Lógico |

El **API Gateway** no tiene modelo de datos propio: es un componente sin
persistencia que valida JWT y enruta peticiones. Su configuración vive en
`appsettings*.json`, no en una base de datos.

## Cómo abrir los modelos

1. Abrir PowerDesigner 16.x.
2. `File > Open Model` y elegir el archivo `.cdm` o `.ldm`.
3. Para generar el script físico: `Database > Generate Database` sobre el `.ldm`.
4. Los modelos se pueden arrastrar a un proyecto (`File > New > Project`) para
   agruparlos, pero no es obligatorio.

Los identificadores de repartidor, cliente y paquete en `ms-entregas` son
**referencias lógicas** a `ms-info`; no se declaran claves foráneas entre bases
porque cada microservicio es dueño de su esquema.

## ms-auth

### Diagrama conceptual

```mermaid
erDiagram
    ROL ||--|{ CUENTA : autoriza
    ROL ||--o{ ROL_PERMISO : agrupa
    PERMISO ||--o{ ROL_PERMISO : agrupa
    CUENTA ||--o{ REFRESH_TOKEN : renueva

    CUENTA {
      uuid id_cuenta PK
      uuid id_rol FK
      string usuario
      string hash_clave
      string correo
      boolean activa
      string codigo_empleado_ref
      timestamp ultimo_inicio_sesion
      timestamp creada
    }
    ROL {
      uuid id_rol PK
      string nombre
      string descripcion
    }
    PERMISO {
      uuid id_permiso PK
      string codigo
      string descripcion
    }
    ROL_PERMISO {
      uuid id_rol PK
      uuid id_permiso PK
    }
    REFRESH_TOKEN {
      uuid id_token PK
      uuid id_cuenta FK
      string hash_token
      timestamp creado
      timestamp expira
      timestamp revocado
    }
```

### Tablas

| Tabla | Columnas principales | Reglas |
| --- | --- | --- |
| `cuenta` | `id_cuenta`, `id_rol`, `usuario`, `hash_clave`, `correo`, `activa`, `codigo_empleado_ref`, `ultimo_inicio_sesion`, `creada` | `usuario` y `correo` únicos; `id_rol` obligatorio; `hash_clave` PBKDF2 |
| `rol` | `id_rol`, `nombre`, `descripcion` | `nombre` único (`Administrador`, `Repartidor`) |
| `permiso` | `id_permiso`, `codigo`, `descripcion` | `codigo` único |
| `rol_permiso` | `id_rol`, `id_permiso` | Clave compuesta; borrado en cascada |
| `refresh_token` | `id_token`, `id_cuenta`, `hash_token`, `creado`, `expira`, `revocado` | `hash_token` único; solo se guarda el hash SHA-256 |

### Decisiones de diseño

- La cuenta no duplica cédula, nombres ni ubicación del repartidor: esos datos
  pertenecen a `ms-info` y se referencian con `codigo_empleado_ref`.
- El refresh token es opaco y se persiste hasheado; el valor original solo lo
  recibe el cliente.
- El rol determina los permisos efectivos que viajan como claims `permiso`.

## ms-entregas

### Diagrama conceptual

```mermaid
erDiagram
    RECORRIDO ||--o{ ENTREGA : agrupa
    ENTREGA ||--o{ ESTADO_ENTREGA : tiene_varios
    ENTREGA ||--o{ INCIDENCIA : puede_reportar
    ENTREGA ||--o{ ESTADO_PAQUETE : genera

    RECORRIDO {
      uuid id_recorrido PK
      uuid id_repartidor_ref
      date fecha
      text observaciones
      timestamp creado
    }
    ENTREGA {
      uuid id_entrega PK
      uuid id_recorrido FK
      uuid id_paquete_ref
      uuid id_cliente_ref
      string estado
      timestamp asignada
      timestamp inicio
      timestamp fin
      string codigo_confirmacion
    }
    ESTADO_ENTREGA {
      uuid id_estado_entrega PK
      uuid id_entrega FK
      string estado_anterior
      string estado_nuevo
      timestamp ocurrido
    }
    INCIDENCIA {
      uuid id_incidencia PK
      uuid id_entrega FK
      string tipo
      text observaciones
      timestamp reportada
    }
    ESTADO_PAQUETE {
      uuid id_estado_paquete PK
      uuid id_paquete_ref
      uuid id_entrega_ref
      string estado_anterior
      string estado_nuevo
      timestamp ocurrido
    }
```

### Tablas

| Tabla | Columnas principales | Reglas |
| --- | --- | --- |
| `recorrido` | `id_recorrido`, `id_repartidor_ref`, `fecha`, `observaciones`, `creado` | Índice por `id_repartidor_ref` y `fecha` |
| `entrega` | `id_entrega`, `id_recorrido`, `id_paquete_ref`, `id_cliente_ref`, `estado`, `asignada`, `inicio`, `fin`, `codigo_confirmacion` | `codigo_confirmacion` único; FK a `recorrido` |
| `estado_entrega` | `id_estado_entrega`, `id_entrega`, `estado_anterior`, `estado_nuevo`, `ocurrido` | Historial de transiciones |
| `incidencia` | `id_incidencia`, `id_entrega`, `tipo`, `observaciones`, `reportada` | Solo sobre entregas no finalizadas |
| `estado_paquete` | `id_estado_paquete`, `id_paquete_ref`, `id_entrega_ref`, `estado_anterior`, `estado_nuevo`, `ocurrido` | Historial operativo del paquete |

### Estados

Entrega: `Asignada`, `En progreso`, `Retrasada`, `Cancelada`, `Completada`.
Paquete: `Pendiente`, `En distribución`, `Entregado`, `Almacenado`.

Las transiciones válidas de la entrega se implementan en
`EstadoEntregaValidator` y se reflejan en `estado_entrega`; el mapeo al estado
del paquete se guarda en `estado_paquete`.

### Decisiones de diseño

- `entrega` no almacena los datos del cliente ni del paquete: solo sus
  identificadores lógicos. La vista combinada se obtiene por HTTP desde
  `ms-info` (`GET /api/entregas/{id}/contexto`).
- `recorrido` agrupa las entregas diarias de un repartidor, tal como exige la
  entidad derivada del modelado general.
- `codigo_confirmacion` se genera al crear la entrega y es único; se usa para
  validar la confirmación del cliente.

## Correspondencia con el código

| Modelo | DbContext | Configuraciones |
| --- | --- | --- |
| `ms-auth` | `TrackfastAuthDbContext` | `Data/Configurations/*` |
| `ms-entregas` | `TrackfastEntregasDbContext` | `Data/Configurations/*` |

Los scripts de referencia de cada servicio están en
`ms-auth/docs/datos_prueba/seed_postgres.sql` y
`ms-entregas/docs/datos_prueba/seed_postgres.sql`.

## Documentación relacionada

- [Modelado general](../../03-modelado/Modelo_Datos.md)
- [Modelos previos de referencia](../Trackfast_Modelos_Datos/)
- [README de ms-auth](../../../ms-auth/README.md)
- [README de ms-entregas](../../../ms-entregas/README.md)
