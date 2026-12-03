# Constitución del proyecto L808 · Sprint 3

Reglas que **todos** cumplimos al construir las apps. Si una IA propone otra cosa, gana este documento.

## 1. Qué construimos

Dos aplicaciones que **consumen la API REST del Sprint 2** y comparten la misma agenda:

| App | Usuarios | Pantallas del Figma | Equipo |
|---|---|---|---|
| Móvil (Android) | Clientes (artistas) | Las 17 del Figma (M-01 a M-14 y M-99) + 2 nuevas (M-15 y M-16) | Pol y Adrián |
| Escritorio (Windows) | Trabajadores de recepción | Las 10 del Figma (E-01 a E-06b y E-99) + 1 nueva (E-07 Horario y festivos) | Enrique y Oriol |

Las apps **no tienen base de datos propia**: todos los datos se leen y se escriben a través de la API. Una reserva hecha en el móvil tiene que aparecer en la agenda del escritorio **sola, en menos de 10 segundos** (refresco automático), y al revés.

El enunciado del Sprint 3 y cómo se entrega están en [`entrega.md`](entrega.md).

## 2. Tecnologías (decididas)

### Móvil
- **Android Studio**, lenguaje **Java**, `minSdk 26` (Android 8.0).
- **Una sola Activity** (`MainActivity`) + **Fragments**, con `BottomNavigationView` de 3 pestañas: Inicio, Mis sesiones y Perfil (como en el Figma). Login y registro van en su propia `Activity` (`AuthActivity`).
- **Retrofit 2 + Gson** para hablar con la API, y un **interceptor de OkHttp** que añade el token a todas las peticiones.
- Patrón **MVVM**: cada pantalla tiene un `ViewModel` (androidx.lifecycle) que hace las llamadas y expone el estado de la pantalla con `LiveData<EstadoUi<T>>` (ver sección 5). Los Fragments solo pintan.
- **EncryptedSharedPreferences** (androidx.security) para guardar el token cifrado y los datos básicos del cliente.
- **Glide** solo para cargar la foto del avatar.

### Escritorio
- **C# .NET 8**, **Windows Forms**.
- Un **formulario principal** (`FormPrincipal`) con el menú lateral del Figma (Agenda, Reservas, Servicios, Cerrar sesión). Cada sección es un **UserControl**, no una ventana nueva.
- **`HttpClient`** (una única instancia para toda la app) + **`System.Text.Json`**.
- El login (E-01) es un formulario aparte (`FormLogin`).
- Organización por **capas**: `Modelos` (DTOs), `Api` (acceso a la API), `Vistas` (pantallas). Las vistas heredan de `VistaBase`, que da el tratamiento común de errores y de los estados de carga y vacío.

### Común
- La **API del Sprint 2 no se modifica**, salvo las ampliaciones acordadas, que hace Enrique:
  - **Recuperar la contraseña** (`api/recuperar-password.md`).
  - **Mover reservas y días cerrados** (`api/mover-reserva-y-festivos.md`), porque el enunciado pide reasignar franjas y gestionar festivos.

  Cualquier otro cambio se habla antes en el grupo.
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
| 500 (u otro 5xx) | Mensaje «Ha fallado algo en el servidor. Inténtalo de nuevo.» (la app no se cierra) |
| Sin conexión / timeout / 503 | Pantalla «Se ha cortado el beat» (M-99 / E-99) con botón **Reintentar**, que llama a `GET /api/salud` |

- **Las apps nunca inventan mensajes de error** que ya da la API: muestran `detail`.
- Las validaciones sencillas se hacen también en la app antes de enviar (campo vacío, contraseñas que no coinciden), pero la última palabra la tiene la API.
- Ninguna llamada a la API se hace en el hilo principal: en Android, con `enqueue` de Retrofit; en WinForms, con `async`/`await`. La interfaz nunca se congela.

## 5. Los 4 estados de cada pantalla

El enunciado lo exige: **toda pantalla que pide datos a la API** muestra de forma explícita en qué estado está.

| Estado | Cuándo | Qué se ve |
|---|---|---|
| **Cargando** | Mientras se espera a la API | Móvil: `ProgressBar` (o el botón con su indicador). Escritorio: «Cargando…» en el área de la vista. Los botones que llaman a la API se desactivan |
| **Éxito** | Respuesta 2xx con datos | Los datos |
| **Error** | 400/404/409/500 o sin conexión | El `detail` (o M-99 / E-99 si es de red), según la sección 4 |
| **Vacío** | 2xx con una lista vacía | El mensaje propio de cada pantalla (M-08.2, M-09, E-04b, agenda sin reservas, servicios sin datos, sin días cerrados…) |

- En el móvil se representa con una clase `EstadoUi<T>` (`CARGANDO`, `EXITO`, `ERROR`, `VACIO`) que publica el `ViewModel`.
- En el escritorio, `VistaBase` tiene `MostrarCargando()`, `MostrarVacio(texto)` y `ManejarError(ex)`.

## 6. SDD: la API es la fuente de verdad

- El contrato es el **esquema OpenAPI** de la API (`specs/api/openapi.json`, exportado de `http://127.0.0.1:8000/openapi.json`) y la colección de Postman. Si una spec y el esquema no coinciden, se mira el esquema y se corrige la spec.
- Los **DTOs** de cada app (`model/` en Java, `Modelos/` en C#) se escriben a partir de ese esquema, con los mismos nombres de campo.
- **Mocks:** cada app puede funcionar sin la API con respuestas de ejemplo sacadas del esquema (archivos JSON). Se activa con `ApiConfig.USAR_MOCKS` / `ApiConfig.UsarMocks`. Sirve para hacer las pantallas antes de que exista su endpoint y para probar los estados vacío y error.
- **Refresco:** la agenda del escritorio (E-02) se recarga sola cada **10 segundos** sin perder la reserva seleccionada; «Mis sesiones» del móvil se recarga al volver a la pestaña y al deslizar hacia abajo.

## 7. Fechas y horas

- La API envía y recibe fechas en ISO sin zona horaria: `"2026-11-14T01:00:00"`, hora de Barcelona.
- **La noche cruza la medianoche**: una reserva del sábado a la 01:00 pertenece a la noche del viernes. Las apps muestran las sesiones de una noche juntas (19:00 a 04:00), como hace la API.
- Formatos en pantalla (copiados del Figma):
  - Fecha larga: `Viernes 13 de noviembre`.
  - Fecha corta (escritorio): `Vie 13/11`.
  - Franja: `01:00 – 02:00` (guion largo con espacios).
  - Precio: `25 €` (sin decimales si son `.00`).

## 8. Diseño visual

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

## 9. Git

- Repo: `github.com/urion-sertor/L808`. Nuevas carpetas: `movil/` (proyecto de Android Studio) y `escritorio/` (solución de Visual Studio). Las specs están en `specs/`.
- **Una rama por persona** (`enrique`, `adrian`, `oriol`, `pol`). A `main` solo se llega con *pull request*, y solo con código que compila y funciona.
- Commits pequeños que digan qué hacen: `T-M04: catálogo de servicios en Inicio`.
- Cada uno toca **solo los archivos de sus tareas**. Los archivos comunes (`ApiClient`, `SesionManager`, temas, `FormPrincipal`) los crea quien hace la tarea base y los demás no los cambian sin avisar.
- No se suben: `build/`, `.gradle/`, `local.properties`, `bin/`, `obj/`, `.vs/`.

## 10. Fuera de alcance (no se hace)

- Pagos (se paga en el local) y chat.
- Recuperar la contraseña de los **trabajadores** (sus cuentas las gestiona el negocio). Sí se recupera la de los clientes.
- Notificaciones push.
- Cambiar el horario semanal (es fijo: lunes a sábado, 19:00 – 04:00). Sí se gestionan los días cerrados.
- Mover una reserva a otro servicio: solo se cambia la hora.
- Modo sin conexión con datos guardados: sin conexión se muestra M-99 / E-99.
