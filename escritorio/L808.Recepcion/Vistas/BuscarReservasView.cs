using L808.Recepcion.Api;
using L808.Recepcion.Modelos;
using L808.Recepcion.Util;

namespace L808.Recepcion.Vistas;

/// <summary>
/// E-04 · Buscar reservas y E-04b · Búsqueda sin resultados (Oriol · T-E06)
/// </summary>
public class BuscarReservasView : VistaBase
{
    private const int ColFecha = 16, ColHora = 100, ColCliente = 220, ColServicio = 380, ColCodigo = 545, ColEstado = 620, ColAcciones = 720;
    private const int AltoFila = 54;

    private bool _buscando;

    // Filtros
    private readonly Panel panelFiltros = new() { BackColor = Tema.Tarjeta };
    private readonly TextBox txtCliente = Tema.Campo();
    private readonly SelectorFecha dtpDesde = new()
    {
        Format = DateTimePickerFormat.Short,
        ShowCheckBox = true,
        Checked = false,
        Font = Tema.Texto(9.5f),
        Width = 125,
    };
    private readonly SelectorFecha dtpHasta = new()
    {
        Format = DateTimePickerFormat.Short,
        ShowCheckBox = true,
        Checked = false,
        Font = Tema.Texto(9.5f),
        Width = 125,
    };
    private readonly ComboBox cmbEstado = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Font = Tema.Texto(9.5f),
        Width = 135,
    };
    private readonly Button btnBuscar = Tema.BotonPrincipal("Buscar");
    private readonly Label lblContador = new()
    {
        AutoSize = true,
        Font = Tema.Negrita(9.5f),
        ForeColor = Tema.TextoSecundario,
    };
    private readonly Label lblError = Tema.TextoError();

    // Resultados + estado vacío (E-04b)
    private readonly Panel panelResultados = new()
    {
        BackColor = Tema.Tarjeta,
        AutoScroll = true,
    };
    private readonly Panel panelVacioE04b = new()
    {
        Dock = DockStyle.Fill,
        BackColor = Tema.Tarjeta,
        Visible = false,
    };
    private readonly Label lblVacioTitulo = new()
    {
        Text = "No hay reservas con esos datos",
        Font = Tema.Titulo(16f),
        ForeColor = Tema.TextoClaro,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleCenter,
    };
    private readonly Label lblVacioDetalle = new()
    {
        Font = Tema.Texto(10f),
        ForeColor = Tema.TextoSecundario,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleCenter,
    };
    private readonly Button btnCrearReservaVacio = Tema.BotonPrincipal("Crear una reserva");

    public BuscarReservasView()
    {
        ContenedorEstado = panelResultados;
        Tema.Bordear(panelFiltros);
        Tema.Bordear(panelResultados);
        Tema.BarrasOscuras(panelResultados);

        ConstruirCabecera();
        ConstruirFiltros();
        ConstruirPanelVacio();

        Controls.Add(panelResultados);
        Resize += (_, _) => Recolocar();
    }

    private void ConstruirCabecera()
    {
        var lblTitulo = new Label
        {
            Text = "Buscar reservas",
            Font = Tema.Titulo(20f),
            ForeColor = Tema.TextoClaro,
            AutoSize = true,
            Location = new Point(40, 28),
        };
        Controls.Add(lblTitulo);
    }

    private void ConstruirFiltros()
    {
        var lblCliente = Tema.Etiqueta("Cliente");
        lblCliente.Location = new Point(16, 12);
        txtCliente.SetBounds(16, 34, 210, 28);
        txtCliente.PlaceholderText = "Nombre o teléfono";
        txtCliente.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await BuscarAsync();
            }
        };

        var lblDesde = Tema.Etiqueta("Desde");
        lblDesde.Location = new Point(242, 12);
        dtpDesde.Location = new Point(242, 34);

        var lblHasta = Tema.Etiqueta("Hasta");
        lblHasta.Location = new Point(382, 12);
        dtpHasta.Location = new Point(382, 34);

        var lblEstado = Tema.Etiqueta("Estado");
        lblEstado.Location = new Point(522, 12);
        cmbEstado.Items.AddRange(new object[] { "Todas", "Confirmada", "Realizada", "Cancelada" });
        cmbEstado.SelectedIndex = 0;
        cmbEstado.Location = new Point(522, 34);
        Tema.AplicarCombo(cmbEstado);

        btnBuscar.Size = new Size(125, 34);
        btnBuscar.Location = new Point(676, 30);
        btnBuscar.Click += async (_, _) => await BuscarAsync();

        panelFiltros.Controls.AddRange(new Control[]
        {
            lblCliente, txtCliente, lblDesde, dtpDesde, lblHasta, dtpHasta,
            lblEstado, cmbEstado, btnBuscar,
        });
        panelFiltros.Location = new Point(40, 76);

        lblError.Location = new Point(40, 162);
        lblError.Size = new Size(680, 22);

        lblContador.Location = new Point(40, 164);

        Controls.AddRange(new Control[] { panelFiltros, lblError, lblContador });
    }

    private void ConstruirPanelVacio()
    {
        btnCrearReservaVacio.Size = new Size(190, 42);
        btnCrearReservaVacio.Click += async (_, _) => await AbrirNuevaReservaDesdeVacioAsync();

        panelVacioE04b.Controls.AddRange(new Control[]
        {
            lblVacioTitulo, lblVacioDetalle, btnCrearReservaVacio,
        });
        panelVacioE04b.Resize += (_, _) =>
        {
            var cx = panelVacioE04b.Width / 2;
            var cy = Math.Max(40, panelVacioE04b.Height / 2 - 70);
            lblVacioTitulo.SetBounds(24, cy, Math.Max(200, panelVacioE04b.Width - 48), 36);
            lblVacioDetalle.SetBounds(24, cy + 44, Math.Max(200, panelVacioE04b.Width - 48), 44);
            btnCrearReservaVacio.Location = new Point(cx - btnCrearReservaVacio.Width / 2, cy + 98);
        };

        panelResultados.Controls.Add(panelVacioE04b);
    }

    private void Recolocar()
    {
        var ancho = Math.Max(740, Width - 80);
        panelFiltros.Size = new Size(ancho, 78);
        btnBuscar.Location = new Point(Math.Max(676, ancho - btnBuscar.Width - 16), 30);

        lblContador.Location = new Point(Width - lblContador.Width - 44, 164);
        lblError.Size = new Size(Math.Max(300, lblContador.Left - 56), 22);

        panelResultados.SetBounds(40, 192, ancho, Math.Max(200, Height - 224));
    }

    // ------------------------------------------------------------------ búsqueda

    public override Task CargarAsync() => BuscarAsync();

    private async Task BuscarAsync()
    {
        if (_buscando) return;
        _buscando = true;
        lblError.Text = "";
        btnBuscar.Enabled = false;
        panelVacioE04b.Visible = false;
        MostrarCargando();

        var cliente = string.IsNullOrWhiteSpace(txtCliente.Text) ? null : txtCliente.Text.Trim();
        DateOnly? desde = dtpDesde.Checked ? DateOnly.FromDateTime(dtpDesde.Value) : null;
        DateOnly? hasta = dtpHasta.Checked ? DateOnly.FromDateTime(dtpHasta.Value) : null;
        var estado = cmbEstado.SelectedIndex <= 0
            ? null
            : cmbEstado.SelectedItem!.ToString()!.ToUpperInvariant();

        try
        {
            var reservas = await ApiClient.Instancia.BuscarAsync(cliente, desde, hasta, estado);
            OcultarEstado();
            PintarResultados(reservas, cliente, desde, hasta, estado);
        }
        catch (Exception ex)
        {
            LimpiarFilas();
            lblContador.Text = "";
            ManejarError(ex, lblError);
        }
        finally
        {
            _buscando = false;
            if (!IsDisposed) btnBuscar.Enabled = true;
        }
    }

    // ------------------------------------------------------------------ tabla y E-04b

    private void LimpiarFilas()
    {
        panelResultados.SuspendLayout();
        // Se borran las filas, pero no el panel de E-04b ni la etiqueta "Cargando…" de VistaBase
        // (si se liberaba esa etiqueta, la siguiente búsqueda con filtros cerraba la app).
        var filas = panelResultados.Controls.Cast<Control>()
            .Where(c => c != panelVacioE04b && !EsEtiquetaEstado(c))
            .ToList();
        foreach (var f in filas)
        {
            panelResultados.Controls.Remove(f);
            f.Dispose();
        }
        panelResultados.ResumeLayout();
    }

    private void PintarResultados(
        List<AgendaReserva> reservas,
        string? cliente,
        DateOnly? desde,
        DateOnly? hasta,
        string? estado)
    {
        LimpiarFilas();

        lblContador.Text = $"{reservas.Count} resultado{(reservas.Count == 1 ? "" : "s")}";
        lblContador.Location = new Point(Width - lblContador.Width - 44, 164);

        if (reservas.Count == 0)
        {
            lblVacioDetalle.Text = ResumenFiltros(cliente, desde, hasta, estado);
            panelVacioE04b.Visible = true;
            panelVacioE04b.BringToFront();
            return;
        }

        panelVacioE04b.Visible = false;
        panelResultados.SuspendLayout();

        var anchoFila = Math.Max(830, panelResultados.ClientSize.Width);
        var cabecera = new Panel { Location = new Point(0, 0), Size = new Size(anchoFila, 40), BackColor = Tema.FondoCampo };
        AñadirTexto(cabecera, "Fecha", ColFecha, 11, Tema.Negrita(9f), Tema.TextoSecundario);
        AñadirTexto(cabecera, "Hora", ColHora, 11, Tema.Negrita(9f), Tema.TextoSecundario);
        AñadirTexto(cabecera, "Cliente", ColCliente, 11, Tema.Negrita(9f), Tema.TextoSecundario);
        AñadirTexto(cabecera, "Servicio", ColServicio, 11, Tema.Negrita(9f), Tema.TextoSecundario);
        AñadirTexto(cabecera, "Código", ColCodigo, 11, Tema.Negrita(9f), Tema.TextoSecundario);
        AñadirTexto(cabecera, "Estado", ColEstado, 11, Tema.Negrita(9f), Tema.TextoSecundario);
        AñadirTexto(cabecera, "Acciones", ColAcciones, 11, Tema.Negrita(9f), Tema.TextoSecundario);
        panelResultados.Controls.Add(cabecera);

        var y = 40;
        foreach (var r in reservas)
        {
            panelResultados.Controls.Add(CrearFila(r, y, anchoFila));
            y += AltoFila;
        }

        panelResultados.ResumeLayout();
    }

    private Panel CrearFila(AgendaReserva r, int y, int anchoFila)
    {
        var fila = new Panel { Location = new Point(0, y), Size = new Size(anchoFila, AltoFila), BackColor = Tema.Tarjeta };
        fila.Paint += (_, e) =>
        {
            using var linea = new Pen(Tema.Borde);
            e.Graphics.DrawLine(linea, 0, AltoFila - 1, fila.Width, AltoFila - 1);
        };

        var jornada = Formatos.Jornada(r.Inicio);
        AñadirTexto(fila, Formatos.FechaCorta(jornada), ColFecha, 17, Tema.Negrita(9.5f), Tema.TextoClaro);
        AñadirTexto(fila, Formatos.Franja(r.Inicio, r.Fin), ColHora, 17, Tema.Texto(9.5f), Tema.TextoClaro);

        var lblCli = AñadirTexto(fila, r.Cliente.NombreArtistico, ColCliente, 17, Tema.Negrita(9.5f), Tema.TextoClaro);
        lblCli.AutoSize = false;
        lblCli.AutoEllipsis = true;
        lblCli.Size = new Size(ColServicio - ColCliente - 14, 20);

        var lblServ = AñadirTexto(fila, r.Servicio.Nombre, ColServicio, 17, Tema.Texto(9.5f), Tema.TextoClaro);
        lblServ.AutoSize = false;
        lblServ.AutoEllipsis = true;
        lblServ.Size = new Size(ColCodigo - ColServicio - 14, 20);

        AñadirTexto(fila, CodigoCorto(r.CodigoReserva), ColCodigo, 17, Tema.Texto(9.5f), Tema.TextoSecundario);

        var colorEstado = r.Estado.ToUpperInvariant() switch
        {
            "CONFIRMADA" => Tema.Verde,
            "CANCELADA" => Tema.Rojo,
            _ => Tema.TextoSecundario,
        };
        AñadirTexto(fila, Formatos.Estado(r.Estado), ColEstado, 17, Tema.Negrita(9.5f), colorEstado);

        if (r.Estado.Equals("CONFIRMADA", StringComparison.OrdinalIgnoreCase))
        {
            var btnCancelar = Tema.BotonSecundario("Cancelar");
            btnCancelar.Size = new Size(92, 30);
            btnCancelar.Location = new Point(ColAcciones, 12);
            btnCancelar.ForeColor = Tema.Rojo;
            btnCancelar.Click += async (_, _) => await CancelarReservaAsync(r, btnCancelar);
            fila.Controls.Add(btnCancelar);
        }

        return fila;
    }

    private async Task CancelarReservaAsync(AgendaReserva r, Button boton)
    {
        var confirmacion = MessageBox.Show(
            $"¿Cancelar la reserva {CodigoCorto(r.CodigoReserva)} de {r.Cliente.NombreArtistico} ({Formatos.FechaCorta(Formatos.Jornada(r.Inicio))} · {Formatos.Franja(r.Inicio, r.Fin)})?",
            "Cancelar reserva",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacion != DialogResult.Yes) return;

        boton.Enabled = false;
        lblError.Text = "";
        try
        {
            await ApiClient.Instancia.CancelarAsync(r.CodigoReserva);
            await BuscarAsync();
        }
        catch (Exception ex)
        {
            if (!boton.IsDisposed) boton.Enabled = true;
            ManejarError(ex, lblError);
        }
    }

    private async Task AbrirNuevaReservaDesdeVacioAsync()
    {
        var fechaInicial = dtpDesde.Checked
            ? DateOnly.FromDateTime(dtpDesde.Value)
            : Formatos.Jornada(DateTime.Now);

        using var form = new NuevaReservaForm(fechaInicial, Principal);
        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            await BuscarAsync();
    }

    private static string CodigoCorto(string codigo) =>
        codigo.StartsWith("L808-", StringComparison.OrdinalIgnoreCase) ? codigo[5..] : codigo;

    private static string ResumenFiltros(string? cliente, DateOnly? desde, DateOnly? hasta, string? estado)
    {
        var partes = new List<string>();
        if (!string.IsNullOrWhiteSpace(cliente)) partes.Add($"Cliente: «{cliente}»");
        if (desde is not null) partes.Add($"Desde: {Formatos.FechaNumerica(desde.Value)}");
        if (hasta is not null) partes.Add($"Hasta: {Formatos.FechaNumerica(hasta.Value)}");
        if (!string.IsNullOrWhiteSpace(estado)) partes.Add($"Estado: {Formatos.Estado(estado)}");
        return partes.Count == 0
            ? "Todavía no hay reservas registradas."
            : string.Join(" · ", partes);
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
