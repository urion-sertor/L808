using L808.Recepcion.Api;
using L808.Recepcion.Modelos;
using L808.Recepcion.Util;

namespace L808.Recepcion.Vistas;

/// <summary>
/// E-02 · Agenda del día (Oriol · T-E04)
/// Rejilla horaria de 19:00 a 04:00, panel de detalle, acciones (realizada, cancelar, cambiar hora)
/// y refresco automático cada 10 segundos sin perder la reserva seleccionada.
/// </summary>
public class AgendaView : VistaBase
{
    private const int HoraInicio = 19;
    private const int TotalHoras = 9; // 19:00 a 04:00 (9 franjas de 1 hora)
    private const int AltoHora = 58;
    private const int AnchoEjeHoras = 68;

    private DateOnly _fecha;
    private AgendaDia? _agendaActual;
    private string? _codigoSeleccionado;
    private bool _cambiandoFecha;
    private bool _cargando;
    private bool _recargarAlTerminar;

    private readonly System.Windows.Forms.Timer _timerRefresco = new() { Interval = 10_000 };

    // Cabecera
    private readonly Label lblTitulo = new()
    {
        Font = Tema.Titulo(20f),
        ForeColor = Tema.TextoClaro,
        AutoSize = true,
        Location = new Point(40, 28),
    };
    private readonly Button btnDiaAnterior = Tema.BotonSecundario("◀");
    private readonly SelectorFecha dtpFecha = new()
    {
        Format = DateTimePickerFormat.Short,
        Font = Tema.Texto(10f),
        Width = 115,
    };
    private readonly Button btnDiaSiguiente = Tema.BotonSecundario("▶");
    private readonly Button btnActualizar = Tema.BotonSecundario("Actualizar");
    private readonly Button btnNuevaReserva = Tema.BotonPrincipal("Nueva reserva");
    private readonly Label lblError = Tema.TextoError();

    // Área principal: rejilla izquierda + detalle derecha
    private readonly Panel panelPrincipal = new() { BackColor = Color.Transparent };
    private readonly Panel panelRejillaContenedor = new()
    {
        BackColor = Tema.Tarjeta,
        AutoScroll = true,
    };
    private readonly PanelDobleBuffer lienzoRejilla = new() { BackColor = Tema.Tarjeta };
    private readonly Label lblVacioRejilla = new()
    {
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleCenter,
        Font = Tema.Texto(11f),
        ForeColor = Tema.TextoSecundario,
        BackColor = Color.Transparent,
        Visible = false,
    };

    // Panel de detalle
    private readonly Panel panelDetalle = new()
    {
        BackColor = Tema.Tarjeta,
    };
    private readonly Label lblDetallePlaceholder = new()
    {
        Text = "Selecciona una reserva de la agenda para ver su detalle.",
        Font = Tema.Texto(10f),
        ForeColor = Tema.TextoSecundario,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleCenter,
        Dock = DockStyle.Fill,
    };
    private readonly Panel panelDetalleContenido = new() { Dock = DockStyle.Fill, BackColor = Tema.Tarjeta, AutoScroll = true, Visible = false };
    private readonly Label lblEstadoBadge = new()
    {
        AutoSize = false,
        Size = new Size(120, 28),
        TextAlign = ContentAlignment.MiddleCenter,
        Font = Tema.Negrita(9f),
    };
    private readonly Label lblDetalleServicio = new() { Font = Tema.Titulo(14f), ForeColor = Tema.TextoClaro, AutoSize = false };
    private readonly Label lblDetalleCliente = new() { Font = Tema.Negrita(11f), ForeColor = Tema.TextoClaro, AutoSize = true };
    private readonly Label lblDetalleTelefono = new() { Font = Tema.Texto(10f), ForeColor = Tema.TextoSecundario, AutoSize = true };
    private readonly Label lblDetalleHora = new() { Font = Tema.Negrita(10f), ForeColor = Tema.TextoClaro, AutoSize = true };
    private readonly Label lblDetalleCodigo = new() { Font = Tema.Texto(10f), ForeColor = Tema.TextoClaro, AutoSize = true };
    private readonly Label lblDetallePrecio = new() { Font = Tema.Negrita(10.5f), ForeColor = Tema.Verde, AutoSize = true };
    private readonly Label lblDetalleRegistradaPor = new() { Font = Tema.Texto(10f), ForeColor = Tema.TextoClaro, AutoSize = true };
    private readonly Label lblDetalleError = Tema.TextoError();
    private readonly Button btnCambiarHora = Tema.BotonSecundario("Cambiar hora");
    private readonly Button btnMarcarRealizada = Tema.BotonPrincipal("Marcar como realizada");
    private readonly Button btnCancelarReserva = Tema.BotonSecundario("Cancelar reserva");

    public AgendaView() : this(Formatos.Jornada(DateTime.Now)) { }

    public AgendaView(DateOnly fechaInicial)
    {
        _fecha = fechaInicial;
        ContenedorEstado = panelRejillaContenedor;
        Tema.Bordear(panelRejillaContenedor);
        Tema.Bordear(panelDetalle);
        Tema.BarrasOscuras(panelRejillaContenedor);
        Tema.BarrasOscuras(panelDetalleContenido);

        ConstruirCabecera();
        ConstruirCuerpo();
        ConstruirPanelDetalle();

        _timerRefresco.Tick += async (_, _) =>
        {
            if (!Visible || _cargando) return;
            await CargarAgendaAsync(silencioso: true);
        };

        Resize += (_, _) => Recolocar();
        VisibleChanged += (_, _) =>
        {
            if (Visible) _timerRefresco.Start();
            else _timerRefresco.Stop();
        };
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timerRefresco.Stop();
            _timerRefresco.Dispose();
        }
        base.Dispose(disposing);
    }

    // ------------------------------------------------------------------ diseño

    private void ConstruirCabecera()
    {
        lblTitulo.Text = Formatos.FechaLarga(_fecha);

        btnDiaAnterior.Size = new Size(38, 36);
        btnDiaAnterior.Click += async (_, _) => await CambiarFechaAsync(_fecha.AddDays(-1));

        dtpFecha.Value = _fecha.ToDateTime(TimeOnly.MinValue);
        dtpFecha.ValueChanged += async (_, _) =>
        {
            if (_cambiandoFecha) return;
            await CambiarFechaAsync(DateOnly.FromDateTime(dtpFecha.Value));
        };

        btnDiaSiguiente.Size = new Size(38, 36);
        btnDiaSiguiente.Click += async (_, _) => await CambiarFechaAsync(_fecha.AddDays(1));

        btnActualizar.Size = new Size(105, 36);
        btnActualizar.Click += async (_, _) => await CargarAgendaAsync(silencioso: false);

        btnNuevaReserva.Size = new Size(165, 38);
        btnNuevaReserva.Click += async (_, _) => await AbrirNuevaReservaAsync();

        lblError.Location = new Point(40, 74);
        lblError.Size = new Size(760, 22);

        Controls.AddRange(new Control[]
        {
            lblTitulo, btnDiaAnterior, dtpFecha, btnDiaSiguiente,
            btnActualizar, btnNuevaReserva, lblError,
        });
    }

    private void ConstruirCuerpo()
    {
        lienzoRejilla.Paint += PintarFondoRejilla;
        lienzoRejilla.Location = new Point(0, 0);

        lblVacioRejilla.Parent = lienzoRejilla;
        panelRejillaContenedor.Controls.Add(lienzoRejilla);

        panelPrincipal.Controls.Add(panelRejillaContenedor);
        panelPrincipal.Controls.Add(panelDetalle);
        Controls.Add(panelPrincipal);
    }

    private void ConstruirPanelDetalle()
    {
        panelDetalle.Controls.Add(lblDetallePlaceholder);
        panelDetalle.Controls.Add(panelDetalleContenido);

        const int x = 22;
        var y = 22;

        var lblSeccion = new Label
        {
            Text = "Detalle de la sesión",
            Font = Tema.Negrita(10f),
            ForeColor = Tema.TextoSecundario,
            AutoSize = true,
            Location = new Point(x, y),
        };
        y += 28;

        lblEstadoBadge.Location = new Point(x, y);
        y += 38;

        lblDetalleServicio.SetBounds(x, y, 276, 48);
        y += 54;

        y = AñadirDatoDetalle("Cliente", lblDetalleCliente, x, y);
        y = AñadirDatoDetalle("Teléfono", lblDetalleTelefono, x, y);
        y = AñadirDatoDetalle("Hora", lblDetalleHora, x, y);
        y = AñadirDatoDetalle("Código", lblDetalleCodigo, x, y);
        y = AñadirDatoDetalle("Precio", lblDetallePrecio, x, y);
        y = AñadirDatoDetalle("Registrada por", lblDetalleRegistradaPor, x, y);

        lblDetalleError.SetBounds(x, y + 2, 276, 36);
        y += 40;

        btnCambiarHora.SetBounds(x, y, 276, 38);
        btnCambiarHora.Click += async (_, _) => await AbrirCambiarHoraAsync();
        y += 46;

        btnMarcarRealizada.SetBounds(x, y, 276, 40);
        btnMarcarRealizada.Click += async (_, _) => await MarcarRealizadaAsync();
        y += 48;

        btnCancelarReserva.SetBounds(x, y, 276, 38);
        btnCancelarReserva.ForeColor = Tema.Rojo;
        btnCancelarReserva.Click += async (_, _) => await CancelarReservaAsync();

        panelDetalleContenido.Controls.AddRange(new Control[]
        {
            lblSeccion, lblEstadoBadge, lblDetalleServicio,
            lblDetalleCliente, lblDetalleTelefono, lblDetalleHora,
            lblDetalleCodigo, lblDetallePrecio, lblDetalleRegistradaPor,
            lblDetalleError, btnCambiarHora, btnMarcarRealizada, btnCancelarReserva,
        });
    }

    private int AñadirDatoDetalle(string etiqueta, Label valor, int x, int y)
    {
        var lbl = new Label
        {
            Text = etiqueta,
            Font = Tema.Negrita(8.5f),
            ForeColor = Tema.TextoSecundario,
            AutoSize = true,
            Location = new Point(x, y),
        };
        valor.Location = new Point(x, y + 16);
        panelDetalleContenido.Controls.Add(lbl);
        return y + 44;
    }

    private void Recolocar()
    {
        var derecha = Math.Max(780, Width - 40);
        btnNuevaReserva.Location = new Point(derecha - btnNuevaReserva.Width, 26);
        btnActualizar.Location = new Point(btnNuevaReserva.Left - btnActualizar.Width - 10, 27);
        btnDiaSiguiente.Location = new Point(btnActualizar.Left - btnDiaSiguiente.Width - 14, 27);
        dtpFecha.Location = new Point(btnDiaSiguiente.Left - dtpFecha.Width - 6, 31);
        btnDiaAnterior.Location = new Point(dtpFecha.Left - btnDiaAnterior.Width - 6, 27);

        panelPrincipal.SetBounds(40, 100, Math.Max(700, Width - 80), Math.Max(300, Height - 132));

        const int anchoDetalle = 320;
        const int separacion = 18;
        var anchoRejilla = Math.Max(360, panelPrincipal.Width - anchoDetalle - separacion);

        panelRejillaContenedor.SetBounds(0, 0, anchoRejilla, panelPrincipal.Height);
        panelDetalle.SetBounds(anchoRejilla + separacion, 0, anchoDetalle, panelPrincipal.Height);

        var altoLienzo = Math.Max(panelRejillaContenedor.ClientSize.Height, TotalHoras * AltoHora + 24);
        var anchoLienzo = Math.Max(340, panelRejillaContenedor.ClientSize.Width);
        lienzoRejilla.Size = new Size(anchoLienzo, altoLienzo);

        if (_agendaActual is not null)
            PintarBloques(_agendaActual);
    }

    // ------------------------------------------------------------------ carga

    public override async Task CargarAsync()
    {
        await CargarAgendaAsync(silencioso: false);
        _timerRefresco.Start();
    }

    private async Task CambiarFechaAsync(DateOnly nuevaFecha)
    {
        _fecha = nuevaFecha;
        _codigoSeleccionado = null;
        ActualizarCabeceraFecha();
        await CargarAgendaAsync(silencioso: false);
    }

    private void ActualizarCabeceraFecha()
    {
        lblTitulo.Text = Formatos.FechaLarga(_fecha);
        _cambiandoFecha = true;
        dtpFecha.Value = _fecha.ToDateTime(TimeOnly.MinValue);
        _cambiandoFecha = false;
    }

    /// <summary>
    /// Carga la agenda de _fecha. Si ya hay una carga en marcha (por ejemplo, el refresco de cada 10 s)
    /// no se lanza otra a la vez: se repite al terminar, para no quedarse con los datos de otro día.
    /// </summary>
    private async Task CargarAgendaAsync(bool silencioso)
    {
        if (_cargando)
        {
            if (!silencioso) _recargarAlTerminar = true;
            return;
        }

        do
        {
            _recargarAlTerminar = false;
            await CargarAgendaUnaVezAsync(silencioso);
            silencioso = false;
        } while (_recargarAlTerminar && !IsDisposed);
    }

    private async Task CargarAgendaUnaVezAsync(bool silencioso)
    {
        _cargando = true;
        var fechaPedida = _fecha;
        lblError.Text = "";

        if (!silencioso)
        {
            MostrarCargando();
            ControlesNavegacionActivos(false);
        }

        try
        {
            var agenda = await ApiClient.Instancia.AgendaAsync(fechaPedida);

            // Mientras se esperaba se ha cambiado de día: esta respuesta ya no vale, se pide la del día nuevo
            if (fechaPedida != _fecha)
            {
                _recargarAlTerminar = true;
                return;
            }

            _agendaActual = agenda;
            OcultarEstado();

            if (agenda.Cerrado)
            {
                LimpiarBloques();
                var motivo = string.IsNullOrWhiteSpace(agenda.Motivo) ? "día festivo" : agenda.Motivo;
                MostrarVacio($"Estudio cerrado: {motivo}");
                ActualizarDetalle(null);
            }
            else
            {
                PintarBloques(agenda);
                var seleccionada = _codigoSeleccionado is null
                    ? null
                    : agenda.Reservas.FirstOrDefault(r => r.CodigoReserva == _codigoSeleccionado);

                if (seleccionada is null)
                    _codigoSeleccionado = null;

                ActualizarDetalle(seleccionada);
            }
        }
        catch (Exception) when (fechaPedida != _fecha)
        {
            // El error era del día anterior: se ignora y se carga el día nuevo
            _recargarAlTerminar = true;
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.BadRequest && fechaPedida.DayOfWeek == DayOfWeek.Sunday)
        {
            _agendaActual = null;
            LimpiarBloques();
            MostrarVacio("El estudio no abre los domingos");
            ActualizarDetalle(null);
        }
        catch (Exception ex)
        {
            if (silencioso && ex is SinConexionException)
            {
                Principal?.MostrarSinConexion();
                return;
            }
            ManejarError(ex, lblError);
        }
        finally
        {
            _cargando = false;
            if (!IsDisposed)
                ControlesNavegacionActivos(true);
        }
    }

    private void ControlesNavegacionActivos(bool activo)
    {
        btnDiaAnterior.Enabled = activo;
        btnDiaSiguiente.Enabled = activo;
        dtpFecha.Enabled = activo;
        btnActualizar.Enabled = activo;
        btnNuevaReserva.Enabled = activo;
    }

    // ------------------------------------------------------------------ rejilla

    private void PintarFondoRejilla(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        using var lapizHora = new Pen(Tema.LineaHora, 1);   // horas en punto: la línea más visible
        using var lapizMedia = new Pen(Tema.Borde, 1);      // medias horas: más suave
        using var pincelHora = new SolidBrush(Tema.TextoSecundario);
        using var fuenteHora = Tema.Negrita(9f);

        for (var i = 0; i <= TotalHoras; i++)
        {
            var y = 12 + i * AltoHora;
            var hora = (HoraInicio + i) % 24;
            g.DrawString($"{hora:00}:00", fuenteHora, pincelHora, 14, y - 7);
            g.DrawLine(lapizHora, AnchoEjeHoras, y, lienzoRejilla.Width - 16, y);

            if (i < TotalHoras)
            {
                var yMedia = y + AltoHora / 2;
                g.DrawLine(lapizMedia, AnchoEjeHoras, yMedia, lienzoRejilla.Width - 16, yMedia);
            }
        }
    }

    private void LimpiarBloques()
    {
        lienzoRejilla.SuspendLayout();
        var bloques = lienzoRejilla.Controls.Cast<Control>().Where(c => c != lblVacioRejilla).ToList();
        foreach (var b in bloques)
        {
            lienzoRejilla.Controls.Remove(b);
            b.Dispose();
        }
        lblVacioRejilla.Visible = false;
        lienzoRejilla.ResumeLayout();
    }

    private void PintarBloques(AgendaDia agenda)
    {
        lienzoRejilla.SuspendLayout();
        var bloques = lienzoRejilla.Controls.Cast<Control>().Where(c => c != lblVacioRejilla).ToList();
        foreach (var b in bloques)
        {
            lienzoRejilla.Controls.Remove(b);
            b.Dispose();
        }

        if (agenda.Reservas.Count == 0)
        {
            lblVacioRejilla.Text = "No hay sesiones esta noche";
            lblVacioRejilla.SetBounds(AnchoEjeHoras, 12, Math.Max(200, lienzoRejilla.Width - AnchoEjeHoras - 16), TotalHoras * AltoHora);
            lblVacioRejilla.Visible = true;
            lblVacioRejilla.BringToFront();
            lienzoRejilla.ResumeLayout();
            return;
        }

        lblVacioRejilla.Visible = false;
        var apertura = _fecha.ToDateTime(new TimeOnly(HoraInicio, 0));
        var anchoBloque = Math.Max(220, lienzoRejilla.Width - AnchoEjeHoras - 24);

        foreach (var reserva in agenda.Reservas)
        {
            var minInicio = (reserva.Inicio - apertura).TotalMinutes;
            var duracion = Math.Max(30, (reserva.Fin - reserva.Inicio).TotalMinutes);

            var y = 12 + (int)Math.Round(minInicio / 60.0 * AltoHora) + 2;
            var alto = Math.Max(26, (int)Math.Round(duracion / 60.0 * AltoHora) - 4);

            var bloque = CrearBloqueReserva(reserva, AnchoEjeHoras + 6, y, anchoBloque, alto);
            lienzoRejilla.Controls.Add(bloque);
        }

        lienzoRejilla.ResumeLayout();
    }

    private Panel CrearBloqueReserva(AgendaReserva reserva, int x, int y, int ancho, int alto)
    {
        var esRealizada = reserva.Estado.Equals("REALIZADA", StringComparison.OrdinalIgnoreCase);
        var esSeleccionada = reserva.CodigoReserva == _codigoSeleccionado;

        // Reservas de la app en verde; las de teléfono o presencial en azul. Las realizadas, apagadas
        // (oscuras, con una franja del color de su origen a la izquierda).
        var esDeLaApp = reserva.Origen.Equals("APP", StringComparison.OrdinalIgnoreCase);
        var colorOrigen = esDeLaApp ? Tema.Verde : Tema.Azul;
        var fondo = esRealizada ? Tema.FondoCampo : colorOrigen;
        var acento = esRealizada ? colorOrigen : fondo;
        var borde = esSeleccionada ? Tema.TextoClaro : (esRealizada ? Tema.Borde : fondo);

        var bloque = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(ancho, alto),
            BackColor = fondo,
            Cursor = Cursors.Hand,
            Tag = reserva.CodigoReserva,
        };

        bloque.Paint += (_, e) =>
        {
            using var brochaAcento = new SolidBrush(acento);
            e.Graphics.FillRectangle(brochaAcento, 0, 0, 5, bloque.Height);

            // La seleccionada lleva un marco claro de 3 px, que se ve bien sobre el verde, el azul y el fondo oscuro
            using var lapizBorde = new Pen(borde, esSeleccionada ? 3f : 1f) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
            e.Graphics.DrawRectangle(lapizBorde, 0, 0, bloque.Width - 1, bloque.Height - 1);
        };

        var compacto = alto < 44;
        var textoCabecera = $"{Formatos.Franja(reserva.Inicio, reserva.Fin)} · {reserva.Servicio.Nombre}";
        var lblLinea1 = new Label
        {
            Text = compacto ? $"{textoCabecera} — {reserva.Cliente.NombreArtistico}" : textoCabecera,
            Font = Tema.Negrita(compacto ? 8.5f : 9.5f),
            ForeColor = esRealizada ? Tema.TextoSecundario : Tema.TextoSobreVerde,
            AutoSize = false,
            AutoEllipsis = true,
            Location = new Point(12, compacto ? 4 : 6),
            Size = new Size(ancho - 24, compacto ? 18 : 20),
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
        };
        bloque.Controls.Add(lblLinea1);

        if (!compacto)
        {
            var lblLinea2 = new Label
            {
                Text = esRealizada
                    ? $"{reserva.Cliente.NombreArtistico} · Realizada"
                    : reserva.Cliente.NombreArtistico,
                Font = Tema.Texto(9f),
                ForeColor = esRealizada ? Tema.TextoSecundario : Tema.TextoSobreColor,
                AutoSize = false,
                AutoEllipsis = true,
                Location = new Point(12, 26),
                Size = new Size(ancho - 24, 18),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
            };
            lblLinea2.Click += (_, _) => SeleccionarReserva(reserva);
            bloque.Controls.Add(lblLinea2);
        }

        bloque.Click += (_, _) => SeleccionarReserva(reserva);
        lblLinea1.Click += (_, _) => SeleccionarReserva(reserva);

        return bloque;
    }

    private void SeleccionarReserva(AgendaReserva reserva)
    {
        _codigoSeleccionado = reserva.CodigoReserva;
        if (_agendaActual is not null)
            PintarBloques(_agendaActual);
        ActualizarDetalle(reserva);
    }

    // ------------------------------------------------------------------ detalle y acciones

    private void ActualizarDetalle(AgendaReserva? reserva)
    {
        lblDetalleError.Text = "";

        if (reserva is null)
        {
            panelDetalleContenido.Visible = false;
            lblDetallePlaceholder.Visible = true;
            return;
        }

        lblDetallePlaceholder.Visible = false;
        panelDetalleContenido.Visible = true;

        var esConfirmada = reserva.Estado.Equals("CONFIRMADA", StringComparison.OrdinalIgnoreCase);

        lblEstadoBadge.Text = Formatos.Estado(reserva.Estado);
        lblEstadoBadge.BackColor = esConfirmada ? Tema.Verde : Tema.Borde;
        lblEstadoBadge.ForeColor = esConfirmada ? Tema.TextoSobreVerde : Tema.TextoSecundario;

        lblDetalleServicio.Text = reserva.Servicio.Nombre;
        lblDetalleCliente.Text = reserva.Cliente.NombreArtistico;
        lblDetalleTelefono.Text = Formatos.Telefono(reserva.Cliente.Telefono);
        lblDetalleHora.Text = $"{Formatos.FechaCorta(Formatos.Jornada(reserva.Inicio))} · {Formatos.Franja(reserva.Inicio, reserva.Fin)}";
        lblDetalleCodigo.Text = reserva.CodigoReserva;
        lblDetallePrecio.Text = Formatos.Precio(reserva.Precio);
        lblDetalleRegistradaPor.Text = reserva.RegistradaPor is not null
            ? $"{reserva.RegistradaPor.Nombre} ({Formatos.Origen(reserva.Origen)})"
            : "App";

        btnCambiarHora.Visible = esConfirmada;
        btnMarcarRealizada.Visible = esConfirmada;
        btnCancelarReserva.Visible = esConfirmada;
    }

    private async Task MarcarRealizadaAsync()
    {
        var reserva = ObtenerSeleccionada();
        if (reserva is null) return;

        lblDetalleError.Text = "";
        AccionesDetalleActivas(false);
        try
        {
            await ApiClient.Instancia.MarcarRealizadaAsync(reserva.CodigoReserva);
            await CargarAgendaAsync(silencioso: false);
        }
        catch (Exception ex)
        {
            ManejarError(ex, lblDetalleError);
        }
        finally
        {
            if (!IsDisposed) AccionesDetalleActivas(true);
        }
    }

    private async Task CancelarReservaAsync()
    {
        var reserva = ObtenerSeleccionada();
        if (reserva is null) return;

        var confirmacion = MessageBox.Show(
            $"¿Cancelar la reserva {reserva.CodigoReserva} de {reserva.Cliente.NombreArtistico} ({Formatos.Franja(reserva.Inicio, reserva.Fin)})?",
            "Cancelar reserva",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacion != DialogResult.Yes) return;

        lblDetalleError.Text = "";
        AccionesDetalleActivas(false);
        try
        {
            await ApiClient.Instancia.CancelarAsync(reserva.CodigoReserva);
            _codigoSeleccionado = null;
            await CargarAgendaAsync(silencioso: false);
        }
        catch (Exception ex)
        {
            ManejarError(ex, lblDetalleError);
        }
        finally
        {
            if (!IsDisposed) AccionesDetalleActivas(true);
        }
    }

    private async Task AbrirNuevaReservaAsync()
    {
        _timerRefresco.Stop();
        try
        {
            using var form = new NuevaReservaForm(_fecha, Principal);
            if (form.ShowDialog(FindForm()) == DialogResult.OK && form.ReservaCreada is not null)
            {
                _fecha = Formatos.Jornada(form.ReservaCreada.Inicio);
                _codigoSeleccionado = form.ReservaCreada.CodigoReserva;
                ActualizarCabeceraFecha();
                await CargarAgendaAsync(silencioso: false);
            }
        }
        finally
        {
            if (!IsDisposed && Visible) _timerRefresco.Start();
        }
    }

    private async Task AbrirCambiarHoraAsync()
    {
        var reserva = ObtenerSeleccionada();
        if (reserva is null) return;

        _timerRefresco.Stop();
        try
        {
            using var form = new CambiarHoraForm(reserva, Principal);
            if (form.ShowDialog(FindForm()) == DialogResult.OK && form.ReservaActualizada is not null)
            {
                _fecha = Formatos.Jornada(form.ReservaActualizada.Inicio);
                _codigoSeleccionado = form.ReservaActualizada.CodigoReserva;
                ActualizarCabeceraFecha();
                await CargarAgendaAsync(silencioso: false);
            }
        }
        finally
        {
            if (!IsDisposed && Visible) _timerRefresco.Start();
        }
    }

    private AgendaReserva? ObtenerSeleccionada() =>
        _codigoSeleccionado is null || _agendaActual is null
            ? null
            : _agendaActual.Reservas.FirstOrDefault(r => r.CodigoReserva == _codigoSeleccionado);

    private void AccionesDetalleActivas(bool activo)
    {
        btnCambiarHora.Enabled = activo;
        btnMarcarRealizada.Enabled = activo;
        btnCancelarReserva.Enabled = activo;
    }

    private sealed class PanelDobleBuffer : Panel
    {
        public PanelDobleBuffer() => DoubleBuffered = true;
    }
}
