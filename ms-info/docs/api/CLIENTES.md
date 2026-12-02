# API de clientes

El módulo implementa el servicio y controlador de Cliente del [issue 41](https://github.com/MarceloPareja/trackfast/issues/41), conforme a la [hoja de decisiones](../../../docs/proceso/DECISIONES.md). La ruta base es `/api/informacion/clientes`.

## Operaciones

| Método | Ruta relativa | Resultado esperado |
| --- | --- | --- |
| GET | `/` | `200`: lista de clientes, vacía si no existen registros. |
| GET | `/{id}` | `200`: cliente por UUID o por cédula; `404` si no existe. En esta consulta `id` puede ser cualquiera de ambos identificadores. |
| POST | `/` | `201`: cliente creado y encabezado `Location` para consultarlo por UUID. |
| PATCH | `/{id}` | `200`: cliente actualizado parcialmente; requiere un UUID. |
| DELETE | `/{id}` | `204`: cliente eliminado; requiere un UUID. |
| POST | `/{id}/verificar` | `200`: `{ "id": "...", "valido": true }` o `false` según el código; requiere un UUID. |

La búsqueda por UUID y por cédula comparte una sola operación GET en OpenAPI, evitando dos rutas ambiguas que únicamente difieran en el nombre del parámetro. Las entradas inválidas reciben `400`; los clientes inexistentes, `404`; y los conflictos de unicidad o integridad, `409`. Los errores esperados del módulo tienen formato `application/problem+json` e incluyen el campo `codigo`: `solicitud.invalida`, `cliente.no_encontrado`, `cliente.cedula_duplicada`, `cliente.celular_duplicado` o `cliente.codigo_duplicado`.

## Entrada y salida

Ejemplo ficticio de creación:

```json
{
  "cedula": "0923456784",
  "nombres": "Valentina",
  "apellidos": "Mora Cedeño",
  "correo": "valentina.mora@example.com",
  "celular": "0991234567",
  "direccion": "Dirección de prueba en Guayaquil",
  "dirLatitud": -2.1456,
  "dirLongitud": -79.8923
}
```

La respuesta de creación agrega `id` y `codVerificacion`. El servicio genera el UUID y un código aleatorio alfanumérico de 12 caracteres. El código solo se devuelve al crear el cliente: no aparece en las consultas ni en la respuesta de actualización.

PATCH acepta al menos un campo entre `nombres`, `apellidos`, `correo`, `celular`, `direccion`, `dirLatitud` y `dirLongitud`. Los campos omitidos se conservan; los textos vacíos se rechazan y las coordenadas se actualizan juntas. La cédula y el código permanecen inmutables en esta operación. Para verificar un código se envía `{ "codigo": "CODIGO12CHAR" }`, usando los 12 caracteres recibidos al crear el cliente.

## Responsabilidades de las capas

- Los modelos contienen únicamente propiedades y atributos de validación y mapeo.
- `ClienteService` valida los datos, impide repetir cédula y celular, genera el UUID y el código, comprueba la unicidad del código y aplica las actualizaciones. Los celulares internacionales `+5939XXXXXXXX` se normalizan a `09XXXXXXXX`; ambos formatos se consideran el mismo número al buscar duplicados.
- `ClienteRepository` ejecuta consultas y confirma escrituras con `SaveChangesAsync`; los índices únicos de PostgreSQL protegen los datos frente a solicitudes concurrentes. Cada operación de escritura usa una sola confirmación de EF Core.
- `ClientesController` valida la entrada HTTP, invoca el servicio y construye las respuestas. Un filtro global traduce las excepciones controladas de Trackfast a `ProblemDetails` con el estado, el título y el código de negocio correspondientes. Los errores de modelo de `[ApiController]` también devuelven `codigo = solicitud.invalida`.
- El perfil `Testing` carga automáticamente los datos de `seed_postgres.sql` cuando `SeedTestingData=true`; las pruebas de integración lo desactivan y controlan su propio esquema.

Se reutiliza la validación geográfica existente del módulo: comprueba el rango definido en `UbicacionEcuadorAttribute`. No realiza una comprobación contra el polígono exacto del país. El módulo no asigna paquetes ni registra entregas.

## Comprobación

Desde `ms-info`, con Docker en funcionamiento:

```powershell
dotnet build Trackfast.Info.sln --no-restore
dotnet test Trackfast.Info.sln --no-build
```

`ClienteApiTests` levanta un PostgreSQL `16-alpine` aislado mediante Testcontainers, prepara el esquema y ejecuta peticiones a la API mediante el servidor de pruebas de ASP.NET Core. Comprueba el CRUD, búsquedas, `Location`, validaciones, unicidad, concurrencia, códigos de verificación y ausencia del código en las consultas. También comprueba directamente que el servicio aplique sus reglas sin depender del controlador. Los datos de estas pruebas no se insertan en las bases de desarrollo.
