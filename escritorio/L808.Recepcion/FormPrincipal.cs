using L808.Recepcion.Api;
using L808.Recepcion.Sesion;
using L808.Recepcion.Util;
using L808.Recepcion.Vistas;

namespace L808.Recepcion;

/// <summary>Las secciones del menú de la barra lateral.</summary>
public enum Seccion { Agenda, Reservas, Servicios, Horario }

/// <summary>
/// Ventana principal (Enrique · T-E01 y T-E03): barra lateral a la izquierda y,
/// a la derecha, la vista de la sección elegida.
///
/// Barra lateral:
/// CA1 Logo L808, "Recepción" y "Dani · encargado" (GET /api/trabajadores/me)
/// CA2 Agenda, Reservas, Servicios; la activa en verde
/// CA3 Cerrar sesión → borra el token y el archivo y vuelve a E-01
/// </summary>
public class FormPrincipal : Form
{
    private readonly Panel panelContenido = new() { Dock = DockStyle.Fill, BackColor = Tema.Fondo };
    private readonly Label lblTrabajador = new();
    private readonly Dictionary<Seccion, Button> botonesMenu = new();

    private Seccion _seccionActual = Seccion.Agenda;

    public FormPrincipal()
    {
        Text = "L808 · Recepción";
        MinimumSize = new Size(1100, 700);
        Size = new Size(1280, 800);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.Fondo;
        ForeColor = Tema.TextoClaro;
        Font = Tema.Texto();
        Tema.BarraTituloOscura(this);

        Controls.Add(panelContenido);        // primero el Fill...
        Controls.Add(ConstruirBarraLateral()); // ...y luego el Left, para que no se solapen

        Shown += async (_, _) => await AlAbrirAsync();
    }

    // ================================================================== qué vista va en cada sección

    /// <summary>
    /// Crea la vista de cada sección. Cuando alguien termine su pantalla,
    /// cambia aquí la línea de PendienteView por su vista.
    /// </summary>
    private static VistaBase CrearVista(Seccion seccion) => seccion switch
    {
        Seccion.Agenda => new AgendaView(),
        Seccion.Reservas => new BuscarReservasView(),
        Seccion.Servicios => new ServiciosView(),
        Seccion.Horario => new HorarioView(),
        _ => throw new ArgumentOutOfRangeException(nameof(seccion)),
    };

    // ================================================================== navegación

    /// <summary>Muestra una sección: marca el botón en verde, pone su vista y le pide los datos.</summary>
    public async void Mostrar(Seccion seccion)
    {
        _seccionActual = seccion;
        MarcarMenu(seccion);

        var vista = CrearVista(seccion);
        PonerVista(vista);
        await vista.CargarAsync();
    }

    /// <summary>
    /// Pone cualquier vista en el área principal (por ejemplo, una vista que abre otra).
    /// No cambia el botón marcado del menú.
    /// </summary>
    public void PonerVista(Control vista)
    {
        var anterior = panelContenido.Controls.Cast<Control>().ToList();
        panelContenido.Controls.Clear();
        // Se liberan un poco después: puede que el clic que ha cambiado de vista venga de un botón de la vista vieja
        if (anterior.Count > 0 && IsHandleCreated)
            BeginInvoke(() => anterior.ForEach(c => c.Dispose()));

        vista.Dock = DockStyle.Fill;
        panelContenido.Controls.Add(vista);
    }

    /// <summary>E-99: se ha perdido la conexión. La barra lateral sigue visible (CA3).</summary>
    public void MostrarSinConexion()
    {
        if (panelContenido.Controls.Count > 0 && panelContenido.Controls[0] is SinConexionView) return;
        PonerVista(new SinConexionView());
    }

    /// <summary>"Reintentar" de E-99 ha ido bien: se recarga la sección en la que estaba.</summary>
    public void VolverDeSinConexion() => Mostrar(_seccionActual);

    /// <summary>La API ha respondido 401 (token caducado a las 2 h, o no válido): se vuelve al login.</summary>
    public void SesionCaducada(string mensaje)
    {
        SesionManager.Cerrar();
        L808Context.Actual.MostrarLogin(mensaje);
    }

    // ================================================================== al abrir

    private async Task AlAbrirAsync()
    {
        PintarTrabajador();
        Mostrar(Seccion.Agenda);   // E-01 CA2: se entra en la Agenda del día

        // CA1 de la barra: se piden los datos actualizados del trabajador.
        try
        {
            var trabajador = await ApiClient.Instancia.MeAsync();
            SesionManager.ActualizarTrabajador(trabajador);
            PintarTrabajador();
        }
        catch (ApiException ex) when (ex.EsSesionCaducada)
        {
            SesionCaducada(ex.Detail);
        }
        catch (Exception)
        {
            // Si falla aquí, ya lo detectará la vista al cargar (E-99). Nos quedamos con los datos del login.
        }
    }

    private void PintarTrabajador()
    {
        var t = SesionManager.Trabajador;
        if (t is null) { lblTrabajador.Text = ""; return; }
        var nombre = t.Nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? t.Nombre;
        lblTrabajador.Text = $"{nombre} · {Formatos.Rol(t.Rol)}";   // "Dani · encargado"
    }

    // ================================================================== barra lateral

    private Panel ConstruirBarraLateral()
    {
        var barra = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = Tema.Tarjeta };
        // Línea fina a la derecha que separa la barra del contenido
        barra.Paint += (_, e) =>
        {
            using var linea = new Pen(Tema.Borde);
            e.Graphics.DrawLine(linea, barra.Width - 1, 0, barra.Width - 1, barra.Height);
        };

        var logo = Tema.Logo(52);
        logo.Location = new Point(24, 28);

        var lblRecepcion = new Label
        {
            Text = "Recepción",
            Font = Tema.Titulo(14f),
            ForeColor = Tema.TextoClaro,
            AutoSize = true,
            Location = new Point(88, 32),
        };

        lblTrabajador.Font = Tema.Texto(9.5f);
        lblTrabajador.ForeColor = Tema.TextoSecundario;
        lblTrabajador.AutoSize = true;
        lblTrabajador.Location = new Point(90, 58);

        barra.Controls.AddRange(new Control[] { logo, lblRecepcion, lblTrabajador });

        // ---- menú
        var y = 130;
        foreach (var (seccion, texto) in new[]
                 {
                     (Seccion.Agenda, "Agenda"),
                     (Seccion.Reservas, "Reservas"),
                     (Seccion.Servicios, "Servicios"),
                     (Seccion.Horario, "Horario"),
                 })
        {
            var b = BotonMenu(texto);
            b.Location = new Point(12, y);
            b.Click += (_, _) => Mostrar(seccion);
            botonesMenu[seccion] = b;
            barra.Controls.Add(b);
            y += 50;
        }

        // ---- cerrar sesión, abajo del todo
        var btnCerrar = BotonMenu("Cerrar sesión");
        btnCerrar.ForeColor = Tema.TextoSecundario;
        btnCerrar.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        btnCerrar.Click += (_, _) =>
        {
            SesionManager.Cerrar();               // CA3
            L808Context.Actual.MostrarLogin();
        };
        barra.Controls.Add(btnCerrar);
        barra.Resize += (_, _) => btnCerrar.Location = new Point(12, barra.Height - 70);

        return barra;
    }

    private static Button BotonMenu(string texto)
    {
        var b = new BotonPlano
        {
            Text = "   " + texto,
            TextAlign = ContentAlignment.MiddleLeft,
            Size = new Size(206, 42),
            FlatStyle = FlatStyle.Flat,
            BackColor = Tema.Tarjeta,
            ForeColor = Tema.TextoClaro,
            Font = Tema.Texto(11f),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Tema.FondoCampo;
        return b;
    }

    /// <summary>CA2: la sección activa en verde.</summary>
    private void MarcarMenu(Seccion activa)
    {
        foreach (var (seccion, boton) in botonesMenu)
        {
            var esActiva = seccion == activa;
            boton.BackColor = esActiva ? Tema.Verde : Tema.Tarjeta;
            boton.ForeColor = esActiva ? Tema.TextoSobreVerde : Tema.TextoClaro;
            boton.Font = esActiva ? Tema.Negrita(11f) : Tema.Texto(11f);
            boton.FlatAppearance.MouseOverBackColor = esActiva ? Tema.Verde : Tema.FondoCampo;
        }
    }
}
