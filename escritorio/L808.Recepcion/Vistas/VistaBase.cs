using L808.Recepcion.Api;

namespace L808.Recepcion.Vistas;

/// <summary>
/// Clase de la que heredan todas las vistas que van dentro de FormPrincipal
/// (AgendaView, BuscarReservasView, ServiciosView...).
///
/// Cómo se usa en una vista:
///
///   public class AgendaView : VistaBase
///   {
///       public override async Task CargarAsync()
///       {
///           try
///           {
///               var agenda = await ApiClient.Instancia.AgendaAsync(fecha);
///               ... pintar ...
///           }
///           catch (Exception ex)
///           {
///               ManejarError(ex, lblError);   // 401 → login · sin red → E-99 · resto → detail en lblError
///           }
///       }
///   }
/// </summary>
public class VistaBase : UserControl
{
    public VistaBase()
    {
        Dock = DockStyle.Fill;
        BackColor = Util.Tema.Fondo;
        Font = Util.Tema.Texto();
    }

    /// <summary>La ventana principal que contiene esta vista.</summary>
    protected FormPrincipal? Principal => FindForm() as FormPrincipal;

    /// <summary>
    /// FormPrincipal lo llama al mostrar la vista y al volver de E-99 con "Reintentar".
    /// Cada vista lo sobrescribe para pedir sus datos a la API.
    /// </summary>
    public virtual Task CargarAsync() => Task.CompletedTask;

    /// <summary>
    /// Trata los errores igual en todas las pantallas (constitución, "Respuestas de la API"):
    /// - Sin conexión o 503 → pantalla E-99.
    /// - 401 → se cierra la sesión y se vuelve al login.
    /// - Cualquier otro error de la API → su "detail" en la etiqueta indicada
    ///   (o en un mensaje si no se pasa etiqueta).
    /// Devuelve el ApiException por si la vista quiere marcar campos con ex.Errores.
    /// </summary>
    protected ApiException? ManejarError(Exception ex, Label? destino = null)
    {
        switch (ex)
        {
            case SinConexionException:
                Principal?.MostrarSinConexion();
                return null;

            case ApiException api when api.EsSesionCaducada:
                Principal?.SesionCaducada(api.Detail);
                return null;

            case ApiException api:
                if (destino is not null)
                {
                    destino.ForeColor = Util.Tema.Rojo;
                    destino.Text = api.Detail;
                }
                else
                {
                    MessageBox.Show(api.Detail, "L808", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return api;

            default:
                MessageBox.Show("Error inesperado: " + ex.Message, "L808", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
        }
    }
}
