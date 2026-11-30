# SistemaPeliculas

API REST (ASP.NET Core .NET 10 + MySQL) para una plataforma de películas: permite gestionar el catálogo de películas, las reseñas de los usuarios (calificación de 1 a 10), los actores, la lista de seguimiento (favoritos), el reparto de cada película, sus premios, su banda sonora y sus locaciones de rodaje. Incluye reportes con Dapper e inicio de sesión con JWT.

## Arquitectura

Solución en capas con cuatro proyectos:

- **SistemaPeliculas.Api** – controladores, middleware global de errores (`ExceptionHandlingMiddleware`) y `Program.cs` (configuración, JWT e inyección de dependencias).
- **SistemaPeliculas.Core** – entidades, DTOs, interfaces, QueryFilters, excepciones de negocio, CustomEntities de reportes y `PasswordService`.
- **SistemaPeliculas.Services** – servicios con las reglas de negocio y validadores (FluentValidation).
- **SistemaPeliculas.Infrastructure** – `PeliculasContext` (EF Core + Pomelo MySQL), configuraciones de las tablas, repositorios, Unit of Work, Dapper, consultas SQL y perfiles de AutoMapper.

Flujo: Cliente → Controlador → Servicio → Unit of Work → Repositorio → DbContext (o Dapper) → MySQL.

## Requisitos

- .NET SDK 10
- MySQL 8

## Instalación

1. Ejecutar `Database/DbPeliculas.sql` en MySQL Workbench. Crea la base `DbPeliculas`, las tablas (`user`, `movie`, `review`, `comment`, `actor`, `watchlist`, `movie_cast`, `award`, `soundtrack`, `filming_location`, `security`), datos de prueba y el usuario de conexión `peliculas`.
2. Verificar la cadena de conexión en `SistemaPeliculas/SistemaPeliculas/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "ConnectionMySql": "server=localhost;port=3306;database=DbPeliculas;uid=peliculas;pwd=Peliculas.2026;"
   }
   ```
   Si tu MySQL usa otro puerto, otro usuario u otra contraseña, ajústalos aquí.
3. Ejecutar la API:
   ```
   cd SistemaPeliculas
   dotnet run --project SistemaPeliculas --launch-profile http
   ```
   La API queda en `http://localhost:5093`.

### Si no conecta a la base de datos

La API abre una conexión al arrancar, así que cualquier error de conexión la detiene de inmediato. Revisar:

- Que el servicio de MySQL esté corriendo y que el puerto sea el de la cadena de conexión.
- Que usuario y contraseña de `appsettings.json` sean los mismos que creó el script (`peliculas` / `Peliculas.2026`).
- Que el script SQL se haya ejecutado completo (la base `DbPeliculas` y todas las tablas deben existir).

## Datos de prueba

Usuarios de la plataforma (tabla `user`, los que escriben reseñas; se indican con `userId`):

| Id | Usuario | Estado |
|---|---|---|
| 1 | Ana Rojas (ana.moderadora@peliculas.com) | Activo |
| 2 | Carlos Mendoza (carlos@mail.com) | Activo |
| 3 | Lucía Vargas (lucia@mail.com) | Activo |
| 4 | Pedro Flores (pedro@mail.com) | Inactivo |

Cuentas para iniciar sesión en la API (tabla `security`):

| Login | Contraseña | Rol |
|---|---|---|
| ana.moderadora@peliculas.com | Moderador.2026 | Administrator |
| carlos@mail.com | Usuario.2026 | Consumer |

## Seguridad y login

La API usa JWT. Primero se pide un token con login y contraseña, y ese token se envía en las demás peticiones en la cabecera `Authorization: Bearer <token>`. El token dura 30 minutos. Las contraseñas se guardan con hash PBKDF2.

| Operación | Endpoint | Acceso |
|---|---|---|
| Iniciar sesión (devuelve el token) | `POST /api/token` con `{ "user": "...", "password": "..." }` | Sin token |
| Registrar una cuenta | `POST /api/security` con `{ "name", "login", "password", "role" }` | Solo Administrator |
| Prueba por rol | `GET /api/test` | Solo Consumer |

Reglas del registro: login, nombre y contraseña son obligatorios, el rol solo puede ser `Administrator` o `Consumer` y el login no puede repetirse. La respuesta no incluye la contraseña.

Requieren token los casos de uso (movie, review, actors, watchlists, moviecast, award, soundtrack, filminglocation) y los reportes. `/api/comment` queda abierto.

Respuestas: **401** si falta el token, es inválido, venció o las credenciales son incorrectas; **403** si el rol no tiene permiso.

## Casos de uso

### Gestionar película

| Operación | Endpoint |
|---|---|
| Crear | `POST /api/movie` |
| Consultar catálogo | `GET /api/movie?title=&genre=` |
| Consultar por Id | `GET /api/movie/{id}` |
| Actualizar | `PUT /api/movie/{id}` |
| Eliminar | `DELETE /api/movie/{id}` |

Reglas: el título no puede repetirse, la fecha de estreno no puede ser anterior al 28/12/1895 y la descripción no puede contener palabras prohibidas (se validan al crear).

### Gestionar reseña

| Operación | Endpoint |
|---|---|
| Crear | `POST /api/review` |
| Consultar con filtros | `GET /api/review?userId=&movieId=&date=` (`date` en `dd-MM-yyyy`) |
| Consultar por Id | `GET /api/review/{id}` |
| Consultar reseñas de una película | `GET /api/review/movie/{movieId}` |
| Actualizar | `PUT /api/review/{id}` |
| Eliminar | `DELETE /api/review/{id}` |

Reglas: el usuario y la película deben existir, la película debe estar ya estrenada, la calificación va de 1 a 10, el texto no puede tener palabras inapropiadas y un usuario solo puede reseñar una vez cada película. Al actualizar, solo el autor puede editar la reseña y únicamente cambian la calificación y el texto.

### Gestionar actores

| Operación | Endpoint |
|---|---|
| Registrar actor | `POST /api/actors` |
| Consultar actores | `GET /api/actors?name=` |
| Consultar por Id | `GET /api/actors/{id}` |
| Actualizar | `PUT /api/actors/{id}` |
| Eliminar | `DELETE /api/actors/{id}` |

El actor guarda solo los datos de la persona (nombre, correo, fecha de nacimiento y si está activo). En qué películas participa y qué personaje hizo se registra en el reparto (`/api/moviecast`), por eso un actor puede estar en varias películas.

Reglas: para actualizar o eliminar, el actor debe existir, y no se puede eliminar un actor que tenga premios de actuación (Nominado o Ganador). Si se elimina un actor sin premios de actuación, también se elimina su participación en el reparto.

### Gestionar lista de seguimiento (favoritos)

| Operación | Endpoint |
|---|---|
| Agregar película | `POST /api/watchlists` |
| Consultar la lista de un usuario | `GET /api/watchlists/user/{userId}` |
| Quitar película | `DELETE /api/watchlists/{id}` |

Reglas: el usuario y la película deben existir y una película no puede estar repetida en la lista del mismo usuario.

### Gestionar reparto

| Operación | Endpoint |
|---|---|
| Agregar al reparto | `POST /api/moviecast` |
| Consultar con filtros | `GET /api/moviecast?movieId=&actorId=&castRole=` |
| Consultar por Id | `GET /api/moviecast/{id}` |
| Actualizar | `PUT /api/moviecast/{id}` |
| Eliminar | `DELETE /api/moviecast/{id}` |

Atributos: `movieId`, `actorId`, `characterName` (personaje), `castRole` (Principal, Secundario o Cameo) y `creditOrder`. Al filtrar por `movieId` el reparto viene ordenado por `creditOrder`.

Reglas: la película y el actor deben existir; el actor debe estar activo; el mismo actor no puede estar dos veces en una película; máximo 5 actores con rol Principal por película; el orden de créditos es mayor a 0 y no se repite en la película; no se puede eliminar, ni cambiar el actor o la película, de un registro cuyo actor tiene un premio de actuación (Nominado o Ganador) por esa película.

### Gestionar premios

| Operación | Endpoint |
|---|---|
| Registrar premio o nominación | `POST /api/award` |
| Consultar con filtros | `GET /api/award?movieId=&actorId=&year=&result=` |
| Consultar los más recientes (Dapper) | `GET /api/award/dapper?limit=10` |
| Consultar por Id | `GET /api/award/{id}` |
| Actualizar | `PUT /api/award/{id}` |
| Eliminar | `DELETE /api/award/{id}` |

Atributos: `awardName`, `category`, `year`, `movieId`, `actorId` (opcional) y `result` (Nominado o Ganador).

Reglas: la película (y el actor, si viene) deben existir; el año no puede ser anterior al estreno ni mayor al actual; en categorías de actuación (contienen "Actor" o "Actriz") el actor es obligatorio y debe estar en el reparto; solo hay un Ganador por premio, categoría y año; no se registra dos veces la misma nominación.

### Gestionar banda sonora

| Operación | Endpoint |
|---|---|
| Registrar canción | `POST /api/soundtrack` |
| Consultar con filtros | `GET /api/soundtrack?movieId=&artist=&trackType=` |
| Consultar por Id | `GET /api/soundtrack/{id}` |
| Actualizar | `PUT /api/soundtrack/{id}` |
| Eliminar | `DELETE /api/soundtrack/{id}` |

Atributos: `movieId`, `songTitle`, `artist`, `composer`, `duration` (`m:ss`), `appearanceMinute` y `trackType` (Original o Licenciada). Al filtrar por `movieId` las canciones vienen ordenadas por el minuto en que suenan.

Reglas: la película debe existir y estar estrenada; la misma canción (título + artista) no se repite en la película; el minuto de aparición no supera la duración de la película; la duración tiene formato `m:ss` y es mayor a 0.

### Gestionar locaciones de rodaje

| Operación | Endpoint |
|---|---|
| Registrar locación | `POST /api/filminglocation` |
| Consultar con filtros | `GET /api/filminglocation?movieId=&country=&locationType=` |
| Consultar por Id | `GET /api/filminglocation/{id}` |
| Actualizar | `PUT /api/filminglocation/{id}` |
| Eliminar | `DELETE /api/filminglocation/{id}` |

Atributos: `movieId`, `placeName`, `city`, `country`, `locationType` (Estudio o Exterior), `shootingStartDate`, `shootingEndDate` (texto, ej. `01-07-2018`) y `sceneDescription`.

Reglas: la película debe existir; la fecha de fin no es anterior a la de inicio; el rodaje termina antes del estreno; el mismo lugar (nombre + ciudad) no se repite en la película; el tipo solo puede ser Estudio o Exterior.

### Comentarios

`/api/comment` expone listar, consultar, crear, actualizar y eliminar comentarios de reseñas, sin capa de servicio ni validaciones.

## Reportes (Dapper)

Consultas SQL escritas a mano y ejecutadas con Dapper. Todas aceptan `?limit=` (por defecto 10).

| Reporte | Endpoint |
|---|---|
| Actores con más premios ganados | `GET /api/reportes/actores-mas-premiados` |
| Películas con más canciones en su banda sonora | `GET /api/reportes/peliculas-mas-canciones` |
| Países con más locaciones y cuántas películas se filmaron en cada uno | `GET /api/reportes/paises-locaciones` |

Reglas del primero: solo cuenta premios del actor por películas en cuyo reparto está, y solo aparecen actores con al menos un premio ganado.

## Respuestas y errores

Las respuestas correctas de los casos de uso y reportes se devuelven dentro de un objeto `ApiResponse` (`{ "data": ... }`). Los errores de validación y de reglas de negocio los captura el middleware global y se devuelven en JSON con `status`, `title`, `message`, `errors` y `traceId`. Un recurso inexistente en un `GET` por Id devuelve 404.

## Probar la API

Usar el archivo `SistemaPeliculas/SistemaPeliculas/SistemaPeliculas.http` (Visual Studio o la extensión REST Client de VS Code). Tiene el login, todos los endpoints y un ejemplo que hace fallar cada regla, con el estado esperado en el título. Primero ejecutar las dos peticiones de login y pegar los tokens en `@token` y `@tokenConsumer`.

## Preparar Azure

La API puede usar Azure Database for MySQL y Azure App Service mediante variables de entorno, sin modificar el código.

### Base de datos

1. Crear una instancia de Azure Database for MySQL.
2. Permitir las IP necesarias en **Networking**.
3. Crear o seleccionar la base `DbPeliculas`.
4. Ejecutar [Database/DbPeliculas.sql](Database/DbPeliculas.sql) sobre esa base.

Configurar en Azure App Service la variable:

```text
ConnectionStrings__ConnectionMySql
```

Con un valor similar a:

```text
server=SERVIDOR.mysql.database.azure.com;port=3306;database=DbPeliculas;uid=USUARIO;pwd=CONTRASENA;SslMode=Required;
```

También se deben configurar las siguientes variables:

```text
Authentication__SecretKey=una-clave-secreta-de-al-menos-32-caracteres
Authentication__Issuer=https://DOMINIO-AZURE.azurewebsites.net
Authentication__Audience=https://DOMINIO-AZURE.azurewebsites.net
ASPNETCORE_ENVIRONMENT=Production
```

No incluir contraseñas reales en `appsettings.json` ni confirmar archivos con secretos.

### Publicar en Azure App Service

La aplicación se publica desde la carpeta `SistemaPeliculas`:

```powershell
dotnet publish SistemaPeliculas/SistemaPeliculas.Api.csproj -c Release -o publish
Compress-Archive -Path publish\* -DestinationPath publish.zip -Force
az webapp deploy --resource-group GRUPO_RECURSOS --name NOMBRE_APP --src-path publish.zip
```

Crear `publish.zip` desde el directorio generado antes de ejecutar `az webapp deploy`.

Verificar el despliegue:

```text
https://NOMBRE_APP.azurewebsites.net/health
```

La respuesta debe indicar `status: healthy`.

### Entorno desplegado

Despliegue actual del proyecto:

```text
https://peliculas-grupo4-2026.azurewebsites.net
https://peliculas-grupo4-2026.azurewebsites.net/health
```

Recursos utilizados:

- Grupo de recursos: `socialmedia-gr`
- Servidor MySQL: `fabianmysql`
- Base de datos: `DbPeliculas`
- App Service: `peliculas-grupo4-2026`
- Plan: `myB1Plan` (B1, Linux)
- Región: Brazil South