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
    // Etiqueta de "Cargando…" / vacío. No es readonly: si una vista la borra sin querer
    // (por ejemplo, al limpiar las filas de una tabla), se vuelve a crear en vez de fallar.
    private Label _lblEstadoVista = CrearEtiquetaEstado();

    private static Label CrearEtiquetaEstado() => new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleCenter,
        Font = Util.Tema.Texto(11f),
        ForeColor = Util.Tema.TextoSecundario,
        BackColor = Color.Transparent,
        Visible = false,
    };

    /// <summary>
    /// true si el control es la etiqueta de estado de VistaBase. Las vistas que vacían
    /// un contenedor a mano (Controls.Remove + Dispose) deben saltársela.
    /// </summary>
    protected bool EsEtiquetaEstado(Control control) => ReferenceEquals(control, _lblEstadoVista);

    /// <summary>Contenedor donde se muestran los mensajes de estado (cargando / vacío). Por defecto, toda la vista.</summary>
    protected Control? ContenedorEstado { get; set; }

    public VistaBase()
    {
        Dock = DockStyle.Fill;
        BackColor = Util.Tema.Fondo;
        ForeColor = Util.Tema.TextoClaro;   // por defecto, texto claro en todo lo que va dentro
        Font = Util.Tema.Texto();
        DoubleBuffered = true;
    }

    /// <summary>La ventana principal que contiene esta vista.</summary>
    protected FormPrincipal? Principal => FindForm() as FormPrincipal;

    /// <summary>
    /// FormPrincipal lo llama al mostrar la vista y al volver de E-99 con "Reintentar".
    /// Cada vista lo sobrescribe para pedir sus datos a la API.
    /// </summary>
    public virtual Task CargarAsync() => Task.CompletedTask;

    /// <summary>Muestra el estado de carga en el contenedor de estado.</summary>
    protected void MostrarCargando(string texto = "Cargando…") =>
        MostrarEstado(texto, Util.Tema.TextoSecundario, Util.Tema.Texto(11f));

    /// <summary>Muestra el estado vacío cuando la lista no tiene elementos.</summary>
    protected void MostrarVacio(string texto) =>
        MostrarEstado(texto, Util.Tema.TextoSecundario, Util.Tema.Texto(10.5f));

    /// <summary>Oculta el indicador de estado (cargando / vacío).</summary>
    protected void OcultarEstado()
    {
        if (!_lblEstadoVista.IsDisposed)
            _lblEstadoVista.Visible = false;
    }

    private void MostrarEstado(string texto, Color color, Font fuente)
    {
        var padre = ContenedorEstado ?? this;
        if (_lblEstadoVista.IsDisposed)
            _lblEstadoVista = CrearEtiquetaEstado();

        if (_lblEstadoVista.Parent != padre)
        {
            _lblEstadoVista.Parent?.Controls.Remove(_lblEstadoVista);
            padre.Controls.Add(_lblEstadoVista);
        }

        _lblEstadoVista.Text = texto;
        _lblEstadoVista.ForeColor = color;
        _lblEstadoVista.Font = fuente;
        _lblEstadoVista.BackColor = padre.BackColor;
        _lblEstadoVista.Visible = true;
        _lblEstadoVista.BringToFront();
    }

    /// <summary>
    /// Trata los errores igual en todas las pantallas (constitución, "Respuestas de la API"):
    /// - Sin conexión o 503 → pantalla E-99.
    /// - 401 → se cierra la sesión y se vuelve al login.
    /// - 5xx → "Ha fallado algo en el servidor. Inténtalo de nuevo."
    /// - Cualquier otro error de la API → su "detail" en la etiqueta indicada
    ///   (o en un mensaje si no se pasa etiqueta).
    /// Devuelve el ApiException por si la vista quiere marcar campos con ex.Errores.
    /// </summary>
    protected ApiException? ManejarError(Exception ex, Label? destino = null)
    {
        OcultarEstado();
        switch (ex)
        {
            case SinConexionException:
                Principal?.MostrarSinConexion();
                return null;

            case ApiException api when api.EsSesionCaducada:
                Principal?.SesionCaducada(api.Detail);
                return null;

            case ApiException api when (int)api.StatusCode >= 500:
                const string mensajeServidor = "Ha fallado algo en el servidor. Inténtalo de nuevo.";
                if (destino is not null)
                {
                    destino.ForeColor = Util.Tema.Rojo;
                    destino.Text = mensajeServidor;
                }
                else
                {
                    MessageBox.Show(mensajeServidor, "L808", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return api;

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
