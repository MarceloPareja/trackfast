# Inventario de solicitudes Postman

El estado de cada fila se respalda en la ejecución completa con cero fallos de scripts y assertions. Las rutas conservan variables; no se exportan JWT ni códigos reales de la ejecución.

| Carpeta | Caso | Método | Ruta | HTTP esperado | Resultado |
| --- | --- | --- | --- | --- | --- |
| 01 - Autenticación y permisos | Sin JWT - información | GET | {{baseUrl}}/api/informacion/clientes | 401 | Aprobado |
| 01 - Autenticación y permisos | JWT malformado | GET | {{baseUrl}}/api/informacion/clientes | 401 | Aprobado |
| 01 - Autenticación y permisos | Login incorrecto | POST | {{baseUrl}}/api/autenticacion/iniciar-sesion | 401 | Aprobado |
| 01 - Autenticación y permisos | Login admin | POST | {{baseUrl}}/api/autenticacion/iniciar-sesion | 200 | Aprobado |
| 01 - Autenticación y permisos | Login repartidor | POST | {{baseUrl}}/api/autenticacion/iniciar-sesion | 200 | Aprobado |
| 01 - Autenticación y permisos | Validar sesión | POST | {{baseUrl}}/api/autenticacion/validar | 200 | Aprobado |
| 01 - Autenticación y permisos | Cuentas administrador | GET | {{baseUrl}}/api/autenticacion/cuentas | 200 | Aprobado |
| 01 - Autenticación y permisos | Consultar cuenta | GET | {{baseUrl}}/api/autenticacion/cuentas/{{accountId}} | 200 | Aprobado |
| 01 - Autenticación y permisos | Cuentas ajenas al rol | GET | {{baseUrl}}/api/autenticacion/cuentas | 403 | Aprobado |
| 01 - Autenticación y permisos | Crear cliente sin rol | POST | {{baseUrl}}/api/informacion/clientes | 403 | Aprobado |
| 02 - Información y datos maestros | Crear cliente - HU1 | POST | {{baseUrl}}/api/informacion/clientes | 201 | Aprobado |
| 02 - Información y datos maestros | Cliente duplicado | POST | {{baseUrl}}/api/informacion/clientes | 409 | Aprobado |
| 02 - Información y datos maestros | Cliente inválido | POST | {{baseUrl}}/api/informacion/clientes | 400 | Aprobado |
| 02 - Información y datos maestros | Listar clientes | GET | {{baseUrl}}/api/informacion/clientes | 200 | Aprobado |
| 02 - Información y datos maestros | Consultar cliente sin revelar QR | GET | {{baseUrl}}/api/informacion/clientes/{{clientId}} | 200 | Aprobado |
| 02 - Información y datos maestros | Actualizar dirección | PATCH | {{baseUrl}}/api/informacion/clientes/{{clientId}} | 200 | Aprobado |
| 02 - Información y datos maestros | Verificar QR correcto | POST | {{baseUrl}}/api/informacion/clientes/{{clientId}}/verificar | 200 | Aprobado |
| 02 - Información y datos maestros | Verificar QR incorrecto | POST | {{baseUrl}}/api/informacion/clientes/{{clientId}}/verificar | 200 | Aprobado |
| 02 - Información y datos maestros | Crear repartidor - HU2 | POST | {{baseUrl}}/api/informacion/repartidores | 201 | Aprobado |
| 02 - Información y datos maestros | Repartidor duplicado | POST | {{baseUrl}}/api/informacion/repartidores | 409 | Aprobado |
| 02 - Información y datos maestros | Actualizar repartidor | PUT | {{baseUrl}}/api/informacion/repartidores/{{temporaryCourierId}} | 200 | Aprobado |
| 02 - Información y datos maestros | Listar repartidores | GET | {{baseUrl}}/api/informacion/repartidores | 200 | Aprobado |
| 02 - Información y datos maestros | Consultar repartidor | GET | {{baseUrl}}/api/informacion/repartidores/{{temporaryCourierId}} | 200 | Aprobado |
| 02 - Información y datos maestros | Resolver empleado de la cuenta | GET | {{baseUrl}}/api/informacion/repartidores/codigo/EMP-1001 | 200 | Aprobado |
| 02 - Información y datos maestros | Capacidad inválida | PUT | {{baseUrl}}/api/informacion/repartidores/{{temporaryCourierId}} | 400 | Aprobado |
| 02 - Información y datos maestros | Crear paquete 1 | POST | {{baseUrl}}/api/informacion/paquetes | 201 | Aprobado |
| 02 - Información y datos maestros | Crear paquete 2 | POST | {{baseUrl}}/api/informacion/paquetes | 201 | Aprobado |
| 02 - Información y datos maestros | Paquete sin destinatario | POST | {{baseUrl}}/api/informacion/paquetes | 400 | Aprobado |
| 02 - Información y datos maestros | Actualizar paquete | PUT | {{baseUrl}}/api/informacion/paquetes/{{packageId}} | 200 | Aprobado |
| 02 - Información y datos maestros | Consultar paquete | GET | {{baseUrl}}/api/informacion/paquetes/{{packageId}} | 200 | Aprobado |
| 02 - Información y datos maestros | Listar paquetes | GET | {{baseUrl}}/api/informacion/paquetes | 200 | Aprobado |
| 02 - Información y datos maestros | Límite excesivo | GET | {{baseUrl}}/api/informacion/paquetes?limite=201 | 400 | Aprobado |
| 02 - Información y datos maestros | Paquete inexistente | GET | {{baseUrl}}/api/informacion/paquetes/00000000-0000-0000-0000-000000000001 | 404 | Aprobado |
| 03 - Asignación, cola y contexto | Crear recorrido | POST | {{baseUrl}}/api/entregas/recorridos | 201 | Aprobado |
| 03 - Asignación, cola y contexto | Listar recorridos | GET | {{baseUrl}}/api/entregas/recorridos | 200 | Aprobado |
| 03 - Asignación, cola y contexto | Consultar recorrido | GET | {{baseUrl}}/api/entregas/recorridos/{{routeId}} | 200 | Aprobado |
| 03 - Asignación, cola y contexto | Asignar entrega 1 | POST | {{baseUrl}}/api/entregas | 201 | Aprobado |
| 03 - Asignación, cola y contexto | Asignar entrega 2 | POST | {{baseUrl}}/api/entregas | 201 | Aprobado |
| 03 - Asignación, cola y contexto | Paquete ya asignado - HU4 | POST | {{baseUrl}}/api/entregas | 409 | Aprobado |
| 03 - Asignación, cola y contexto | Cola antes del turno - HU9 | GET | {{baseUrl}}/api/entregas/rastreo/{{tracking}} | 200 | Aprobado |
| 03 - Asignación, cola y contexto | Seguimiento oculto antes del turno | GET | {{baseUrl}}/api/mapa/seguimiento/{{tracking}} | 404 | Aprobado |
| 03 - Asignación, cola y contexto | Listar entregas propias | GET | {{baseUrl}}/api/entregas | 200 | Aprobado |
| 03 - Asignación, cola y contexto | Consultar entrega | GET | {{baseUrl}}/api/entregas/{{deliveryId}} | 200 | Aprobado |
| 03 - Asignación, cola y contexto | Contexto agregado | GET | {{baseUrl}}/api/entregas/{{deliveryId}}/contexto | 200 | Aprobado |
| 03 - Asignación, cola y contexto | Iniciar entrega - HU5 | PATCH | {{baseUrl}}/api/entregas/{{deliveryId}}/estado | 200 | Aprobado |
| 03 - Asignación, cola y contexto | Un único destino activo | PATCH | {{baseUrl}}/api/entregas/{{deliveryId2}}/estado | 409 | Aprobado |
| 03 - Asignación, cola y contexto | No omitir QR por PATCH | PATCH | {{baseUrl}}/api/entregas/{{deliveryId}}/estado | 400 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | Publicar GPS - HU8 | POST | {{baseUrl}}/api/mapa/entregas/{{deliveryId}}/ubicaciones | 201 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | Reintento GPS idempotente | POST | {{baseUrl}}/api/mapa/entregas/{{deliveryId}}/ubicaciones | 201 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | Mismo instante con otro punto | POST | {{baseUrl}}/api/mapa/entregas/{{deliveryId}}/ubicaciones | 409 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | Segunda posición | POST | {{baseUrl}}/api/mapa/entregas/{{deliveryId}}/ubicaciones | 201 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | Coordenada inválida | POST | {{baseUrl}}/api/mapa/entregas/{{deliveryId}}/ubicaciones | 400 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | GPS reservado al repartidor | POST | {{baseUrl}}/api/mapa/entregas/{{deliveryId}}/ubicaciones | 403 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | Seguimiento público y trayectoria | GET | {{baseUrl}}/api/mapa/seguimiento/{{tracking}} | 200 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | Historial administrador | GET | {{baseUrl}}/api/mapa/entregas/{{deliveryId}}/traza | 200 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | Historial prohibido al repartidor | GET | {{baseUrl}}/api/mapa/entregas/{{deliveryId}}/traza | 403 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | Límite de historial | GET | {{baseUrl}}/api/mapa/entregas/{{deliveryId}}/traza?limite=1001 | 400 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | Incidencia - HU6 | POST | {{baseUrl}}/api/entregas/{{deliveryId}}/incidencias | 201 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | Incidencia visible sin datos privados | GET | {{baseUrl}}/api/mapa/seguimiento/{{tracking}} | 200 | Aprobado |
| 04 - Ubicación, trayectoria e incidencias | Reanudar tras retraso | PATCH | {{baseUrl}}/api/entregas/{{deliveryId}}/estado | 200 | Aprobado |
| 05 - Motor de rutas (simulación local) | OSRM modo ok | GET | {{osrmControl}}/__mode/ok | 200 | Aprobado |
| 05 - Motor de rutas (simulación local) | Calcular ruta ok | POST | {{baseUrl}}/api/mapa/rutas | 200 | Aprobado |
| 05 - Motor de rutas (simulación local) | OSRM modo no-route | GET | {{osrmControl}}/__mode/no-route | 200 | Aprobado |
| 05 - Motor de rutas (simulación local) | Calcular ruta no-route | POST | {{baseUrl}}/api/mapa/rutas | 422 | Aprobado |
| 05 - Motor de rutas (simulación local) | OSRM modo error | GET | {{osrmControl}}/__mode/error | 200 | Aprobado |
| 05 - Motor de rutas (simulación local) | Calcular ruta error | POST | {{baseUrl}}/api/mapa/rutas | 503 | Aprobado |
| 05 - Motor de rutas (simulación local) | OSRM modo malformed | GET | {{osrmControl}}/__mode/malformed | 200 | Aprobado |
| 05 - Motor de rutas (simulación local) | Calcular ruta malformed | POST | {{baseUrl}}/api/mapa/rutas | 503 | Aprobado |
| 05 - Motor de rutas (simulación local) | OSRM modo slow | GET | {{osrmControl}}/__mode/slow | 200 | Aprobado |
| 05 - Motor de rutas (simulación local) | Calcular ruta slow | POST | {{baseUrl}}/api/mapa/rutas | 503 | Aprobado |
| 05 - Motor de rutas (simulación local) | Restablecer OSRM | GET | {{osrmControl}}/__mode/ok | 200 | Aprobado |
| 05 - Motor de rutas (simulación local) | Ruta sin puntos | POST | {{baseUrl}}/api/mapa/rutas | 400 | Aprobado |
| 06 - Confirmación, cierre y estadísticas | Código de cliente incorrecto | POST | {{baseUrl}}/api/entregas/{{deliveryId}}/confirmar | 400 | Aprobado |
| 06 - Confirmación, cierre y estadísticas | Confirmar con QR del cliente - HU7 | POST | {{baseUrl}}/api/entregas/{{deliveryId}}/confirmar | 200 | Aprobado |
| 06 - Confirmación, cierre y estadísticas | Privacidad tras completar | GET | {{baseUrl}}/api/mapa/seguimiento/{{tracking}} | 404 | Aprobado |
| 06 - Confirmación, cierre y estadísticas | No publicar GPS finalizado | POST | {{baseUrl}}/api/mapa/entregas/{{deliveryId}}/ubicaciones | 409 | Aprobado |
| 06 - Confirmación, cierre y estadísticas | Estado final inmutable | PATCH | {{baseUrl}}/api/entregas/{{deliveryId}}/estado | 409 | Aprobado |
| 06 - Confirmación, cierre y estadísticas | Sin incidencias tras completar | POST | {{baseUrl}}/api/entregas/{{deliveryId}}/incidencias | 409 | Aprobado |
| 06 - Confirmación, cierre y estadísticas | Informe - HU3 HU10 | GET | {{baseUrl}}/api/entregas/informe | 200 | Aprobado |
| 06 - Confirmación, cierre y estadísticas | Informe exige supervisor | GET | {{baseUrl}}/api/entregas/informe | 403 | Aprobado |
| 06 - Confirmación, cierre y estadísticas | Cancelar segunda entrega | PATCH | {{baseUrl}}/api/entregas/{{deliveryId2}}/estado | 200 | Aprobado |
| 06 - Confirmación, cierre y estadísticas | No borrar historial de recorrido | DELETE | {{baseUrl}}/api/entregas/recorridos/{{routeId}} | 409 | Aprobado |
| 07 - Renovación y limpieza de datos propios | Rotar refresh | POST | {{baseUrl}}/api/autenticacion/renovar | 200 | Aprobado |
| 07 - Renovación y limpieza de datos propios | Rechazar refresh consumido | POST | {{baseUrl}}/api/autenticacion/renovar | 401 | Aprobado |
| 07 - Renovación y limpieza de datos propios | Cerrar sesión | POST | {{baseUrl}}/api/autenticacion/cerrar-sesion | 204 | Aprobado |
| 07 - Renovación y limpieza de datos propios | Rechazar refresh revocado | POST | {{baseUrl}}/api/autenticacion/renovar | 401 | Aprobado |
| 07 - Renovación y limpieza de datos propios | Borrar repartidor temporal | DELETE | {{baseUrl}}/api/informacion/repartidores/{{temporaryCourierId}} | 204 | Aprobado |
| 07 - Renovación y limpieza de datos propios | Crear recorrido vacío | POST | {{baseUrl}}/api/entregas/recorridos | 201 | Aprobado |
| 07 - Renovación y limpieza de datos propios | Borrar recorrido vacío | DELETE | {{baseUrl}}/api/entregas/recorridos/{{emptyRouteId}} | 204 | Aprobado |
| 07 - Renovación y limpieza de datos propios | Crear cliente temporal para borrado | POST | {{baseUrl}}/api/informacion/clientes | 201 | Aprobado |
| 07 - Renovación y limpieza de datos propios | Crear paquete temporal para borrado | POST | {{baseUrl}}/api/informacion/paquetes | 201 | Aprobado |
| 07 - Renovación y limpieza de datos propios | No borrar cliente con paquete relacionado | DELETE | {{baseUrl}}/api/informacion/clientes/{{cleanupClientId}} | 409 | Aprobado |
| 07 - Renovación y limpieza de datos propios | Borrar paquete temporal | DELETE | {{baseUrl}}/api/informacion/paquetes/{{cleanupPackageId}} | 204 | Aprobado |
| 07 - Renovación y limpieza de datos propios | Borrar cliente temporal | DELETE | {{baseUrl}}/api/informacion/clientes/{{cleanupClientId}} | 204 | Aprobado |
| 07 - Renovación y limpieza de datos propios | Cliente borrado no existe | GET | {{baseUrl}}/api/informacion/clientes/{{cleanupClientId}} | 404 | Aprobado |

