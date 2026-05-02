# Prompt para Claude Code — Vecinos Unidos

> **Cómo usar:** Copiá cada fase y pegala en Claude Code por separado. Esperá a que termine una fase antes de lanzar la siguiente. Esto evita que se corte o genere código incompleto.

---

## FASE 1 — Backend .NET 8 (estructura + auth + modelos)

```
Creá un proyecto ASP.NET Core Web API (.NET 8) llamado "VecinosUnidos.API" usando Clean Architecture. Estructura de carpetas:

VecinosUnidos/
├── VecinosUnidos.API/          (Controllers, Program.cs, config)
├── VecinosUnidos.Core/         (Models, DTOs, Interfaces)
├── VecinosUnidos.Infrastructure/ (EF Core DbContext, Repositories, Services)

MODELOS (Entity Framework Core con MySQL vía Pomelo):

Usuario: Id(int), Nombre(string), Email(string unique), PasswordHash(string), Telefono(string), Rol(enum: Voluntario/Solicitante), FechaRegistro(DateTime), PromedioReputacion(double)

Solicitud: Id(int), Titulo(string), Descripcion(string), Latitud(double), Longitud(double), Estado(enum: Pendiente/Aceptada/Atendida/Cancelada), FechaCreacion(DateTime), UsuarioSolicitanteId(int FK), VoluntarioAsignadoId(int? FK nullable)

Resena: Id(int), Rating(int 1-5), Comentario(string), FechaCreacion(DateTime), AutorId(int FK), DestinatarioId(int FK), SolicitudId(int FK)

Configurá:
- DbContext con las 3 tablas y relaciones
- Connection string para MySQL en appsettings.json (server=localhost;database=vecinos_unidos;user=root;password=root)
- JWT auth con BCrypt para hash de passwords
- Middleware global de manejo de errores
- Swagger habilitado
- CORS habilitado para localhost:5173 y localhost:3000

Generá:
- AuthController (POST /api/auth/register, POST /api/auth/login) con JWT token response
- IAuthService + AuthService con BCrypt y generación de JWT
- DTOs: RegisterDto, LoginDto, AuthResponseDto
- Program.cs completo con todos los servicios registrados

Que compile y funcione. Incluí un script SQL de creación de la base de datos como archivo "database/init.sql".
```

---

## FASE 2 — Backend CRUD completo

```
Continuá el proyecto VecinosUnidos. Agregá los controllers, services y repositories que faltan:

1. UsuariosController:
   - GET /api/usuarios/{id} (perfil)
   - PUT /api/usuarios/{id} (actualizar perfil, solo el propio usuario)
   - GET /api/usuarios/{id}/reputacion

2. SolicitudesController:
   - POST /api/solicitudes (crear, solo rol Solicitante, requiere auth)
   - GET /api/solicitudes (listar todas con filtro opcional por estado)
   - GET /api/solicitudes/cercanas?lat=X&lng=Y&distanciaKm=Z (fórmula Haversine)
   - PUT /api/solicitudes/{id}/aceptar (solo Voluntario, cambia estado a Aceptada y asigna voluntario)
   - PUT /api/solicitudes/{id}/atender (solo el voluntario asignado, cambia a Atendida)
   - PUT /api/solicitudes/{id}/cancelar (solo el solicitante creador)

3. ResenasController:
   - POST /api/resenas (crear, solo si la solicitud está en estado Atendida, validar que el autor participó)
   - GET /api/resenas/usuario/{id} (listar reseñas de un usuario)

Para cada controller:
- Interfaz IXxxService + implementación XxxService
- Interfaz IXxxRepository + implementación XxxRepository
- DTOs de request y response separados
- Validaciones de datos con DataAnnotations
- Autorización por rol con [Authorize(Roles = "...")] donde corresponda
- Actualizar el cálculo de PromedioReputacion del usuario al crear una reseña

Registrá todos los servicios en Program.cs. Que compile.
```

---

## FASE 3 — Frontend ASP.NET MVC

```
Agregá un proyecto ASP.NET MVC (.NET 8) llamado "VecinosUnidos.Web" a la solución existente. Este frontend consume la API REST del backend via fetch() en JavaScript.

Vistas necesarias (usa Bootstrap 5 CDN, diseño limpio y moderno):

1. Auth/Login.cshtml — formulario de login, guarda JWT en localStorage
2. Auth/Register.cshtml — formulario de registro con selector de rol
3. Home/Dashboard.cshtml — dashboard distinto según rol:
   - Solicitante: ve sus solicitudes + botón crear nueva
   - Voluntario: ve solicitudes pendientes cercanas + sus solicitudes aceptadas
4. Solicitudes/Crear.cshtml — formulario con mapa para seleccionar ubicación (Google Maps JS API)
5. Solicitudes/Lista.cshtml — tabla/cards de solicitudes con filtro por estado
6. Solicitudes/Mapa.cshtml — mapa Google Maps mostrando markers de solicitudes pendientes, click en marker muestra detalle
7. Usuarios/Perfil.cshtml — ver/editar perfil + lista de reseñas recibidas + promedio
8. Resenas/Crear.cshtml — formulario de calificación (estrellas 1-5 + comentario)

Layout compartido (_Layout.cshtml):
- Navbar con links según si está logueado o no
- Footer simple

JavaScript compartido (site.js):
- Función helper para fetch con JWT header
- Función para verificar auth y redirigir si no hay token
- Manejo de logout (limpiar localStorage)

Configurá el proyecto para correr en puerto 5100. La API corre en 5000.
Poné un placeholder "TU_API_KEY_GOOGLE_MAPS" donde vaya la key de Google Maps.
```

---

## FASE 4 — App Android (Java)

```
Creá un proyecto Android (Java, minSdk 24, targetSdk 34) llamado "VecinosUnidosApp" en una carpeta "android/" del repo.

Estructura:
android/app/src/main/java/com/vecinosunidos/
├── activities/
│   ├── LoginActivity.java
│   ├── RegisterActivity.java
│   ├── MainActivity.java (home/dashboard)
│   ├── CrearSolicitudActivity.java
│   ├── MapaActivity.java
│   └── PerfilActivity.java
├── adapters/
│   └── SolicitudAdapter.java (RecyclerView)
├── api/
│   ├── ApiClient.java (Retrofit singleton, base URL configurable)
│   ├── ApiService.java (interfaz Retrofit con todos los endpoints)
│   └── TokenManager.java (SharedPreferences para JWT)
├── models/
│   ├── Usuario.java
│   ├── Solicitud.java
│   ├── Resena.java
│   └── dtos/ (LoginRequest, RegisterRequest, AuthResponse, etc.)

Dependencias (build.gradle):
- Retrofit 2.9.0 + converter-gson
- OkHttp3 logging interceptor
- Google Maps + Play Services Location
- RecyclerView, CardView, Material Components

Funcionalidades:
1. Login/Register con Retrofit, guardar token en SharedPreferences
2. MainActivity: RecyclerView con solicitudes (según rol del usuario)
3. CrearSolicitudActivity: formulario + mapa para seleccionar punto
4. MapaActivity: Google Map con markers de solicitudes pendientes, click muestra info
5. PerfilActivity: datos del usuario + reseñas recibidas

Interceptor OkHttp que agrega "Authorization: Bearer {token}" a cada request.
Base URL por defecto: http://10.0.2.2:5000/api/ (emulador Android → localhost).
Placeholder "TU_API_KEY_GOOGLE_MAPS" en AndroidManifest.xml.

Generá todos los layouts XML con Material Design. Que compile.
```

---

## FASE 5 — README e instrucciones

```
Creá un README.md completo en la raíz del proyecto con:

1. Título y descripción del proyecto
2. Arquitectura del sistema (diagrama ASCII simple mostrando: Android App → API ← MVC Web)
3. Tecnologías usadas
4. Prerequisitos (MySQL, .NET 8 SDK, Android Studio, Google Maps API Key)
5. Instrucciones paso a paso para correr:
   a. Crear la base de datos MySQL (usar el script init.sql)
   b. Correr migraciones EF Core
   c. Levantar la API
   d. Levantar el frontend MVC
   e. Abrir el proyecto Android en Android Studio
   f. Configurar la Google Maps API Key en los 3 lugares
6. Estructura de carpetas del repo
7. Endpoints de la API (tabla con método, ruta, descripción, auth requerida)
8. Capturas de pantalla placeholder (mencionar que se agregarán)

También creá un archivo .gitignore apropiado para .NET + Android + IDEs.
```

---

## Tips para ejecutar en Claude Code

1. **Antes de empezar**, creá la carpeta del proyecto:
   ```bash
   mkdir vecinos-unidos && cd vecinos-unidos
   ```

2. **Pegá cada fase de a una**. No mandes todo junto.

3. **Después de cada fase**, pedile a Claude Code:
   ```
   Verificá que todo compile sin errores y corregí lo que haga falta.
   ```

4. **Para la base de datos**, necesitás MySQL corriendo localmente. Después de la Fase 1:
   ```bash
   mysql -u root -p < database/init.sql
   cd VecinosUnidos.API && dotnet ef database update
   ```

5. **Google Maps API Key**: sacá una en https://console.cloud.google.com (Maps JavaScript API + Maps SDK for Android). Reemplazá "TU_API_KEY_GOOGLE_MAPS" en los 3 archivos.
