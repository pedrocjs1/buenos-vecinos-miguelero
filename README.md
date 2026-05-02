# Vecinos Unidos

Plataforma para conectar **vecinos solicitantes** con **voluntarios** dispuestos a ayudar en su zona. Compuesta por una **API REST en .NET 8**, un **frontend web (ASP.NET MVC)** y una **app móvil Android nativa**.

> Proyecto académico — entrega de fin de cuatrimestre.

---

## Tabla de contenidos

1. [Arquitectura](#arquitectura)
2. [Tecnologías](#tecnologías)
3. [Instalación de prerequisitos](#instalación-de-prerequisitos) — paso a paso para Windows
4. [Clonar el repo](#clonar-el-repo)
5. [Configuración inicial (placeholders a reemplazar)](#configuración-inicial-placeholders-a-reemplazar)
6. [Cómo correr el proyecto](#cómo-correr-el-proyecto)
7. [Cómo probarlo / flujo de testing manual](#cómo-probarlo--flujo-de-testing-manual)
8. [Trabajar con Claude Code dentro de Antigravity](#trabajar-con-claude-code-dentro-de-antigravity)
9. [Estructura del repo](#estructura-del-repo)
10. [Endpoints de la API](#endpoints-de-la-api)
11. [Troubleshooting](#troubleshooting)
12. [Notas de seguridad](#notas-de-seguridad)

---

## Arquitectura

```
                ┌────────────────────┐
                │   Android (Java)   │
                │   VecinosUnidosApp │
                └─────────┬──────────┘
                          │ HTTPS / JSON  +  JWT Bearer
                          ▼
        ┌──────────────────────────────────────┐
        │       VecinosUnidos.API (REST)       │
        │   ASP.NET Core 8  +  JWT  +  EF Core │
        └─────────┬───────────────────┬────────┘
                  │                   │
                  ▼                   ▼
       ┌────────────────┐    ┌────────────────────┐
       │  MySQL 8.x     │    │  VecinosUnidos.Web │
       │ vecinos_unidos │    │  ASP.NET MVC + JS  │
       └────────────────┘    └────────────────────┘
```

La API es la única fuente de verdad. El frontend MVC y la app Android son **clientes** que consumen HTTP/JSON con autenticación JWT.

---

## Tecnologías

| Capa | Stack |
|------|-------|
| Backend API | .NET 8, ASP.NET Core Web API, EF Core 8, Pomelo MySQL provider, BCrypt.Net-Next, JWT Bearer, Swashbuckle (Swagger) |
| Base de datos | MySQL 8.x |
| Frontend Web | ASP.NET MVC 8, Bootstrap 5, vanilla JS (fetch), Google Maps JS API |
| App móvil | Android nativo (Java 17), Retrofit 2, OkHttp 4, Google Maps SDK, Material Components |
| Auth | JWT HS256 + BCrypt (workFactor 12) |

---

## Instalación de prerequisitos

> Sos programador así que la mayoría te va a sonar familiar; esta sección está para que tengas TODO lo que el proyecto necesita sin tener que buscar nada por fuera. Probado en Windows 10/11.

### 1. Git

- Descargar e instalar: https://git-scm.com/download/win
- Verificar:
  ```powershell
  git --version
  ```

### 2. .NET 8 SDK (no Runtime, **SDK**)

- Descargar el **SDK x64** desde https://dotnet.microsoft.com/download/dotnet/8.0
- Verificar:
  ```powershell
  dotnet --version    # debería imprimir 8.x.x
  dotnet --list-sdks  # debería listar 8.x.x
  ```
- Si `dotnet` no se reconoce después de instalar, abrir una terminal nueva (la variable PATH se refresca recién en sesiones nuevas).

### 3. MySQL 8.x

Hay dos opciones; usá la que prefieras.

**Opción A — MySQL Installer (más simple en Windows):**
- Descargar: https://dev.mysql.com/downloads/installer/
- Instalar `MySQL Server 8.x` + `MySQL Workbench` (UI gráfica para inspeccionar la base).
- Durante la instalación, fijar **usuario `root`** y **password `root`** (es lo que está hardcodeado en `appsettings.json`; si elegís otra password, editá ese archivo después).
- Verificar que el servicio esté corriendo:
  ```powershell
  Get-Service MySQL80    # estado: Running
  ```

**Opción B — Docker (más liviano, no instala nada permanente):**
```powershell
docker run --name mysql-vecinos -e MYSQL_ROOT_PASSWORD=root -p 3306:3306 -d mysql:8
```

Verificar conexión (cualquier opción):
```powershell
mysql -u root -p
# password: root
# Si entra al prompt mysql>, está OK. Salir con: exit
```

### 4. Android Studio (solo si vas a probar la app móvil)

- Descargar Android Studio (Hedgehog 2023.1 o superior): https://developer.android.com/studio
- Durante la primera apertura, dejar que descargue:
  - **Android SDK 34** (compileSdk del proyecto)
  - **Android SDK Platform-Tools**
  - Al menos **un emulador** (System Image — ej. Pixel 6 + API 34)
- Verificar instalación: en Android Studio, abrir cualquier proyecto y comprobar que SDK Manager muestra "Android 14 (API 34)" instalado.

### 5. Google Maps API Key (necesaria para los mapas, opcional si solo testeás CRUD)

- Ir a https://console.cloud.google.com
- Crear un proyecto (o usar uno existente).
- En **APIs & Services → Library**, habilitar:
  - **Maps JavaScript API** (para el frontend Web)
  - **Maps SDK for Android** (para la app móvil)
- En **APIs & Services → Credentials**, crear una **API Key**.
- Copiarla; vas a pegarla en 2 archivos (sección "Configuración inicial" más abajo).
- **Recomendación**: restringir la key a esas 2 APIs y a tu dominio/package name para evitar abuso.

> Si no querés generar la key ahora, podés probar todo el CRUD (login, registro, crear solicitudes, listas, reseñas) **sin mapa** — solo no vas a poder ver el mapa visual. Las solicitudes igual se crean si pasás lat/lng a mano por Swagger.

---

## Clonar el repo

```powershell
git clone https://github.com/pedrocjs1/buenos-vecinos-miguelero.git
cd buenos-vecinos-miguelero
```

---

## Configuración inicial (placeholders a reemplazar)

Antes de correr nada, hay **3 placeholders** que reemplazar:

| Archivo | Placeholder | Reemplazar por |
|---------|-------------|----------------|
| `VecinosUnidos.API/appsettings.json` → `Jwt.Secret` | `CAMBIAR_ESTA_CLAVE_POR_UNA_SUPER_SECRETA_DE_AL_MENOS_32_CHARS` | Cualquier string aleatorio de **mínimo 32 caracteres**. Ej: `openssl rand -base64 48` o cualquier random largo |
| `VecinosUnidos.Web/appsettings.json` → `ApiSettings.GoogleMapsApiKey` | `TU_API_KEY_GOOGLE_MAPS` | Tu Google Maps API Key |
| `android/app/src/main/AndroidManifest.xml` → meta-data `com.google.android.geo.API_KEY` | `TU_API_KEY_GOOGLE_MAPS` | Tu Google Maps API Key (la misma) |

Si tu MySQL **no** usa `root`/`root` o **no** está en `localhost:3306`, además editar:

| Archivo | Campo |
|---------|-------|
| `VecinosUnidos.API/appsettings.json` → `ConnectionStrings.DefaultConnection` | Cambiar `server=`, `user=`, `password=` |

---

## Cómo correr el proyecto

### Paso 1 — Crear la base de datos

Desde la raíz del repo:

```powershell
mysql -u root -p < database/init.sql
```

Esto crea la base `vecinos_unidos` con las 3 tablas (`usuarios`, `solicitudes`, `resenas`), índices, FKs y CHECK constraint del rating (1–5).

Para verificar:
```powershell
mysql -u root -p -e "USE vecinos_unidos; SHOW TABLES;"
# debería listar: resenas, solicitudes, usuarios
```

### Paso 2 — Levantar la API

```powershell
cd VecinosUnidos.API
dotnet restore
dotnet run
```

→ La API queda en **http://localhost:5000**.
→ Swagger UI: **http://localhost:5000/swagger** (probar endpoints sin código).

Dejar esa terminal abierta.

### Paso 3 — Levantar el frontend MVC

En **otra** terminal:

```powershell
cd VecinosUnidos.Web
dotnet run
```

→ Frontend en **http://localhost:5100**. Abrirlo en el browser.

### Paso 4 — Levantar la app Android (opcional)

1. Abrir **Android Studio** → File → Open → seleccionar la carpeta `android/` del repo.
2. Esperar a que sincronice Gradle (descarga Gradle 8.2 + dependencias automáticamente — la primera vez tarda unos minutos).
3. Si Android Studio pregunta por crear el `gradle-wrapper.jar`, aceptar (lo regenera solo).
4. Crear/elegir un emulador (Tools → Device Manager → Create Device → Pixel 6 + API 34).
5. Apretar **Run ▶**.

> La app apunta a `http://10.0.2.2:5000/api/` por defecto (esa es la IP especial del emulador para llegar al `localhost` de la PC). Si usás un **dispositivo físico** en la misma red WiFi, editar `android/app/src/main/java/com/vecinosunidos/api/ApiClient.java` y cambiar `BASE_URL` por la IP real de tu PC (ej. `http://192.168.0.10:5000/api/`).

---

## Cómo probarlo / flujo de testing manual

> Esta es la "ruta feliz" de extremo a extremo. Hacela toda y vas a haber tocado todos los endpoints.

### Setup mínimo: dos usuarios

1. Abrir http://localhost:5100/Auth/Register en el browser.
2. Crear un **Solicitante**:
   - Nombre: `Ana Solicitante`
   - Email: `ana@test.com`
   - Teléfono: `1112345678`
   - Password: `123456`
   - Rol: **Solicitante (necesito ayuda)**
3. Logout (botón "Salir" en navbar).
4. Volver a `/Auth/Register` y crear un **Voluntario**:
   - Nombre: `Bruno Voluntario`
   - Email: `bruno@test.com`
   - Teléfono: `1198765432`
   - Password: `123456`
   - Rol: **Voluntario (quiero ayudar)**

### Flujo principal

| # | Quién | Qué hace | Cómo se verifica |
|---|-------|----------|------------------|
| 1 | Ana (solicitante) | Login → Dashboard → "Nueva solicitud" → completa título + descripción + click en mapa para fijar punto → Publicar | Vuelve al Dashboard, ve su solicitud con badge "Pendiente" |
| 2 | Ana | Logout |  |
| 3 | Bruno (voluntario) | Login → Dashboard | Ve la solicitud de Ana en "Solicitudes pendientes" |
| 4 | Bruno | Botón "Aceptar" en la card | El badge cambia a "Aceptada" y aparece en "Tus solicitudes aceptadas" |
| 5 | Bruno | Botón "Marcar atendida" | El badge cambia a "Atendida" y aparece el botón "Reseñar" |
| 6 | Bruno | Click en "Reseñar" → 5 estrellas + comentario → Enviar | Vuelve al Dashboard |
| 7 | Bruno | Logout |  |
| 8 | Ana | Login → Dashboard → ve su solicitud "Atendida" con botón "Reseñar" |  |
| 9 | Ana | Reseñar a Bruno con 4 estrellas + comentario |  |
| 10 | Ana | Click en "Mi Perfil" en navbar | Ve su perfil con la reseña que le dejó Bruno y el promedio |
| 11 | Ana | Click en "Mapa" en navbar | Ve marcadores de solicitudes pendientes en su radio |
| 12 | Ana | Click en "Solicitudes" en navbar | Ve la tabla con todas las solicitudes y filtro por estado |

### Probando endpoints sin la UI (Swagger)

1. Ir a http://localhost:5000/swagger
2. POST `/api/auth/login` con body:
   ```json
   { "email": "ana@test.com", "password": "123456" }
   ```
3. Copiar el `token` de la respuesta.
4. Click en **Authorize** (candado verde arriba a la derecha) → pegar `Bearer <token>` → Authorize.
5. Probar cualquier otro endpoint.

### App Android — flujo equivalente

Una vez la API está corriendo:
1. Abrir la app en el emulador → Login con `bruno@test.com` / `123456`.
2. Ver lista de solicitudes pendientes en MainActivity.
3. Menú (3 puntos arriba a la derecha) → Mapa: ver marcadores.
4. Menú → Perfil: ver datos + reseñas.
5. Para probar como Solicitante: Logout → Login con `ana@test.com` → tap en el FAB (+) para crear nueva solicitud.

---

## Trabajar con Claude Code dentro de Antigravity

> Antigravity es el IDE/agente que tu amigo usa. Claude Code está disponible como herramienta dentro de él. Estas son las instrucciones para que pueda iterar sobre el código.

### Instalación de Claude Code (si todavía no la tiene)

1. **Tener Node.js 18+ instalado**: https://nodejs.org (descargar LTS).
2. Instalar Claude Code globalmente:
   ```powershell
   npm install -g @anthropic-ai/claude-code
   ```
3. Verificar:
   ```powershell
   claude --version
   ```
4. Loguearse con su cuenta de Anthropic la primera vez:
   ```powershell
   claude
   # sigue las instrucciones de auth en el browser
   ```

### Abrir el proyecto y empezar a trabajar

```powershell
cd buenos-vecinos-miguelero
claude
```

Eso abre una sesión interactiva en la raíz del proyecto. Claude ya ve toda la estructura.

### Comandos útiles dentro de Claude Code

| Comando | Para qué sirve |
|---------|----------------|
| `/init` | Crea un `CLAUDE.md` con resumen del proyecto (útil la primera vez) |
| `/clear` | Resetea el contexto de la conversación |
| `/help` | Ver todos los comandos disponibles |
| `/review` | Revisa los cambios actuales como un PR |
| `! <comando>` | Ejecuta un comando shell sin que Claude lo proxy-ee. Ej: `! dotnet build` |
| `Esc Esc` | Volver atrás varios mensajes (corregir rumbo) |

### Pedidos típicos para hacer cambios

> Usá lenguaje natural y concreto. Algunos ejemplos para este proyecto:

- "Agregá un endpoint `GET /api/solicitudes/mias` que devuelva las solicitudes del usuario logueado."
- "En el frontend Web, agregá un buscador de texto en `Solicitudes/Lista.cshtml` que filtre por título."
- "En la app Android, cuando tap en una card de solicitud, abrir una `DetalleActivity` con título, descripción completa y mapa centrado en el punto."
- "Cambiá el JWT para que expire a los 30 días en lugar de 120 minutos."
- "Sumá tests unitarios para `SolicitudService.AceptarAsync` cubriendo: solicitud no encontrada, ya aceptada, OK."

Claude va a leer los archivos relevantes, hacer los cambios y mostrarte el diff. Después le decís "commiteá esto" o lo hacés vos a mano.

### Pedirle que verifique antes de cerrar

Después de cualquier cambio, pedile:
```
Verificá que todo compile (dotnet build de la solución y revisión estática del Android) y corregí lo que haga falta.
```

---

## Estructura del repo

```
buenos-vecinos-miguelero/
├── VecinosUnidos.sln                 # Solución .NET (4 proyectos)
├── VecinosUnidos.API/                # ASP.NET Core 8 — Web API (puerto 5000)
│   ├── Controllers/                  #   AuthController, UsuariosController, SolicitudesController, ResenasController
│   ├── Middleware/                   #   ErrorHandlingMiddleware (mapeo DomainException → HTTP)
│   ├── Services/                     #   CurrentUserService (lee JWT claims)
│   ├── Program.cs                    #   DI, JWT, CORS, Swagger
│   └── appsettings.json              #   ⚠ Jwt.Secret y ConnectionString a configurar
├── VecinosUnidos.Core/               # Class library — modelo de dominio (sin dependencias)
│   ├── Models/                       #   Usuario, Solicitud, Resena + enums
│   ├── DTOs/                         #   Request/Response DTOs
│   ├── Interfaces/                   #   Contratos de servicios y repos
│   ├── Settings/                     #   JwtSettings
│   ├── Helpers/                      #   GeoHelper (fórmula Haversine)
│   └── Exceptions/                   #   DomainException + jerarquía
├── VecinosUnidos.Infrastructure/     # Class library — EF Core + auth + servicios
│   ├── Persistence/
│   │   ├── Configurations/           #   IEntityTypeConfiguration<T> por entidad
│   │   ├── Repositories/
│   │   └── VecinosUnidosDbContext.cs
│   ├── Security/                     #   BCryptPasswordHasher, JwtTokenGenerator
│   ├── Services/                     #   AuthService, UsuarioService, SolicitudService, ResenaService
│   └── DependencyInjection.cs        #   AddInfrastructure(services, config)
├── VecinosUnidos.Web/                # ASP.NET MVC — frontend (puerto 5100)
│   ├── Controllers/                  #   Devuelven solo Views (la lógica está en JS contra la API)
│   ├── Views/                        #   Razor (.cshtml)
│   │   ├── Auth/                     #     Login, Register
│   │   ├── Home/                     #     Dashboard según rol
│   │   ├── Solicitudes/              #     Crear, Lista, Mapa
│   │   ├── Usuarios/                 #     Perfil
│   │   ├── Resenas/                  #     Crear
│   │   └── Shared/                   #     _Layout (navbar + footer)
│   └── wwwroot/
│       ├── css/site.css
│       └── js/site.js                #   Helper fetch() con JWT, alerts, auth state
├── android/                          # App nativa Android (Java 17, minSdk 24, targetSdk 34)
│   ├── app/src/main/
│   │   ├── java/com/vecinosunidos/
│   │   │   ├── activities/           #     Login, Register, Main, CrearSolicitud, Mapa, Perfil
│   │   │   ├── adapters/             #     SolicitudAdapter (RecyclerView)
│   │   │   ├── api/                  #     ApiClient (Retrofit), ApiService, AuthInterceptor, TokenManager
│   │   │   └── models/               #     POJOs Usuario, Solicitud, Resena + DTOs
│   │   ├── res/layout/               #     Layouts XML Material Design
│   │   ├── res/values/               #     colors, strings, themes
│   │   ├── res/menu/                 #     main_menu (acciones de la toolbar)
│   │   └── AndroidManifest.xml       #   ⚠ Google Maps API Key a configurar
│   └── build.gradle                  #   Dependencias: Retrofit, OkHttp, Maps, Material
├── database/
│   └── init.sql                      # Script de creación de la BD
├── .gitignore
├── prompt-claude-code.md             # Prompt original que generó este proyecto (referencia)
└── README.md
```

---

## Endpoints de la API

| Método | Ruta | Descripción | Auth |
|--------|------|-------------|------|
| POST | `/api/auth/register` | Registra usuario y devuelve JWT | No |
| POST | `/api/auth/login` | Login y devuelve JWT | No |
| GET | `/api/usuarios/{id}` | Perfil de un usuario | Bearer |
| PUT | `/api/usuarios/{id}` | Actualizar perfil (sólo el propio) | Bearer |
| GET | `/api/usuarios/{id}/reputacion` | Promedio + cantidad de reseñas | Bearer |
| POST | `/api/solicitudes` | Crear solicitud | Bearer (rol Solicitante) |
| GET | `/api/solicitudes?estado={1-4}` | Listar solicitudes (filtro opcional) | Bearer |
| GET | `/api/solicitudes/cercanas?lat=&lng=&distanciaKm=` | Pendientes en un radio (Haversine) | Bearer |
| PUT | `/api/solicitudes/{id}/aceptar` | Aceptar solicitud | Bearer (rol Voluntario) |
| PUT | `/api/solicitudes/{id}/atender` | Marcar como atendida | Bearer (voluntario asignado) |
| PUT | `/api/solicitudes/{id}/cancelar` | Cancelar solicitud | Bearer (creador) |
| POST | `/api/resenas` | Crear reseña tras solicitud Atendida | Bearer (participante) |
| GET | `/api/resenas/usuario/{id}` | Reseñas recibidas por un usuario | No |

### Enums

- **RolUsuario**: `1` = Voluntario, `2` = Solicitante
- **EstadoSolicitud**: `1` = Pendiente, `2` = Aceptada, `3` = Atendida, `4` = Cancelada

---

## Troubleshooting

| Síntoma | Causa probable | Solución |
|---------|----------------|----------|
| `dotnet` no se reconoce | .NET SDK no instalado o terminal vieja | Instalar SDK 8 y abrir nueva terminal |
| `mysql -u root -p < init.sql` da "Access denied" | Password de root distinto al esperado | Editar `appsettings.json` con el password real, o resetear el de MySQL |
| API arranca pero responde 500 al primer request | MySQL no corre / DB no existe | Verificar `Get-Service MySQL80` y correr `init.sql` |
| Frontend MVC carga pero login da "Failed to fetch" o CORS error | API caída, en otro puerto, o el browser bloqueó por CORS | Verificar que la API esté en `localhost:5000`. Si moviste el puerto, actualizar `VecinosUnidos.Web/appsettings.json` → `ApiSettings.BaseUrl` y agregar el origen en `Program.cs` (CORS) de la API |
| Login OK pero `/api/...` devuelve 401 | Token expiró (120 min por defecto) | Re-login. Configurable en `appsettings.json` → `Jwt.ExpiresInMinutes` |
| Web no muestra el mapa (gris/blanco) | API Key sin "Maps JavaScript API" habilitada o key vacía | Habilitar la API en Google Cloud Console y reemplazar key |
| Android no muestra el mapa | API Key sin "Maps SDK for Android" habilitada o key vacía | Habilitar la API y reemplazar key en `AndroidManifest.xml` |
| Android emulador no se conecta a la API ("Failed to connect") | App apunta a `localhost` y desde el emulador eso es el propio Android | Ya está configurado en `ApiClient.java` con `10.0.2.2`. Si no, verificar que la API esté arriba en la PC |
| Dispositivo físico Android no conecta | `10.0.2.2` solo funciona en emulador | Cambiar `BASE_URL` en `ApiClient.java` por la IP real de la PC (ej. `http://192.168.1.50:5000/api/`) y asegurar que la PC y el celu estén en la misma red |
| Android Studio no encuentra `gradle-wrapper.jar` | El jar no está en el repo (intencional) | Aceptar cuando AS pide regenerarlo, o ejecutar `gradle wrapper` en `android/` si tenés Gradle CLI |
| Build Android falla por "minSdkVersion" | Emulador con API < 24 | Crear un emulador con API 24+ (recomendado API 34) |
| `dotnet run` dice "port 5000 already in use" | Otro proceso lo usa | Matar el proceso (ej. `Get-NetTCPConnection -LocalPort 5000` → `Stop-Process -Id <PID>`) o cambiar el puerto en `Properties/launchSettings.json` |

---

## Notas de seguridad

- Los passwords se almacenan hasheados con BCrypt (workFactor 12).
- El JWT secret debe ser una cadena aleatoria de **al menos 32 caracteres** en producción. El default del repo cumple el largo pero **es público** — cambiarlo antes de cualquier deploy real.
- En desarrollo la API permite tráfico **sin TLS** (`UseHttpsRedirection` deshabilitado) y CORS abierto a `localhost:5100`, `localhost:5173` y `localhost:3000`. Para producción: restringir orígenes y habilitar HTTPS.
- La app Android usa `usesCleartextTraffic="true"` para poder hablar con `http://10.0.2.2:5000`. **Eliminar antes de publicar** en Play Store.

---

## Capturas de pantalla

> Pendientes para la entrega final. Se sugieren capturas de:

- [ ] Login y registro (web + Android)
- [ ] Dashboard según rol (solicitante vs voluntario)
- [ ] Mapa de solicitudes pendientes
- [ ] Pantalla de creación de solicitud con mapa
- [ ] Perfil con reseñas y promedio

---

## Licencia

Proyecto académico. Sin licencia explícita.
