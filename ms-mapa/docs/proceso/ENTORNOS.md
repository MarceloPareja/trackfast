# Entornos de ms-mapa

| Entorno | Uso y diferencias |
| --- | --- |
| Development | SDK .NET 10, Mongo local, ms-entregas local y OSRM configurado. Swagger habilitado. |
| Testing | Contenedores PostgreSQL y Mongo efímeros, datos sintéticos y OSRM simulado. Sin datos reales ni claves compartidas de producción. |
| Staging | Misma configuración de seguridad y topología que producción; BD independiente y pruebas con el OSRM real seleccionado. |
| Production | Secretos y URI Mongo con TLS según proveedor; Swagger deshabilitado. Despliegue pendiente de decidir. |

Mantener iguales issuer, audience y clave JWT entre gateway y servicios. Las
variables y comandos locales están en el [README](../../README.md). Todas las
horas se intercambian en UTC. La posición tiene una ventana pública de dos minutos
y solo es visible durante la entrega activa; cambiar estas reglas afecta privacidad.
