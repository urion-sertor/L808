# Plan técnico · Sprint 3

Cómo se construyen las dos apps: estructura de carpetas, clases comunes y qué endpoint usa cada pantalla. Los JSON exactos de cada endpoint están en la **memoria técnica del Sprint 2** (secciones 8 a 11) y en Swagger (`http://127.0.0.1:8000/docs`).

## 1. Estructura del repositorio

```
L808/
├── api/            API del Sprint 2 + ampliaciones del Sprint 3 (recuperar contraseña, mover, días cerrados)
├── database/       l808.sql (+ tablas codigos_recuperacion y dias_cerrados)
├── postman/        Colección (Sprint 2 + peticiones nuevas)
├── specs/          Este SDD (incluye specs/api/openapi.json, el esquema de la API)
├── movil/          Proyecto de Android Studio (nuevo) + README.md
├── escritorio/     Solución de Visual Studio (nuevo) + README.md
└── entregables/    APK del móvil y ejecutable del escritorio (al final)
```

---

## 2. App móvil (Android · Java)

### 2.1 Paquetes

```
movil/app/src/main/java/cat/l808/app/
├── api/
│   ├── ApiConfig.java        BASE_URL = "http://10.0.2.2:8000/"
│   ├── ApiClient.java        Crea Retrofit (Gson + interceptor del token). Singleton
│   ├── L808Api.java          Interfaz de Retrofit con TODOS los endpoints que usa el móvil
│   ├── ApiCallback.java      Callback común: 2xx → onOk, 401 → logout, red/503 → M-99, resto → onError(detail, errores)
│   ├── ApiError.java         Lee {"detail", "errores":[{campo, mensaje}]} del cuerpo de error
│   └── MockInterceptor.java  Si ApiConfig.USAR_MOCKS, responde con assets/mocks/*.json sin llamar a la API
├── model/                    Clases que reflejan los JSON (Gson): Cliente, Sesion, Servicio,
│                             Reserva, Disponibilidad, Franja, peticiones (LoginRequest…)
├── sesion/
│   └── SesionManager.java    Guarda y lee token y cliente en EncryptedSharedPreferences; logout()
├── util/
│   └── Formatos.java         Fechas ("Viernes 13 de noviembre", "13 NOV", "01:00 – 02:00"), precios y duraciones
├── ui/comun/EstadoUi.java    Estado de una pantalla: CARGANDO, EXITO(datos), ERROR(detail, errores), VACIO
└── ui/
    ├── auth/                 AuthActivity + LoginFragment (M-01) + RegistroFragment (M-02)
    │                         + RecuperarFragment (M-15) + NuevaPasswordFragment (M-16)
    ├── MainActivity.java     BottomNavigationView: Inicio · Mis sesiones · Perfil
    ├── inicio/               InicioFragment (M-03), ServicioDetalleFragment (M-04)
    ├── reserva/              ElegirHoraFragment (M-05/M-06), ReservaConfirmadaFragment (M-07)
    ├── sesiones/             SesionesFragment (M-08/M-09 con pestañas), ReservaDetalleFragment (M-10)
    ├── perfil/               PerfilFragment (M-11), DatosAvatarFragment (M-12),
    │                         CambiarPasswordFragment (M-13), SobreNegocioFragment (M-14)
    └── comun/                SinConexionFragment (M-99), EstadoUi

Cada pantalla con datos tiene su ViewModel al lado del Fragment
(InicioViewModel, ElegirHoraViewModel, SesionesViewModel, PerfilViewModel…).
assets/mocks/                 servicios.json, disponibilidad.json, mias_proximas.json… (copiados de Swagger)
```

### 2.2 Dependencias (`app/build.gradle`)

```
implementation 'com.squareup.retrofit2:retrofit:2.11.0'
implementation 'com.squareup.retrofit2:converter-gson:2.11.0'
implementation 'com.squareup.okhttp3:logging-interceptor:4.12.0'
implementation 'com.github.bumptech.glide:glide:4.16.0'
implementation 'com.google.android.material:material:1.12.0'
implementation 'androidx.lifecycle:lifecycle-viewmodel:2.8.7'
implementation 'androidx.lifecycle:lifecycle-livedata:2.8.7'
implementation 'androidx.security:security-crypto:1.1.0-alpha06'
implementation 'androidx.swiperefreshlayout:swiperefreshlayout:1.1.0'
```

`AndroidManifest.xml`: permiso `INTERNET` y `android:usesCleartextTraffic="true"`.

### 2.3 Interfaz `L808Api` (endpoints que usa el móvil)

```java
@POST("api/clientes/login")              Call<Sesion> login(@Body LoginRequest b);
@POST("api/clientes/registro")           Call<Sesion> registro(@Body RegistroRequest b);
@GET("api/clientes/me")                  Call<Cliente> perfil();
@PATCH("api/clientes/me")                Call<Cliente> editarPerfil(@Body Map<String, Object> cambios);
@Multipart @PUT("api/clientes/me/avatar") Call<Cliente> subirAvatar(@Part MultipartBody.Part foto);
@DELETE("api/clientes/me/avatar")        Call<Cliente> quitarAvatar();
@PUT("api/clientes/me/password")         Call<Mensaje> cambiarPassword(@Body PasswordRequest b);
@GET("api/servicios")                    Call<List<Servicio>> servicios();
@GET("api/servicios/{id}")               Call<Servicio> servicio(@Path("id") int id);
@GET("api/reservas/disponibilidad")      Call<Disponibilidad> disponibilidad(@Query("fecha") String fecha, @Query("id_servicio") int idServicio);
@POST("api/reservas")                    Call<Reserva> reservar(@Body ReservaRequest b);
@GET("api/reservas/mias")                Call<List<Reserva>> misReservas(@Query("tipo") String tipo);
@GET("api/reservas/{codigo}")            Call<Reserva> reserva(@Path("codigo") String codigo);
@PATCH("api/reservas/{codigo}/cancelar") Call<Reserva> cancelar(@Path("codigo") String codigo);
@GET("api/salud")                        Call<Map<String, String>> salud();
@POST("api/clientes/password/olvidada")   Call<Mensaje> olvidada(@Body EmailRequest b);
@POST("api/clientes/password/restablecer") Call<Mensaje> restablecer(@Body RestablecerRequest b);
```

En los modelos, los campos se llaman **igual que en el JSON** (`nombre_artistico`, `codigo_reserva`…) o llevan `@SerializedName`.

### 2.4 Pantalla → endpoint

| Pantalla | Fragment | Endpoints |
|---|---|---|
| M-01 | LoginFragment | `POST /api/clientes/login` |
| M-02 | RegistroFragment | `POST /api/clientes/registro` |
| M-03 | InicioFragment | `GET /api/servicios` |
| M-04 | ServicioDetalleFragment | `GET /api/servicios/{id}` |
| M-05, M-06 | ElegirHoraFragment | `GET /api/reservas/disponibilidad`, `POST /api/reservas` |
| M-07 | ReservaConfirmadaFragment | — (usa la respuesta del POST) |
| M-08, M-08.2, M-09, M-09.2 | SesionesFragment | `GET /api/reservas/mias?tipo=proximas\|historial` |
| M-10 | ReservaDetalleFragment | `GET /api/reservas/{codigo}`, `PATCH /api/reservas/{codigo}/cancelar` |
| M-11 | PerfilFragment | `GET /api/clientes/me` |
| M-12 | DatosAvatarFragment | `PATCH /api/clientes/me`, `PUT` y `DELETE /api/clientes/me/avatar` |
| M-13 | CambiarPasswordFragment | `PUT /api/clientes/me/password` |
| M-14 | SobreNegocioFragment | — (texto fijo) |
| M-99 | SinConexionFragment | `GET /api/salud` |
| M-15 | RecuperarFragment | `POST /api/clientes/password/olvidada` |
| M-16 | NuevaPasswordFragment | `POST /api/clientes/password/restablecer` |

---

## 3. App de escritorio (C# · .NET 8 · WinForms)

### 3.1 Proyecto

```
escritorio/L808.Recepcion/
├── Program.cs                Abre FormLogin (o FormPrincipal si hay sesión guardada válida)
├── Mocks/                    JSON de ejemplo sacados de Swagger (si ApiConfig.UsarMocks = true)
├── Api/
│   ├── ApiConfig.cs          BaseUrl = "http://127.0.0.1:8000"
│   ├── ApiClient.cs          HttpClient único, token, métodos async por endpoint
│   └── ApiException.cs       StatusCode + Detail + Errores (lista campo/mensaje)
├── Modelos/                  Records que reflejan los JSON: Trabajador, SesionTrabajador, Servicio,
│                             AgendaReserva, AgendaDia, ClienteResumen, Disponibilidad, Franja
├── Sesion/
│   └── SesionManager.cs      Token en memoria + "Mantener la sesión" (%AppData%\L808\sesion.json)
├── Util/
│   ├── Formatos.cs           "Viernes 13 de noviembre", "Vie 13/11", "01:00 – 02:00", "25 €", "1 h"
│   └── Tema.cs               Colores y fuentes del Figma
├── FormLogin.cs              E-01
├── FormPrincipal.cs          Barra lateral + panel donde se cargan los UserControls
└── Vistas/
    ├── AgendaView.cs         E-02 (rejilla 19:00–04:00 + panel de detalle)
    ├── NuevaReservaForm.cs   E-03 (diálogo modal)
    ├── BuscarReservasView.cs E-04 / E-04b
    ├── ServiciosView.cs      E-05
    ├── ServicioForm.cs       E-06 / E-06b (el mismo formulario en modo crear o editar)
    ├── CambiarHoraForm.cs    E-02b (diálogo)
    ├── HorarioView.cs        E-07 Horario y festivos
    ├── VistaBase.cs          Base de todas: CargarAsync, MostrarCargando, MostrarVacio, ManejarError
    └── SinConexionView.cs    E-99
```

### 3.2 `ApiClient` (métodos)

```csharp
Task<SesionTrabajador> LoginAsync(string usuario, string password);            // POST /api/trabajadores/login
Task<Trabajador> MeAsync();                                          // GET  /api/trabajadores/me
Task<AgendaDia> AgendaAsync(DateOnly fecha);                         // GET  /api/agenda?fecha=
Task<List<AgendaReserva>> BuscarAsync(string? cliente, DateOnly? desde, DateOnly? hasta, string? estado); // GET /api/agenda/buscar
Task<List<ClienteResumen>> BuscarClientesAsync(string q);            // GET  /api/agenda/clientes?q=
Task<AgendaReserva> CrearReservaAsync(NuevaReserva r);               // POST /api/agenda/reservas
Task<AgendaReserva> MarcarRealizadaAsync(string codigo);             // PATCH /api/agenda/reservas/{codigo}/realizada
Task<AgendaReserva> CancelarAsync(string codigo);                    // PATCH /api/agenda/reservas/{codigo}/cancelar
Task<Disponibilidad> DisponibilidadAsync(DateOnly fecha, int idServicio); // GET /api/reservas/disponibilidad
Task<List<Servicio>> ServiciosActivosAsync();                        // GET  /api/servicios
Task<List<Servicio>> ServiciosGestionAsync();                        // GET  /api/servicios/gestion
Task<Servicio> CrearServicioAsync(ServicioEntrada s);                // POST /api/servicios
Task<Servicio> EditarServicioAsync(int id, ServicioEntrada s);       // PUT  /api/servicios/{id}
Task<Servicio> VisibilidadAsync(int id, bool activo);                // PATCH /api/servicios/{id}/visibilidad
Task<AgendaReserva> MoverAsync(string codigo, DateTime inicio);       // PATCH /api/agenda/reservas/{codigo}/mover
Task<List<DiaCerrado>> DiasCerradosAsync(DateOnly? desde);           // GET  /api/dias-cerrados
Task<DiaCerrado> CerrarDiaAsync(DateOnly fecha, string motivo);      // POST /api/dias-cerrados
Task AbrirDiaAsync(DateOnly fecha);                                  // DELETE /api/dias-cerrados/{fecha}
Task<bool> SaludAsync();                                             // GET  /api/salud
```

- Si la respuesta no es 2xx, lanza `ApiException` con el `detail` y los `errores`.
- Si falla la conexión (`HttpRequestException`, timeout) o es 503, lanza `SinConexionException`: `FormPrincipal` la captura y muestra E-99.
- Si es 401, `FormPrincipal` cierra la sesión y vuelve a E-01.
- JSON en `snake_case`: `JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower }`.

### 3.3 Pantalla → endpoint

| Pantalla | Clase | Endpoints |
|---|---|---|
| E-01 | FormLogin | `POST /api/trabajadores/login`, `GET /api/trabajadores/me` |
| Barra lateral | FormPrincipal | `GET /api/trabajadores/me` |
| E-02 | AgendaView | `GET /api/agenda` (cada 10 s), `PATCH .../realizada`, `PATCH .../cancelar` |
| E-02b | CambiarHoraForm | `GET /api/reservas/disponibilidad`, `PATCH .../mover` |
| E-03 | NuevaReservaForm | `GET /api/agenda/clientes`, `GET /api/servicios`, `GET /api/reservas/disponibilidad`, `GET /api/agenda`, `POST /api/agenda/reservas` |
| E-04, E-04b | BuscarReservasView | `GET /api/agenda/buscar`, `PATCH .../cancelar` |
| E-05 | ServiciosView | `GET /api/servicios/gestion`, `PATCH /api/servicios/{id}/visibilidad` |
| E-06, E-06b | ServicioForm | `POST /api/servicios`, `PUT /api/servicios/{id}`, `PATCH .../visibilidad` |
| E-07 | HorarioView | `GET`, `POST` y `DELETE /api/dias-cerrados` |
| E-99 | SinConexionView | `GET /api/salud` |

---

## 4. Ampliaciones de la API (Enrique)

Mover reservas y días cerrados: todo el detalle (y los archivos que se tocan) en `specs/api/mover-reserva-y-festivos.md`.

Recuperar la contraseña: detalle en `specs/api/recuperar-password.md`. Archivos que se tocan:

| Archivo | Cambio |
| --- | --- |
| `database/l808.sql` | Tabla `codigos_recuperacion` |
| `api/app/models.py` | Clase `CodigoRecuperacion` |
| `api/app/config.py` | Variables `SMTP_*` |
| `api/app/correo.py` (nuevo) | Función `enviar_codigo(email, nombre, codigo)` con `smtplib` y modo pruebas |
| `api/app/schemas/clientes.py` | `EmailIn`, `RestablecerIn` |
| `api/app/routers/clientes.py` | Los 2 endpoints |
| `.env.example` | Variables `SMTP_*` vacías |
| `postman/` | Peticiones nuevas en «1 Clientes» |

## 5. Pruebas

- **Cada pantalla**: se comprueba con sus criterios de aceptación, con la base de datos recién importada.
- **Prueba conjunta final (E2E)**: el guion de `entrega.md`, con la API, el móvil y el escritorio funcionando a la vez. Se graba en vídeo (máx. 3 min).
- **Estados**: cada pantalla se prueba también en vacío (cuenta nueva, búsqueda sin resultados) y con mocks.

## 6. Ejecutables

- **Móvil:** Android Studio → *Build → Build APK(s)* → `entregables/L808.apk`.
- **Escritorio:** `dotnet publish escritorio/L808.Recepcion -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true` → `entregables/L808.Recepcion.exe` (funciona sin instalar .NET).
- La colección de Postman del Sprint 2 debe seguir pasando entera: así se comprueba que nadie ha roto la API.
