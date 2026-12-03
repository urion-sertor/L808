# L808 · App de escritorio (Recepción)

C# · .NET 8 · Windows Forms. Specs: `specs/escritorio/spec.md` y `specs/plan.md` (sección 3).

## Abrir y arrancar
1. Arranca XAMPP (MySQL) y la API: `cd api` → activar venv → `uvicorn app.main:app --reload`.
2. Abre `escritorio/L808.Recepcion.sln` con Visual Studio 2022.
3. Pulsa ▶ (F5). Usuario de prueba: `dani.recepcion` / `recepcion808`.

## Estructura
| Carpeta / archivo | Qué es | Quién |
|---|---|---|
| `Api/ApiClient.cs` | Todas las llamadas a la API (`ApiClient.Instancia.XxxAsync()`) | Enrique |
| `Api/ApiException.cs` | `ApiException` (error de la API con `Detail` y `Errores`) y `SinConexionException` | Enrique |
| `Modelos/Modelos.cs` | Clases que reflejan los JSON | Enrique |
| `Sesion/SesionManager.cs` | Token y «Mantener la sesión» (`%AppData%\L808\sesion.json`) | Enrique |
| `Util/Formatos.cs` | Fechas, horas, precios y duraciones como en el Figma | Enrique |
| `Util/Tema.cs` | Colores, fuentes y botones con el estilo L808 | Enrique |
| `FormLogin.cs` | E-01 | Enrique |
| `FormPrincipal.cs` | Barra lateral + área de contenido | Enrique |
| `Vistas/VistaBase.cs` | Clase base de todas las vistas (`CargarAsync`, `ManejarError`) | Enrique |
| `Vistas/SinConexionView.cs` | E-99 | Enrique |
| `Vistas/ServiciosView.cs` | E-05 Servicios | Enrique |
| `Vistas/ServicioForm.cs` | E-06 Crear servicio y E-06b Editar servicio | Enrique |
| `Vistas/PendienteView.cs` | Hueco temporal hasta que cada vista esté hecha | — |

## Cómo se hace una vista nueva (Oriol: AgendaView, BuscarReservasView)
1. Crea `Vistas/AgendaView.cs` con `public class AgendaView : VistaBase`.
2. Sobrescribe `CargarAsync()` y pide los datos con `ApiClient.Instancia`.
3. En el `catch`, llama a `ManejarError(ex, lblError)`: ya trata el 401 (vuelve al login),
   la falta de conexión (E-99) y muestra el `detail` del resto de errores.
4. En `FormPrincipal.CrearVista()` cambia la línea de `PendienteView` por `new AgendaView()`.

Fechas, precios y colores: usa siempre `Formatos` y `Tema`, nunca valores sueltos.
