using L808.Recepcion.Api;
using L808.Recepcion.Modelos;
using L808.Recepcion.Util;

namespace L808.Recepcion.Vistas;

/// <summary>
/// E-02b · Cambiar hora (Oriol · T-E13)
/// Diálogo modal para mover una reserva confirmada a otra fecha/hora disponible.
/// </summary>
public class CambiarHoraForm : Form
{
    private readonly AgendaReserva _reserva;
    private readonly FormPrincipal? _principal;

    private DateOnly _fecha;
    private DateTime? _inicioSeleccionado;
    private bool _cambiandoFecha;
    private bool _guardando;

    private readonly DateTimePicker dtpFecha = new()
    {
        Format = DateTimePickerFormat.Short,
        Font = Tema.Texto(10.5f),
        Width = 140,
    };
    private readonly Label lblEstadoHoras = new()
    {
        AutoSize = false,
        Font = Tema.Texto(10f),
        ForeColor = Tema.Gris,
        TextAlign = ContentAlignment.MiddleCenter,
        Dock = DockStyle.Fill,
        Visible = false,
    };
    private readonly FlowLayoutPanel panelHoras = new()
    {
        AutoScroll = true,
        BackColor = Tema.Fondo,
        BorderStyle = BorderStyle.FixedSingle,
        Padding = new Padding(10),
    };
    private readonly Label lblError = new()
    {
        AutoSize = false,
        Font = Tema.Negrita(9.5f),
        ForeColor = Tema.Rojo,
        BackColor = Color.Transparent,
    };
    private readonly Button btnCancelar = Tema.BotonSecundario("Cancelar");
    private readonly Button btnGuardar = Tema.BotonPrincipal("Guardar");

    public AgendaReserva? ReservaActualizada { get; private set; }

    public CambiarHoraForm(AgendaReserva reserva, FormPrincipal? principal = null)
    {
        _reserva = reserva;
        _principal = principal;
        _fecha = Formatos.Jornada(reserva.Inicio);

        Text = "Cambiar hora";
        ClientSize = new Size(540, 480);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Tema.Blanco;
        Font = Tema.Texto();
        CancelButton = btnCancelar;

        ConstruirContenido();
        Shown += async (_, _) => await CargarDisponibilidadAsync();
    }

    private void ConstruirContenido()
    {
        const int x = 28, ancho = 484;
        var y = 24;

        var lblTitulo = new Label
        {
            Text = "Cambiar hora de la sesión",
            Font = Tema.Titulo(16f),
            ForeColor = Tema.Negro,
            AutoSize = true,
            Location = new Point(x, y),
        };
        y += 38;

        var lblResumen = new Label
        {
            Text = $"{_reserva.Servicio.Nombre} · {_reserva.Cliente.NombreArtistico} · {Formatos.Franja(_reserva.Inicio, _reserva.Fin)}",
            Font = Tema.Negrita(10f),
            ForeColor = Tema.VerdeOscuro,
            BackColor = Tema.Fondo,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 12, 0),
            Location = new Point(x, y),
            Size = new Size(ancho, 36),
        };
        y += 50;

        var lblFecha = Tema.Etiqueta("Nueva noche");
        lblFecha.Location = new Point(x, y);
        y += 24;

        dtpFecha.Location = new Point(x, y);
        _cambiandoFecha = true;
        dtpFecha.Value = _fecha.ToDateTime(TimeOnly.MinValue);
        _cambiandoFecha = false;
        dtpFecha.ValueChanged += async (_, _) =>
        {
            if (_cambiandoFecha) return;
            _fecha = DateOnly.FromDateTime(dtpFecha.Value);
            await CargarDisponibilidadAsync();
        };
        y += 40;

        var lblHoras = Tema.Etiqueta("Horas disponibles");
        lblHoras.Location = new Point(x, y);
        y += 24;

        panelHoras.SetBounds(x, y, ancho, 175);
        panelHoras.Controls.Add(lblEstadoHoras);
        y += 185;

        lblError.SetBounds(x, y, ancho, 38);
        y += 44;

        btnCancelar.SetBounds(x, y, 120, 40);
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        btnGuardar.SetBounds(x + ancho - 160, y, 160, 40);
        btnGuardar.Enabled = false;
        btnGuardar.Click += async (_, _) => await GuardarAsync();

        Controls.AddRange(new Control[]
        {
            lblTitulo, lblResumen, lblFecha, dtpFecha,
            lblHoras, panelHoras, lblError, btnCancelar, btnGuardar,
        });
    }

    private async Task CargarDisponibilidadAsync()
    {
        _inicioSeleccionado = null;
        btnGuardar.Enabled = false;
        LimpiarBotonesHoras("Cargando horas disponibles…");

        try
        {
            var disp = await ApiClient.Instancia.DisponibilidadAsync(_fecha, _reserva.Servicio.IdServicio);

            if (disp.Cerrado)
            {
                var motivo = string.IsNullOrWhiteSpace(disp.Motivo) ? "día festivo" : disp.Motivo;
                LimpiarBotonesHoras($"El estudio está cerrado ese día: {motivo}.");
                return;
            }

            PintarHoras(disp.Franjas);
        }
        catch (SinConexionException)
        {
            Close();
            _principal?.MostrarSinConexion();
        }
        catch (ApiException ex) when (ex.EsSesionCaducada)
        {
            Close();
            _principal?.SesionCaducada(ex.Detail);
        }
        catch (ApiException ex)
        {
            LimpiarBotonesHoras(ex.Detail);
        }
        catch (Exception ex)
        {
            // Cualquier otro fallo (respuesta inesperada...): se avisa sin cerrar el diálogo ni la app
            LimpiarBotonesHoras("Error inesperado: " + ex.Message);
        }
    }

    private void LimpiarBotonesHoras(string? mensajeEstado = null)
    {
        panelHoras.SuspendLayout();
        var botones = panelHoras.Controls.Cast<Control>().Where(c => c != lblEstadoHoras).ToList();
        foreach (var b in botones)
        {
            panelHoras.Controls.Remove(b);
            b.Dispose();
        }

        if (!string.IsNullOrEmpty(mensajeEstado))
        {
            lblEstadoHoras.Text = mensajeEstado;
            lblEstadoHoras.Size = new Size(Math.Max(200, panelHoras.ClientSize.Width - 24), Math.Max(60, panelHoras.ClientSize.Height - 24));
            lblEstadoHoras.Visible = true;
        }
        else
        {
            lblEstadoHoras.Visible = false;
        }

        panelHoras.ResumeLayout();
    }

    private void PintarHoras(List<Franja> franjas)
    {
        LimpiarBotonesHoras();

        if (franjas.Count == 0 || franjas.All(f => !f.Libre))
        {
            LimpiarBotonesHoras("No quedan horas libres para esa noche.");
            return;
        }

        panelHoras.SuspendLayout();
        foreach (var franja in franjas)
        {
            var boton = new Button
            {
                Text = Formatos.Hora(franja.Inicio),
                Size = new Size(76, 36),
                Margin = new Padding(4),
                FlatStyle = FlatStyle.Flat,
                Font = Tema.Negrita(9.5f),
                Tag = franja.Inicio,
                Enabled = franja.Libre,
                Cursor = franja.Libre ? Cursors.Hand : Cursors.Default,
                BackColor = franja.Libre ? Tema.Blanco : Tema.GrisClaro,
                ForeColor = franja.Libre ? Tema.Negro : Tema.Gris,
                UseVisualStyleBackColor = false,
            };
            boton.FlatAppearance.BorderColor = Tema.GrisClaro;
            boton.Click += (_, _) => SeleccionarHora(franja.Inicio);
            panelHoras.Controls.Add(boton);
        }
        panelHoras.ResumeLayout();
    }

    private void SeleccionarHora(DateTime inicio)
    {
        _inicioSeleccionado = inicio;
        lblError.Text = "";
        btnGuardar.Enabled = !_guardando;

        foreach (var boton in panelHoras.Controls.OfType<Button>())
        {
            var esActual = boton.Tag is DateTime dt && dt == inicio;
            boton.BackColor = !boton.Enabled ? Tema.GrisClaro : (esActual ? Tema.Verde : Tema.Blanco);
            boton.FlatAppearance.BorderColor = esActual ? Tema.Negro : Tema.GrisClaro;
        }
    }

    private async Task GuardarAsync()
    {
        if (_inicioSeleccionado is null || _guardando) return;

        _guardando = true;
        lblError.Text = "";
        btnGuardar.Enabled = false;
        btnCancelar.Enabled = false;
        dtpFecha.Enabled = false;
        UseWaitCursor = true;

        try
        {
            ReservaActualizada = await ApiClient.Instancia.MoverAsync(_reserva.CodigoReserva, _inicioSeleccionado.Value);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (SinConexionException)
        {
            Close();
            _principal?.MostrarSinConexion();
        }
        catch (ApiException ex) when (ex.EsSesionCaducada)
        {
            Close();
            _principal?.SesionCaducada(ex.Detail);
        }
        catch (ApiException ex)
        {
            lblError.Text = (int)ex.StatusCode >= 500
                ? "Ha fallado algo en el servidor. Inténtalo de nuevo."
                : ex.Detail;
            await CargarDisponibilidadAsync();
        }
        catch (Exception ex)
        {
            lblError.Text = "Error inesperado: " + ex.Message;
        }
        finally
        {
            _guardando = false;
            if (!IsDisposed)
            {
                btnCancelar.Enabled = true;
                dtpFecha.Enabled = true;
                btnGuardar.Enabled = _inicioSeleccionado is not null;
                UseWaitCursor = false;
            }
        }
    }
}
