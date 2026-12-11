# L808 · App de escritorio (Recepción)

App para el personal de recepción: agenda de cada noche, reservas por teléfono o presenciales, cambiar la hora de una reserva, buscar reservas, servicios y días cerrados. Habla **solo** con la API del proyecto (no tiene base de datos propia).

- C# · **.NET 8** · **Windows Forms**
- `HttpClient` + `System.Text.Json` (JSON en `snake_case`)
- Specs: `specs/escritorio/spec.md` y `specs/plan.md` (sección 3)

## Cómo abrirla y ejecutarla

Requisitos: Windows 10/11 y **Visual Studio 2022** con la carga de trabajo «Desarrollo de escritorio de .NET».

1. Arranca **MySQL** en XAMPP e importa `database/l808.sql`.
2. Arranca la **API** desde la raíz del repo:
   ```
   .\venv\Scripts\activate
   cd api
   uvicorn app.main:app --reload
   ```
3. Abre `escritorio/L808.Recepcion.sln` con Visual Studio y pulsa **F5**.
4. Entra con `dani.recepcion` / `recepcion808`.

La dirección de la API está en un único sitio: `Api/ApiConfig.cs` (`http://127.0.0.1:8000`).

## Generar el ejecutable (.exe)

Desde la carpeta `escritorio/`, en PowerShell:

```
.\publicar.ps1
```

Deja `entregables/L808.Recepcion.exe`: un único archivo que funciona en cualquier Windows de 64 bits **sin instalar .NET** (necesita la API encendida, igual que desde Visual Studio).

## Probar sin la API (mocks)

En `Api/ApiConfig.cs`, pon `UsarMocks = true`. La app deja de llamar a la API y responde con los JSON de la carpeta `Mocks/`, que son respuestas reales copiadas de Swagger (el mismo formato que `specs/api/openapi.json`). Cualquier usuario y contraseña entran. Sirve para hacer o enseñar una pantalla sin tener la API. **Para la demo y la entrega, siempre `false`.**

| Petición | Archivo |
|---|---|
| `GET /api/agenda?fecha=…` | `Mocks/GET_agenda.json` |
| `PATCH /api/agenda/reservas/L808-A034/mover` | `Mocks/PATCH_agenda_reservas_{codigo}_mover.json` |
| `DELETE /api/dias-cerrados/2027-01-06` | `Mocks/DELETE_dias_cerrados_{fecha}.json` |

(Los códigos, ids y fechas de la ruta se sustituyen por `{codigo}`, `{id}` y `{fecha}`.)

## Arquitectura

Organizada por **capas**, que en la memoria se presenta como MVC:

| Capa | Carpeta | Qué hace |
|---|---|---|
| Modelo | `Modelos/` | DTOs: una clase por JSON de la API |
| Acceso a datos | `Api/` | `ApiClient` (todas las llamadas, asíncronas), errores y mocks |
| Vista / controlador | `FormLogin`, `FormPrincipal`, `Vistas/` | Pantallas. Cada vista hereda de `VistaBase` |
| Utilidades | `Util/`, `Sesion/` | Formatos del Figma, colores y fuentes, sesión |

**Los 4 estados** (cargando, éxito, error y vacío) los da `VistaBase`: `MostrarCargando()`, `MostrarVacio(texto)`, `OcultarEstado()` y `ManejarError(ex, etiqueta)`. Este último trata igual en todas las pantallas el 401 (vuelve al login), la falta de conexión o el 503 (E-99), el 500 («Ha fallado algo en el servidor…») y el resto (el `detail` de la API).

## Estructura

| Archivo | Pantalla | Quién |
|---|---|---|
| `Api/ApiClient.cs`, `ApiConfig.cs`, `ApiException.cs`, `Mocks.cs` | Conexión con la API y mocks | Enrique (Oriol añadió `MoverAsync`) |
| `Modelos/Modelos.cs` | DTOs | Enrique y Oriol |
| `Sesion/SesionManager.cs` | Token y «Mantener la sesión» (`%AppData%\L808\sesion.json`) | Enrique |
| `Util/Formatos.cs`, `Util/Tema.cs` | Formatos y estilo del Figma | Enrique |
| `FormLogin.cs` | E-01 Acceso del personal | Enrique |
| `FormPrincipal.cs` | Barra lateral (Agenda, Reservas, Servicios, Horario) | Enrique |
| `Vistas/VistaBase.cs` | Base de las vistas: estados y errores | Enrique y Oriol |
| `Vistas/AgendaView.cs` | E-02 Agenda del día (refresco cada 10 s) | Oriol |
| `Vistas/CambiarHoraForm.cs` | E-02b Cambiar hora | Oriol |
| `Vistas/NuevaReservaForm.cs` | E-03 Nueva reserva | Oriol |
| `Vistas/BuscarReservasView.cs` | E-04 / E-04b Buscar reservas | Oriol |
| `Vistas/ServiciosView.cs` | E-05 Servicios | Enrique |
| `Vistas/ServicioForm.cs` | E-06 / E-06b Crear y editar servicio | Enrique |
| `Vistas/HorarioView.cs` | E-07 Horario y festivos | Enrique |
| `Vistas/SinConexionView.cs` | E-99 Sin conexión | Enrique |

Fechas, precios y colores: siempre con `Formatos` y `Tema`, nunca valores sueltos.
