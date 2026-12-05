# API de Entregas - Contrato

Base local: `http://localhost:5082` (directo) o `http://localhost:10069` (a través
del gateway). Todas las peticiones requieren `Authorization: Bearer <JWT>` y usan
JSON. Los errores son `application/problem+json` con un campo `codigo`.

## Recorridos

### Crear recorrido

`POST /api/entregas/recorridos`

```json
{
  "idRepartidorRef": "11111111-1111-1111-1111-111111111111",
  "fecha": "2026-12-04",
  "observaciones": "Ruta norte."
}
```

Respuesta `201 Created` con `Location: /api/entregas/recorridos/{id}`:

```json
{
  "id": "44444444-4444-4444-4444-444444444444",
  "idRepartidorRef": "11111111-1111-1111-1111-111111111111",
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
  "idPaqueteRef": "33333333-3333-3333-3333-333333333333",
  "idClienteRef": "22222222-2222-2222-2222-222222222222"
}
```

Respuesta `201 Created`:

```json
{
  "id": "55555555-5555-5555-5555-555555555555",
  "idRecorrido": "44444444-4444-4444-4444-444444444444",
  "idPaqueteRef": "33333333-3333-3333-3333-333333333333",
  "idClienteRef": "22222222-2222-2222-2222-222222222222",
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
    "id": "22222222-2222-2222-2222-222222222222",
    "nombres": "Ana",
    "apellidos": "Pérez",
    "cedula": "1712345678",
    "celular": "0991234567"
  },
  "paquete": {
    "id": "33333333-3333-3333-3333-333333333333",
    "descripcion": "Caja frágil",
    "codGuia": "TF-2026-0001",
    "estado": "En distribución"
  },
  "repartidor": {
    "id": "11111111-1111-1111-1111-111111111111",
    "codigoEmpleado": "EMP-001",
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

Estados válidos: `Asignada`, `En progreso`, `Retrasada`, `Cancelada`,
`Completada`. La comparación ignora mayúsculas y espacios. Una transición no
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
