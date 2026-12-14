using L808.Recepcion.Api;
using L808.Recepcion.Modelos;
using L808.Recepcion.Util;

namespace L808.Recepcion.Vistas;

/// <summary>
/// E-05 · Servicios (Enrique · T-E07)
/// CA1 Tabla con todos los servicios (también los desactivados) de GET /api/servicios/gestion:
///     Servicio (+ descripción), Duración, Precio, Visible en la app y Editar.
/// CA2 El interruptor "Visible en la app" llama a PATCH /api/servicios/{id}/visibilidad.
///     Si falla, vuelve a su posición anterior y se muestra el detail.
/// CA3 "Nuevo servicio" abre E-06; "Editar" abre E-06b.
/// </summary>
public class ServiciosView : VistaBase
{
    // Posición x de cada columna dentro de la tabla
    private const int ColServicio = 24, ColDuracion = 420, ColPrecio = 540, ColVisible = 650, ColEditar = 820;
    private const int AltoFila = 66;

    private readonly Panel tabla = new() { BackColor = Tema.Tarjeta, AutoScroll = true };
    private readonly Label lblMensaje = Tema.TextoError();
    private readonly Button btnNuevo = Tema.BotonPrincipal("Nuevo servicio");

    public ServiciosView()
    {
        Tema.Bordear(tabla);
        Tema.BarrasOscuras(tabla);
        var lblTitulo = new Label
        {
            Text = "Servicios",
            Font = Tema.Titulo(20f),
            ForeColor = Tema.TextoClaro,
            AutoSize = true,
            Location = new Point(40, 32),
        };

        btnNuevo.Size = new Size(170, 42);
        btnNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNuevo.Click += (_, _) => Principal?.PonerVista(new ServicioForm(null));   // CA3 → E-06

        lblMensaje.Location = new Point(40, 82);
        lblMensaje.Size = new Size(700, 22);

        tabla.Location = new Point(40, 110);
        tabla.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        Controls.AddRange(new Control[] { lblTitulo, btnNuevo, lblMensaje, tabla });

        // Recolocar al cambiar el tamaño de la ventana
        Resize += (_, _) =>
        {
            btnNuevo.Location = new Point(Width - btnNuevo.Width - 40, 28);
            tabla.Size = new Size(Math.Max(600, Width - 80), Math.Max(200, Height - 140));
        };
    }

    public override async Task CargarAsync()
    {
        lblMensaje.Text = "";
        btnNuevo.Enabled = false;
        tabla.Controls.Clear();
        ContenedorEstado = tabla;
        MostrarCargando();          // estado: cargando
        try
        {
            var servicios = await ApiClient.Instancia.ServiciosGestionAsync();   // CA1
            Pintar(servicios);
            btnNuevo.Enabled = true;
        }
        catch (Exception ex)
        {
            ManejarError(ex, lblMensaje);
        }
    }

    // ------------------------------------------------------------------ tabla

    private void Pintar(List<Servicio> servicios)
    {
        tabla.SuspendLayout();
        tabla.Controls.Clear();   // (también quita el "Cargando…": VistaBase lo vuelve a añadir si hace falta)

        // Cabecera
        var cabecera = new Panel { Location = new Point(0, 0), Size = new Size(940, 44), BackColor = Tema.FondoCampo };
        AñadirTexto(cabecera, "Servicio", ColServicio, 13, Tema.Negrita(9.5f), Tema.TextoSecundario);
        AñadirTexto(cabecera, "Duración", ColDuracion, 13, Tema.Negrita(9.5f), Tema.TextoSecundario);
        AñadirTexto(cabecera, "Precio", ColPrecio, 13, Tema.Negrita(9.5f), Tema.TextoSecundario);
        AñadirTexto(cabecera, "Visible en la app", ColVisible, 13, Tema.Negrita(9.5f), Tema.TextoSecundario);
        AñadirTexto(cabecera, "Editar", ColEditar, 13, Tema.Negrita(9.5f), Tema.TextoSecundario);
        tabla.Controls.Add(cabecera);

        var y = 44;
        foreach (var servicio in servicios)
        {
            tabla.Controls.Add(CrearFila(servicio, y));
            y += AltoFila;
        }

        tabla.ResumeLayout();

        if (servicios.Count == 0)
            MostrarVacio("Todavía no hay servicios. Crea el primero con «Nuevo servicio».");   // estado: vacío
        else
            OcultarEstado();                                                                   // estado: éxito
    }

    private Panel CrearFila(Servicio servicio, int y)
    {
        var fila = new Panel { Location = new Point(0, y), Size = new Size(940, AltoFila), BackColor = Tema.Tarjeta };
        fila.Paint += (_, e) =>
        {
            using var linea = new Pen(Tema.Borde);
            e.Graphics.DrawLine(linea, 0, AltoFila - 1, fila.Width, AltoFila - 1);
        };

        // Nombre en negrita y descripción debajo, en gris (como en el Figma)
        AñadirTexto(fila, servicio.Nombre, ColServicio, 12, Tema.Negrita(10.5f), Tema.TextoClaro);
        var descripcion = AñadirTexto(fila, servicio.Descripcion, ColServicio, 34, Tema.Texto(9.5f), Tema.TextoSecundario);
        descripcion.AutoSize = false;
        descripcion.AutoEllipsis = true;
        descripcion.Size = new Size(ColDuracion - ColServicio - 20, 20);

        AñadirTexto(fila, Formatos.Duracion(servicio.DuracionMin), ColDuracion, 22, Tema.Texto(10.5f), Tema.TextoClaro);
        AñadirTexto(fila, Formatos.Precio(servicio.Precio), ColPrecio, 22, Tema.Texto(10.5f), Tema.TextoClaro);

        // CA2: interruptor Activo / Desactivado
        var interruptor = new CheckBox
        {
            Appearance = Appearance.Button,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(120, 32),
            Location = new Point(ColVisible, 17),
            Font = Tema.Negrita(9.5f),
            Cursor = Cursors.Hand,
            Checked = servicio.ActivoApp,
        };
        interruptor.FlatAppearance.BorderSize = 0;
        PintarInterruptor(interruptor);
        interruptor.CheckedChanged += async (_, _) => await CambiarVisibilidadAsync(servicio, interruptor);
        fila.Controls.Add(interruptor);

        // CA3: Editar → E-06b
        var btnEditar = Tema.BotonSecundario("Editar");
        btnEditar.Size = new Size(90, 32);
        btnEditar.Location = new Point(ColEditar, 17);
        btnEditar.Click += (_, _) => Principal?.PonerVista(new ServicioForm(servicio));
        fila.Controls.Add(btnEditar);

        return fila;
    }

    private bool _revirtiendo;   // para que volver atrás el interruptor no llame otra vez a la API

    private async Task CambiarVisibilidadAsync(Servicio servicio, CheckBox interruptor)
    {
        if (_revirtiendo) return;

        var activo = interruptor.Checked;
        PintarInterruptor(interruptor);
        interruptor.Enabled = false;
        lblMensaje.Text = "";

        try
        {
            var actualizado = await ApiClient.Instancia.VisibilidadAsync(servicio.IdServicio, activo);
            servicio.ActivoApp = actualizado.ActivoApp;
        }
        catch (Exception ex)
        {
            // CA2: si falla, el interruptor vuelve a como estaba
            _revirtiendo = true;
            interruptor.Checked = !activo;
            _revirtiendo = false;
            PintarInterruptor(interruptor);
            ManejarError(ex, lblMensaje);
        }
        finally
        {
            if (!interruptor.IsDisposed) interruptor.Enabled = true;
        }
    }

    private static void PintarInterruptor(CheckBox interruptor)
    {
        interruptor.Text = interruptor.Checked ? "Activo" : "Desactivado";
        interruptor.BackColor = interruptor.Checked ? Tema.Verde : Tema.Borde;
        interruptor.ForeColor = interruptor.Checked ? Tema.TextoSobreVerde : Tema.TextoSecundario;
        interruptor.FlatAppearance.CheckedBackColor = Tema.Verde;
        interruptor.FlatAppearance.MouseOverBackColor = interruptor.BackColor;
    }

    private static Label AñadirTexto(Control padre, string texto, int x, int y, Font fuente, Color color)
    {
        var etiqueta = new Label
        {
            Text = texto,
            Font = fuente,
            ForeColor = color,
            AutoSize = true,
            Location = new Point(x, y),
            BackColor = Color.Transparent,
        };
        padre.Controls.Add(etiqueta);
        return etiqueta;
    }
}
