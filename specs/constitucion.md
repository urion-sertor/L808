# Constitución del proyecto L808 · Sprint 3

Reglas que **todos** cumplimos al construir las apps. Si una IA propone otra cosa, gana este documento.

## 1. Qué construimos

Dos aplicaciones que **consumen la API REST del Sprint 2** y comparten la misma agenda:

| App | Usuarios | Pantallas del Figma | Equipo |
|---|---|---|---|
| Móvil (Android) | Clientes (artistas) | Las 17 del Figma (M-01 a M-14 y M-99) + 2 nuevas (M-15 y M-16) | Pol y Adrián |
| Escritorio (Windows) | Trabajadores de recepción | Las 10 del Figma (E-01 a E-06b y E-99) | Enrique y Oriol |

Las apps **no tienen base de datos propia**: todos los datos se leen y se escriben a través de la API. Una reserva hecha en el móvil tiene que aparecer en el escritorio al recargar la agenda, y al revés.

## 2. Tecnologías (decididas)

### Móvil
- **Android Studio**, lenguaje **Java**, `minSdk 26` (Android 8.0).
- **Una sola Activity** (`MainActivity`) + **Fragments**, con `BottomNavigationView` de 3 pestañas: Inicio, Mis sesiones y Perfil (como en el Figma). Login y registro van en su propia `Activity` (`AuthActivity`).
- **Retrofit 2 + Gson** para hablar con la API, y un **interceptor de OkHttp** que añade el token a todas las peticiones.
- **SharedPreferences** para guardar el token y los datos básicos del cliente.
- **Glide** solo para cargar la foto del avatar.

### Escritorio
- **C# .NET 8**, **Windows Forms**.
- Un **formulario principal** (`FormPrincipal`) con el menú lateral del Figma (Agenda, Reservas, Servicios, Cerrar sesión). Cada sección es un **UserControl**, no una ventana nueva.
- **`HttpClient`** (una única instancia para toda la app) + **`System.Text.Json`**.
- El login (E-01) es un formulario aparte (`FormLogin`).

### Común
- La **API del Sprint 2 no se modifica**, con una única excepción acordada: la **recuperación de contraseña** (ver `api/recuperar-password.md`), que añade una tabla y 2 endpoints y hace Enrique. Cualquier otro cambio se habla antes en el grupo.
- Nada de librerías extra sin acordarlo.

## 3. Conexión con la API

| Desde | URL base |
|---|---|
| Emulador de Android | `http://10.0.2.2:8000` (en el emulador, `127.0.0.1` es el propio móvil, no tu PC) |
| Móvil físico en la misma wifi | `http://IP_DE_TU_PC:8000`, arrancando la API con `uvicorn app.main:app --host 0.0.0.0` |
| Escritorio | `http://127.0.0.1:8000` |

**Duración de la sesión:** el token dura **120 minutos** en las dos apps (`JWT_EXPIRE_MIN` del `.env`). Pasado ese tiempo, la API responde 401 y la app vuelve al login.

- La URL base está **en un único sitio** de cada app (`ApiConfig.BASE_URL` en el móvil, `ApiConfig.BaseUrl` en el escritorio).
- En Android hay que activar `android:usesCleartextTraffic="true"` en el `AndroidManifest.xml`, porque la API es HTTP sin cifrar, y pedir el permiso `INTERNET`.
- **Token:** tras el login se guarda el `access_token` y se envía en cada petición con la cabecera `Authorization: Bearer <token>`. El móvil usa el login de **clientes** y el escritorio el de **trabajadores**.

## 4. Cómo se tratan las respuestas (igual en las dos apps)

| Respuesta | Qué hace la app |
|---|---|
| 200 / 201 | Muestra el resultado |
| 400 con `errores` | Marca en rojo cada campo de la lista con su `mensaje` (como en M-02 y E-06) |
| 400 / 404 / 409 sin `errores` | Muestra el texto de `detail` al usuario, tal cual: la API ya lo da en castellano |
| 401 | Borra el token y vuelve al login. Si estaba en el login, muestra `detail` |
| Sin conexión / timeout / 503 | Pantalla «Se ha cortado el beat» (M-99 / E-99) con botón **Reintentar**, que llama a `GET /api/salud` |

- **Las apps nunca inventan mensajes de error** que ya da la API: muestran `detail`.
- Las validaciones sencillas se hacen también en la app antes de enviar (campo vacío, contraseñas que no coinciden), pero la última palabra la tiene la API.
- Ninguna llamada a la API se hace en el hilo principal: en Android, con `enqueue` de Retrofit; en WinForms, con `async`/`await`. La interfaz nunca se congela.

## 5. Fechas y horas

- La API envía y recibe fechas en ISO sin zona horaria: `"2026-11-14T01:00:00"`, hora de Barcelona.
- **La noche cruza la medianoche**: una reserva del sábado a la 01:00 pertenece a la noche del viernes. Las apps muestran las sesiones de una noche juntas (19:00 a 04:00), como hace la API.
- Formatos en pantalla (copiados del Figma):
  - Fecha larga: `Viernes 13 de noviembre`.
  - Fecha corta (escritorio): `Vie 13/11`.
  - Franja: `01:00 – 02:00` (guion largo con espacios).
  - Precio: `25 €` (sin decimales si son `.00`).

## 6. Diseño visual

Se reproduce el Figma. Colores y tipografías del proyecto:

| Uso | Valor |
|---|---|
| Fondo oscuro | `#0E0F11` |
| Fondo claro | `#EEF1EF` |
| Acento (verde L808) | `#12D3A0` |
| Verde oscuro (texto sobre claro) | `#0B7A5C` |
| Títulos | Archivo (Black) |
| Texto | Inter |

Si una fuente no está disponible en la plataforma, se usa la más parecida del sistema. Los textos de la interfaz son **los del Figma**, sin cambiarlos.

## 7. Git

- Repo: `github.com/urion-sertor/L808`. Nuevas carpetas: `movil/` (proyecto de Android Studio) y `escritorio/` (solución de Visual Studio). Las specs están en `specs/`.
- **Una rama por persona** (`enrique`, `adrian`, `oriol`, `pol`). A `main` solo se llega con *pull request*, y solo con código que compila y funciona.
- Commits pequeños que digan qué hacen: `T-M04: catálogo de servicios en Inicio`.
- Cada uno toca **solo los archivos de sus tareas**. Los archivos comunes (`ApiClient`, `SesionManager`, temas, `FormPrincipal`) los crea quien hace la tarea base y los demás no los cambian sin avisar.
- No se suben: `build/`, `.gradle/`, `local.properties`, `bin/`, `obj/`, `.vs/`.

## 8. Fuera de alcance (no se hace)

- Pagos (se paga en el local) y chat.
- Recuperar la contraseña de los **trabajadores** (sus cuentas las gestiona el negocio). Sí se recupera la de los clientes.
- Notificaciones push.
- Modo sin conexión con datos guardados: sin conexión se muestra M-99 / E-99.
