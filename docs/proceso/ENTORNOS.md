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

**Responsable: Mateo Medranda.** El entorno local debe permitir desarrollar, depurar y ejecutar un microservicio de Trackfast con sus dependencias. Los requisitos se basan en la [arquitectura del proyecto](../../README.md#descripción-de-la-arquitectura) y en los [requisitos funcionales y no funcionales](../02-requisitos/Historias_De_Usuario_Y_Requisitos.pdf).

Actualmente el repositorio contiene documentación; todavía no incluye proyectos `.csproj`, `global.json`, `package.json`, proyectos Android ni archivos de contenedores. Esta sección define la preparación requerida. Las versiones concretas de SDK, dependencias e imágenes se fijarán al crear el esqueleto de cada componente y deberán ser las mismas para los tres integrantes.

### Equipo y sistema operativo

| Recurso | Requisito para desarrollo local |
| --- | --- |
| Sistema operativo | Windows, Linux o macOS en una versión compatible con el SDK de .NET y el motor de contenedores elegidos. Visual Studio se contempla en Windows; VS Code permite trabajar en las tres plataformas. |
| Procesador | Compatible con las herramientas elegidas y con virtualización habilitada cuando se utilice Docker Desktop o un emulador Android. |
| Memoria y almacenamiento | Como referencia inicial, se recomiendan 16 GB de RAM y 30 GB libres en SSD para IDE, SDK, imágenes y datos locales. Para ejecutar además un emulador Android se recomiendan 32 GB de RAM y espacio adicional para el SDK y las imágenes del emulador. Son estimaciones de trabajo, pendientes de validar con el sistema implementado. |
| Conectividad | Acceso a GitHub, NuGet y al registro de imágenes de contenedores. Al trabajar en web o móvil, también a los repositorios de sus dependencias y a los servicios de mapas utilizados. |

En Windows, Docker Desktop con contenedores Linux requiere configurar su backend, por ejemplo WSL 2, y cumplir los [requisitos oficiales de instalación](https://docs.docker.com/desktop/setup/install/windows-install/).

### Herramientas para los microservicios

| Herramienta | Requisito y finalidad |
| --- | --- |
| Git | Instalado y accesible desde el IDE y la terminal, con nombre y correo de cada integrante configurados para identificar sus commits. |
| IDE | VS Code con soporte para C# y depuración, o Visual Studio con la carga de trabajo de ASP.NET y desarrollo web. Configurar los archivos de texto en UTF-8. |
| SDK de .NET | Instalar el SDK de una versión LTS compatible con el proyecto; el runtime por sí solo no permite compilar. Al crear el esqueleto se fijará el SDK común mediante [`global.json`](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json) y el framework de destino en cada `.csproj`. |
| Docker | Motor de contenedores Linux en ejecución, mediante Docker Desktop o Docker Engine según el sistema operativo. Docker Compose se utilizará cuando exista la configuración local para levantar varias dependencias juntas. |
| PostgreSQL | Contenedor local para los datos transaccionales, como clientes, repartidores, paquetes y envíos, según el servicio desarrollado. |
| MongoDB | Contenedor local para los datos de ubicación y recorridos cuando se desarrolle o integre el microservicio de mapa. |
| Cliente HTTP | Navegador para Swagger UI cuando esté implementado, o un cliente HTTP para comprobar peticiones y respuestas de la API. |

Cada integrante debe levantar únicamente el microservicio en el que trabaja y las bases de datos y servicios de los que depende. PostgreSQL y MongoDB se necesitan juntos cuando el flujo probado utiliza ambos tipos de persistencia. Las imágenes deberán usar etiquetas de versión explícitas y acordadas por el equipo; los volúmenes de datos serán exclusivos del desarrollo local. Kubernetes y Minikube no son requisitos para este flujo local.

### Herramientas adicionales según el componente

| Componente | Requisitos adicionales y relación con el sistema |
| --- | --- |
| Interfaz web en React | Node.js en una versión LTS compatible con el proyecto y el gestor de paquetes definido en su archivo de bloqueo. Google Chrome para verificar las interfaces de supervisión y seguimiento, conforme a RNF1. |
| Aplicación Android en Kotlin | Android Studio, Android SDK y el JDK compatible con la versión de Gradle del proyecto. Usar el Gradle Wrapper del proyecto cuando esté disponible. Se requiere un teléfono Android con GPS y cámara, o un emulador que permita simular ubicación y entrada de cámara, para comprobar seguimiento y lectura de QR (RF6, RF7 y RNF1). |
| Mapas y rutas | Acceso al servicio de mapas y rutas que se adopte. La [propuesta de OSRM y OpenStreetMap](../04-propuestas/Propuesta_Data_Collection.md) requiere validar recursos adicionales si se alojan y procesan datos geográficos en la máquina local. |

### Configuración local y datos

- Ejecutar el microservicio con el entorno `Development` y su configuración local. La definición de las variables corresponde a la siguiente sección.
- Usar bases de datos, cuentas y datos ficticios exclusivos de desarrollo, incluidos usuarios de distintos roles, paquetes, coordenadas y códigos QR de ejemplo. Mantener las credenciales fuera del repositorio mediante variables de entorno o secretos de usuario de .NET.
- Reservar puertos distintos para los microservicios y el API Gateway. Si se publican los puertos habituales de PostgreSQL (`5432`) y MongoDB (`27017`) en el equipo, comprobar que estén libres y limitar su acceso al entorno local.
- Configurar las direcciones de conexión según dónde se ejecute cada componente: desde el equipo se usa el puerto publicado del contenedor; entre contenedores de una misma red se utiliza el nombre del servicio. En el [emulador Android](https://developer.android.com/studio/run/emulator-networking-address), `10.0.2.2` permite acceder al equipo anfitrión; un teléfono físico necesita una dirección del equipo accesible en su red y el permiso correspondiente en el firewall.
- Cuando se integre el cliente web, configurar los orígenes permitidos por la API. Para los clientes web y móvil, configurar la confianza en los certificados HTTPS de desarrollo para probar conexiones seguras, conforme a RNF5.

### Comprobación de la preparación

Desde la terminal integrada del IDE, comprobar que Git, el SDK y el motor de contenedores estén disponibles:

```text
git --version
git config user.name
git config user.email
dotnet --info
dotnet --list-sdks
docker version
docker ps
```

`docker version` debe mostrar tanto el cliente como el servidor. Para trabajar en la interfaz web se comprobarán también `node --version` y la versión del gestor de paquetes acordado; para Android, la sincronización del proyecto y la detección del dispositivo o emulador en Android Studio.

Una vez creado el esqueleto, desde la carpeta que contenga el `.csproj` del microservicio se deberá ejecutar `dotnet restore`, `dotnet build` y `dotnet run`, y comprobar su conexión con la base de datos local y una respuesta de su API. Estos pasos quedan como criterio de verificación del futuro esqueleto; todavía no pueden ejecutarse sobre el repositorio documental actual.
 
## Variables de entorno (solo nombres, nunca valores)

Los perfiles se seleccionan con `ASPNETCORE_ENVIRONMENT`. La configuración común vive en `appsettings.json` y cada perfil en `appsettings.{Perfil}.json`. Cualquier valor de esos archivos puede sobrescribirse con una variable de entorno usando `__` como separador de secciones (por ejemplo, `ConnectionStrings__Postgres`). Ningún secreto real debe versionarse.

### Variables de aplicación

| Variable | Entornos | Para qué |
|----------|----------|----------|
| `ASPNETCORE_ENVIRONMENT` | Local, pruebas, preprod, prod | Selecciona el perfil: `Development`, `Testing`, `Staging` o `Production` |
| `ASPNETCORE_URLS` | Local, preprod, prod | URL y puerto de escucha del microservicio |
| `ConnectionStrings__Postgres` | Local, pruebas, preprod, prod | Cadena completa de conexión a PostgreSQL (sobrescribe `appsettings`) |
| `ConnectionStrings__Mongo` | Local, pruebas, preprod, prod | Cadena completa de conexión a MongoDB (sobrescribe `appsettings`) |
| `Jwt__Key` | Local, pruebas, preprod, prod | Clave de firma de los tokens JWT |
| `Jwt__Issuer` | Local, preprod, prod | Emisor de los tokens |
| `Jwt__Audience` | Local, preprod, prod | Audiencia de los tokens |
| `Jwt__ExpirationMinutes` | Local, preprod, prod | Vigencia del token en minutos |
| `Cors__AllowedOrigins__0`, `__1`, … | Local, preprod, prod | Orígenes permitidos para los clientes web y móvil |

### Variables de infraestructura (contenedores)

| Variable | Entornos | Para qué |
|----------|----------|----------|
| `POSTGRES_HOST` / `POSTGRES_PORT` / `POSTGRES_DB` | Local, preprod, prod | Ubicación y nombre de la base PostgreSQL |
| `POSTGRES_USER` / `POSTGRES_PASSWORD` | Local, preprod, prod | Credenciales de PostgreSQL |
| `MONGO_HOST` / `MONGO_PORT` / `MONGO_DB` | Local, preprod, prod | Ubicación y nombre de la base MongoDB |
| `MONGO_USER` / `MONGO_PASSWORD` / `MONGO_AUTH_SOURCE` | Local, preprod, prod | Credenciales y base de autenticación de MongoDB |
| `MONGO_INITDB_ROOT_USERNAME` / `MONGO_INITDB_ROOT_PASSWORD` / `MONGO_INITDB_DATABASE` | Local, preprod | Inicialización del contenedor oficial de MongoDB |

### Archivos de configuración por entorno

| Archivo | Entorno | Contenido |
|---------|---------|-----------|
| `appsettings.json` | Todos | Configuración común; las cadenas de conexión y claves quedan vacías |
| `appsettings.Development.json` | Local | Conexiones a `localhost` con credenciales ficticias de desarrollo |
| `appsettings.Testing.json` | Pruebas | Vacío; los Testcontainers inyectan sus propios valores |
| `appsettings.Staging.json` | Preproducción | Vacío; los valores se inyectan desde Docker Compose o secretos |
| `appsettings.Production.json` | Producción | Vacío; los valores se inyectan desde Kubernetes o secretos |
| `.env.example` | Local, preprod | Nombres de variables y valores de ejemplo, sin credenciales reales |

>[!Important]
>En pruebas, `Testcontainers.PostgreSql` inyecta la conexión de PostgreSQL y MongoDB se simula o se levanta de forma aislada según el servicio. En preproducción y producción las credenciales se inyectan como variables de entorno o secretos; los archivos `appsettings` solo contienen valores vacíos o de ejemplo.
 
## Diferencias conocidas entre entornos

### Entornos de despliegue
* En los entornos de **desarrollo** y **pruebas** se puede trabajar con contenedores aislados que pueden ser configurados y monitoreados individualmente.

* En los entornos de **preproducción** y **producción** se maneja un despliegue en conjunto, lo que implica que módulos que fallen pueden afectar a otros. Por ello se debe implementar monitoreo constante, usando herramientas como health-checks para verificar el estado de cada elemento.

### Bases de datos
* En entorno **local** es mucho más fácil desplegar, modificar, y reiniciar una base de datos al trabajar con un contenedor Docker. Se puede probar y observar por separado del servicio a probar.

* En **pruebas** los testcontainers tardan más en activarse y solo viven mientras se realizan las pruebas por lo que es difícil identificar fallas propias de la BDD.

* En desarrollo y producción, se deben establecer redes de comunicación entre servicios y sus respectivas BDD, incluyendo configuraciones adicionales en el caso de **producción** que emplea kubernetes y requiere declarar conexiones entre módulos de manera más explícita.