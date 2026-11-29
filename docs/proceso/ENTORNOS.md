# Entornos de Trackfast
En este documento se definen los entornos con los que se trabajará en el proyecto.

## Resumen
| **Entorno** | **Perfil** | **Base de datos** | **Cómo se ejecuta** | **Responsable** |
|---------|--------|---------------|-----------------|-------------|
| Local o Desarrollo | Development | PostgreSQL o MongoDB en contenedor Docker local | `dotnet run` | Cada integrante |
| Pruebas | Testing | PostgreSQL o MongoDB en testcontainers | `dotnet build && dotnet test --no-build && dotnet pack` | Marcelo Pareja (Testing y QA) |
| Preproducción | Staging | PostgreSQL y MongoDB (Docker Compose) | `docker compose up` | Gabriel López (DevOps y Analista) |
| Producción | Production | PostgreSQL y MongoDB en pods de Kubernetes (Minikube) | `minikube-start` | Mateo Medranda (Líder del proyecto) y Gabriel López (DevOps y Analista)  |

>[!Important]
>Como la arquitectura de microservicios implica que cada servicio se desarrolla por separado, cada servicio debe contar su propio entorno de desarollo y pruebas. Los entornos de preproducción y producción se manejan con todos los componentes.


>[!Tip]
>Dentro de .NET los perfiles se manejan desde los archivos `appsettings.json`, donde cada archivo representa un perfil diferente. Al crear el proyecto, por defecto suelen crearse el `appsettings.json` principal y el `appsettings.Development.json`, por lo que crear nuevos perfiles es cuestión de más de estos archivos con sus respectivas configuraciones.
 
## Requisitos de la máquina local
<!--Pendiente de definir-->
 
## Variables de entorno (solo nombres, nunca valores)
<!--Pendiente de definir-->
<!-- | Variable | Entornos | Para qué |
|----------|----------|----------|
| DB_URL | preprod, prod | URL de la base de datos |
| DB_USER / DB_PASSWORD | preprod, prod | Credenciales | -->
 
## Diferencias conocidas entre entornos

### Entornos de despliegue
* En los entornos de **desarrollo** y **pruebas** se puede trabajar con contenedores aislados que pueden ser configurados y monitoreados individualmente.

* En los entornos de **preproducción** y **producción** se maneja un despliegue en conjunto, lo que implica que módulos que fallen pueden afectar a otros. Por ello se debe implementar monitoreo constante, usando herramientas como health-checks para verificar el estado de cada elemento.

### Bases de datos
* En entorno **local** es mucho más fácil desplegar, modificar, y reiniciar una base de datos al trabajar con un contenedor Docker. Se puede probar y observar por separado del servicio a probar.

* En **pruebas** los testcontainers tardan más en activarse y solo viven mientras se realizan las pruebas por lo que es difícil identificar fallas propias de la BDD.

* En desarrollo y producción, se deben establecer redes de comunicación entre servicios y sus respectivas BDD, incluyendo configuraciones adicionales en el caso de **producción** que emplea kubernetes y requiere declarar conexiones entre módulos de manera más explícita.