# L808 · App móvil (Android)

App para los clientes del estudio: registrarse, ver el catálogo, reservar una franja, consultar y cancelar sus sesiones y gestionar su perfil. Habla **solo** con la API del proyecto (no tiene base de datos propia).

- Lenguaje: **Java** · `minSdk 26` (Android 8.0) · `targetSdk 34`
- Librerías: Retrofit 2 + Gson (API), OkHttp (token y registro de peticiones), Glide (foto del avatar), Material Components, ViewModel + LiveData (MVVM), security-crypto (token cifrado) y SwipeRefreshLayout.

## Cómo abrirla y ejecutarla

1. Arrancar **MySQL** en XAMPP y tener importado `database/l808.sql`.
2. Arrancar la **API** (desde la carpeta `api`, con el venv activado):
   ```
   uvicorn app.main:app --reload
   ```
   Comprobar que `http://127.0.0.1:8000/docs` abre.
3. En **Android Studio**: *File → Open* y elegir la carpeta `movil/` (no la raíz del repo). La primera vez descarga Gradle y las librerías.
4. Crear un emulador en *Device Manager* (por ejemplo, Pixel 7 con Android 14) y pulsar **Run ▶**.
5. Entrar con `djgroma@gmail.com` / `cabina808`.

### Dirección de la API

Está en un único sitio: `app/src/main/java/cat/l808/app/api/ApiConfig.java`.

| Desde | `BASE_URL` |
|---|---|
| Emulador | `http://10.0.2.2:8000/` (en el emulador, `127.0.0.1` es el propio móvil) |
| Móvil de verdad en la misma wifi | `http://IP_DEL_PC:8000/` y arrancar la API con `uvicorn app.main:app --host 0.0.0.0` |

### Probar sin la API (mocks)

En `ApiConfig.java`, poner `USAR_MOCKS = true`. La app responde con los JSON de `app/src/main/assets/mocks/` (copiados del esquema `specs/api/openapi.json` con los datos de `l808.sql`) y no llama a la API. **Para entregar tiene que estar en `false`.**

## Generar el APK (entregable)

En Android Studio: *Build → Build App Bundle(s) / APK(s) → Build APK(s)*. O desde la carpeta `movil/`:

```
gradlew assembleRelease
```

Para compilar desde la consola (`gradlew assembleDebug`, `gradlew assembleRelease`), Gradle tiene que saber dónde está el SDK de Android. Hay dos formas:

- Abrir antes la carpeta `movil/` **una vez** en Android Studio: crea `movil/local.properties` con la línea `sdk.dir=…` (ese archivo no se sube a Git).
- O definir la variable de entorno `ANDROID_HOME` con la ruta del SDK, que normalmente es `%LOCALAPPDATA%\Android\Sdk`. En PowerShell: `$env:ANDROID_HOME = "$env:LOCALAPPDATA\Android\Sdk"`.

Si no, Gradle falla con «SDK location not found».

El APK queda en `app/build/outputs/apk/release/app-release.apk`. Se copia a `entregables/L808.apk` (el `.gitignore` deja subir solo los APK de esa carpeta). Se firma con la clave de depuración para poder instalarlo directamente.

## Cómo está organizada (MVVM)

```
app/src/main/java/cat/l808/app/
├── App.java              Se ejecuta al abrir la app: prepara la sesión. irAlLogin()
├── api/                  ApiConfig · ApiClient (Retrofit) · L808Api (endpoints) · ApiCallback · ApiError · MockInterceptor
├── model/                Clases iguales que los JSON de la API (Cliente, Sesion, Servicio, Reserva…)
├── sesion/               SesionManager: token y cliente guardados en EncryptedSharedPreferences
├── util/                 Formatos: «Viernes 13 de noviembre», «01:00 – 02:00», «25 €», «1 h»…
└── ui/
    ├── auth/             AuthActivity · M-01 Login · M-02 Registro · M-15 Recuperar · M-16 Nueva contraseña
    ├── MainActivity      Barra inferior: Inicio · Mis sesiones · Perfil
    ├── perfil/           M-11 Perfil · M-12 Datos y avatar · M-13 Cambiar contraseña · M-14 Sobre el negocio
    └── comun/            EstadoUi · M-99 Sin conexión · Navegacion · Campos · PendienteFragment
```

Cada pantalla con datos tiene **su Fragment y su ViewModel**:

1. El Fragment le pide algo al ViewModel (por ejemplo, `viewModel.cargar()`).
2. El ViewModel publica `EstadoUi.cargando()`, llama a la API con `enqueue` (en segundo plano) y, cuando responde, publica `EstadoUi.exito(datos)`, `EstadoUi.vacio()` o `EstadoUi.error(error)`.
3. El Fragment observa ese `LiveData<EstadoUi<T>>` y pinta el estado: rueda de carga, datos, mensaje de error o mensaje de vacío.

El ejemplo más completo es `ui/perfil/PerfilViewModel` + `PerfilFragment` (M-11).

## Cómo se tratan las respuestas (`ApiCallback`)

| Respuesta | Qué hace la app |
|---|---|
| 200 / 201 | `onOk(datos)` |
| 400 con `errores` | Cada mensaje en rojo bajo su campo |
| 400 / 404 / 409 | Muestra el `detail` de la API tal cual |
| 401 con sesión | Borra el token y vuelve al login (token caducado) |
| 500 | «Ha fallado algo en el servidor. Inténtalo de nuevo.» |
| Sin red, timeout o 503 | Abre M-99 «Se ha cortado el beat»; **Reintentar** llama a `GET /api/salud` y, si responde, vuelve a la pantalla y repite la carga |

## Pantallas y endpoints

| Pantalla | Clase | Endpoint | Quién |
|---|---|---|---|
| M-01 Inicio de sesión | `LoginFragment` | `POST /api/clientes/login` | Pol |
| M-02 Registro | `RegistroFragment` | `POST /api/clientes/registro` | Pol |
| M-11 Perfil | `PerfilFragment` | `GET /api/clientes/me` | Pol |
| M-12 Datos y avatar | `DatosAvatarFragment` | `PATCH /api/clientes/me`, `PUT /api/clientes/me/avatar` | Pol |
| M-13 Cambiar contraseña | `CambiarPasswordFragment` | `PUT /api/clientes/me/password` | Pol |
| M-14 Sobre el negocio | `SobreNegocioFragment` | — (texto fijo) | Pol |
| M-15 Recuperar contraseña | `RecuperarFragment` | `POST /api/clientes/password/olvidada` | Pol |
| M-16 Nueva contraseña | `NuevaPasswordFragment` | `POST /api/clientes/password/restablecer` | Pol |
| M-99 Sin conexión | `SinConexionFragment` | `GET /api/salud` | Pol |
| M-03 a M-10 | `inicio/`, `reserva/`, `sesiones/` | Catálogo, reservas y Mis sesiones | Adrián |

## Para Adrián

- Los endpoints de catálogo y reservas ya están en `L808Api` y los modelos (`Servicio`, `Reserva`, `Disponibilidad`, `Franja`, `ReservaRequest`) en `model/`.
- En `MainActivity.crearPantalla()` hay dos `TODO`: cambiar `PendienteFragment` por `InicioFragment` y `SesionesFragment` cuando existan.
- Para abrir una pantalla encima: `Navegacion.abrir(this, new OtraPantallaFragment())`. Para volver: `Navegacion.volver(this)`.
- Errores: `if (SinConexionFragment.abrirSiHaceFalta(this, error)) return;` y si no, mostrar `error.detail`.
- Formatos de fechas, precios y duraciones: `util/Formatos`.
- Mocks para probar sin API: `mias_proximas.json`, `mias_historial.json`, `servicios.json`, `disponibilidad.json`…
