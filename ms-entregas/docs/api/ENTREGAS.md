# API de Entregas - Contrato

Base local: `http://localhost:5082` (directo) o `http://localhost:10069` (a través
del gateway). Salvo el rastreo público, las peticiones requieren `Authorization: Bearer <JWT>` y usan
JSON. Los errores son `application/problem+json` con un campo `codigo`.

## Recorridos

### Crear recorrido

`POST /api/entregas/recorridos`

```json
{
  "idRepartidorRef": "20000000-0000-4000-8000-000000000001",
  "fecha": "2026-12-04",
  "observaciones": "Ruta norte."
}
```

Respuesta `201 Created` con `Location: /api/entregas/recorridos/{id}`:

```json
{
  "id": "44444444-4444-4444-4444-444444444444",
  "idRepartidorRef": "20000000-0000-4000-8000-000000000001",
  "fecha": "2026-12-04",
  "observaciones": "Ruta norte.",
  "totalEntregas": 0,
  "creado": "2026-12-04T13:00:00Z"
}
```

### Listar recorridos

`GET /api/entregas/recorridos?idRepartidor={guid}&fecha=2026-12-04`

Ambos filtros son opcionales. Devuelve un arreglo de recorridos ordenados por
fecha descendente.

### Consultar y eliminar

- `GET /api/entregas/recorridos/{id}` → `200` o `404 recorrido.no_encontrado`.
- `DELETE /api/entregas/recorridos/{id}` → `204` o `404`.

## Entregas

### Crear entrega

`POST /api/entregas`

```json
{
  "idRecorrido": "44444444-4444-4444-4444-444444444444",
  "idPaqueteRef": "40000000-0000-4000-8000-000000000001",
  "idClienteRef": "30000000-0000-4000-8000-000000000001"
}
```

Respuesta `201 Created`:

```json
{
  "id": "55555555-5555-5555-5555-555555555555",
  "idRecorrido": "44444444-4444-4444-4444-444444444444",
  "idPaqueteRef": "40000000-0000-4000-8000-000000000001",
  "idClienteRef": "30000000-0000-4000-8000-000000000001",
  "estado": "Asignada",
  "asignada": "2026-12-04T13:05:00Z",
  "inicio": null,
  "fin": null,
  "codigoConfirmacion": "AB12CD34EF56"
}
```

### Contexto de la entrega

`GET /api/entregas/{id}/contexto` combina la entrega con los datos maestros que
pertenecen a `ms-info`. Es el ejemplo principal de la comunicación HTTP entre
microservicios.

```json
{
  "entrega": {
    "id": "55555555-5555-5555-5555-555555555555",
    "estado": "En progreso",
    "codigoConfirmacion": "AB12CD34EF56"
  },
  "cliente": {
    "id": "30000000-0000-4000-8000-000000000001",
    "nombres": "Ana",
    "apellidos": "Pérez",
    "cedula": "1712345678",
    "celular": "0991234567"
  },
  "paquete": {
    "id": "40000000-0000-4000-8000-000000000001",
    "descripcion": "Caja frágil",
    "codGuia": "TF-2026-0001",
    "estado": "En distribución"
  },
  "repartidor": {
    "id": "20000000-0000-4000-8000-000000000001",
    "codigoEmpleado": "EMP-1001",
    "nombres": "Luis",
    "apellidos": "Gómez",
    "disponible": true
  }
}
```

Si `ms-info` no responde: `503` con `codigo = servicio.info_no_disponible`.

### Cambiar estado

`PATCH /api/entregas/{id}/estado`

```json
{
  "estado": "En progreso",
  "observaciones": "Inicio del recorrido."
}
```

Estados de dominio: `Asignada`, `En progreso`, `Retrasada`, `Cancelada`,
`Completada`. El PATCH no permite `Completada`: use `/confirmar` con el QR del cliente. La comparación ignora mayúsculas y espacios. Una transición no
permitida responde `409 entrega.estado_invalido`.

### Reportar incidencia

`POST /api/entregas/{id}/incidencias`

```json
{
  "tipo": "Congestión vehicular",
  "observaciones": "Avenida principal bloqueada."
}
```

Respuesta `201 Created`. Si la entrega está `En progreso`, pasa a `Retrasada`.

### Confirmar entrega

`POST /api/entregas/{id}/confirmar`

```json
{
  "codigo": "AB12CD34EF56"
}
```

El código debe ser el QR/código del **cliente asignado**, generado al crearlo en ms-info. El campo heredado `codigoConfirmacion` de la entrega no se usa para confirmar y no debe compartirse.

Solo se permite en `En progreso` o `Retrasada`. Un código incorrecto responde
`400 entrega.codigo_invalido`; una entrega ya finalizada responde `409`.

## Resumen de códigos

| Estado | `codigo` |
| --- | --- |
| 400 | `solicitud.invalida` |
| 400 | `entrega.codigo_invalido` |
| 404 | `recorrido.no_encontrado` |
| 404 | `entrega.no_encontrada` |
| 409 | `entrega.estado_invalido` |
| 409 | `regla.negocio` |
| 503 | `servicio.info_no_disponible` |


## Asignaciones, permisos y nuevas consultas

- La creación exige Administrador/Supervisor y referencias existentes en ms-info.
- El cliente se obtiene del paquete; no puede sustituirse en la asignación.
- Repartidor no disponible, capacidad agotada o paquete ya activo: `409`.
- Las asignaciones concurrentes usan un bloqueo transaccional por repartidor y
  un índice único parcial por paquete. Las actualizaciones tienen control de
  concurrencia con xmin; un estado obsoleto produce `409`.
- Repartidor: solo puede consultar y operar sus propias entregas. Acceso ajeno: `403`.
- `GET /api/entregas?repartidor={id}&estado=Asignada&pagina=1&limite=50`: lista;
  máximo 200 por página. El repartidor queda filtrado por su identidad JWT.
- `GET /api/entregas/informe?repartidor={id}`: totales, entregadas, pendientes,
  retrasadas y con incidencias; Administrador/Supervisor.
- `GET /api/entregas/rastreo/{codigoRastreo}`: público; código aleatorio de 64
  caracteres hexadecimales generado al asignar. Entrega metadatos de turno e
  incidencias sin dirección, teléfono, observaciones privadas ni QR. No entrega GPS.
- `GET /api/mapa/seguimiento/{codigoRastreo}`: GPS público solo en el turno activo,
  gestionado por ms-mapa. Se oculta al completar/cancelar.
- Borrar un recorrido con entregas produce `409`, para preservar auditoría.

La colección completa y sus casos negativos están en
[PRUEBAS_SERVICIOS.md](../../../docs/proceso/PRUEBAS_SERVICIOS.md).
