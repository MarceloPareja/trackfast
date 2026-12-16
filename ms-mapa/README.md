# Trackfast — Microservicio de ubicación (ms-mapa)

Persiste posiciones GPS y trazas en MongoDB y entrega seguimiento público solo
cuando el repartidor se dirige a ese destinatario. Usa el namespace base
`ec.edu.espe.trackfast`, ASP.NET Core .NET 10, MongoDB Driver, JWT y Swagger.
Los modelos contienen propiedades; las reglas están en servicios y la
persistencia en repositorios.

## Ejecutar y probar

La forma reproducible de levantar todos los servicios es:

```powershell
python scripts/test-stack.py --serve
```

Desde la raíz, para probar únicamente este servicio (Docker activo):

```powershell
dotnet test ms-mapa/Trackfast.Mapa.sln --collect:"XPlat Code Coverage"
```

Para ejecutarlo individualmente, configure MongoDB, ms-entregas y una clave JWT
compartida de al menos 32 caracteres:

```powershell
$env:Jwt__Key = "clave-exclusiva-de-desarrollo-de-al-menos-32-caracteres"
$env:Mongo__ConnectionString = "mongodb://localhost:27017"
$env:Services__Entregas__BaseUrl = "http://localhost:5082/"
$env:Services__Osrm__BaseUrl = "http://localhost:5000/"
dotnet run --project ms-mapa/src/Trackfast.Mapa.Api --no-launch-profile -- --environment Development --urls http://localhost:5083
```

Swagger UI: [http://localhost:5083/swagger](http://localhost:5083/swagger), solo en
Development. La clave del ejemplo es sintética; producción requiere un secreto
administrado por su plataforma.

## Contrato

| Método y ruta bajo `/api/mapa` | Acceso | Resultado |
| --- | --- | --- |
| `POST /entregas/{id}/ubicaciones` | Repartidor asignado | `201`, posición persistida |
| `GET /entregas/{id}/traza?desde=...&limite=500` | Administrador/Supervisor | Historial y LineString; máximo 1000 puntos |
| `GET /seguimiento/{codigo}` | Portador del enlace de rastreo | Punto, trayectoria, incidencias públicas y próxima consulta a 120 s |
| `POST /rutas` | Administrador/Supervisor/Repartidor | Distancia, duración y GeoJSON de OSRM |
| `GET /health` | Público | Proceso activo |
| `GET /health/ready` | Público | Ping de MongoDB; `503` si falla |

Ejemplo de posición:

```json
{"latitud":-0.1807,"longitud":-78.4678,"precisionMetros":5,"capturada":"2026-12-15T18:00:00Z"}
```

Use la hora UTC actual al probar. Se admiten capturas de las últimas 24 horas,
hasta 30 segundos de tolerancia futura, posteriores al inicio de la entrega.
Latitud y longitud deben ser finitas y estar en rango. La representación GeoJSON
almacena **longitud antes de latitud**.

Repetir una captura idéntica conserva su ID. Otro punto para el mismo instante y
entrega produce `409`. El índice compuesto único y el índice `2dsphere` se crean
al usar el repositorio. La colección `ubicaciones` conserva los puntos; `trazas`
es una proyección reconstruible con el último punto y hasta 1000 puntos recientes.
Su estado almacenado describe la captura; la autorización y el estado de la
entrega siempre se consultan en ms-entregas.

El seguimiento público devuelve `404` si la entrega no está En progreso o
Retrasada, o si el último punto tiene más de dos minutos. Nunca devuelve cédula,
teléfono, dirección, ID de cliente, código QR ni observaciones privadas de
incidencias. Se responde `Cache-Control: no-store`. El enlace contiene un código
aleatorio de 256 bits; debe tratarse como acceso confidencial.

`POST /rutas` recibe de 2 a 100 puntos `[longitud,latitud]`. Un resultado sin
conexión vial da `422`; indisponibilidad, timeout o respuesta inválida dan `503`.
No se sustituye una ruta fallida por una línea recta. La geometría histórica del
GPS une observaciones y es diferente de una ruta vial calculada.

## Configuración

| Variable | Uso |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | Development, Testing, Staging o Production |
| `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience` | Validación compartida con ms-auth |
| `Mongo__ConnectionString` | URI completa; permite TLS, réplica y opciones del proveedor |
| `Mongo__Database` | Base del entorno |
| `Mongo__Server`, `Mongo__Username`, `Mongo__Password` | Alternativa local a la URI; autenticación contra admin |
| `Services__Entregas__BaseUrl` | API propietaria de asignaciones y estados |
| `Services__Osrm__BaseUrl` | Motor OSRM administrado por el proyecto |

No hay un motor vial desplegado por este PR. Las pruebas simulan únicamente
OSRM, con procedencia y límites en
[osrm.context.yaml](../postman/simulations/osrm.context.yaml).

## Pruebas y fuentes

Se cubren validación, caducidad, privacidad, autorización, idempotencia, MongoDB
real y errores HTTP. Instrucciones completas:
[PRUEBAS_SERVICIOS.md](../docs/proceso/PRUEBAS_SERVICIOS.md).
Requisitos: [historias de usuario](../docs/02-requisitos/Historias_De_Usuario_Y_Requisitos.pdf),
[modelo de ubicación](../docs/05-datos/Modelo_Datos_NOSQL/Datos_ubicacion.md) y
[flujos](../docs/03-modelado/comunicacion-modulos/FLUJOS_INTERACCION.md).
