using L808.Recepcion.Api;
using L808.Recepcion.Modelos;
using L808.Recepcion.Util;

namespace L808.Recepcion.Vistas;

/// <summary>
/// E-03 · Nueva reserva (Oriol · T-E05)
/// Diálogo modal para registrar una reserva telefónica o presencial desde recepción.
/// </summary>
public class NuevaReservaForm : Form
{
    private readonly FormPrincipal? _principal;
    private DateOnly _fecha;
    private ClienteResumen? _clienteSeleccionado;
    private List<ClienteResumen> _clientesEncontrados = new();
    private DateTime? _inicioSeleccionado;
    private bool _actualizandoTextoCliente;
    private bool _cargandoServicios;
    private bool _cambiandoFecha;
    private bool _guardando;

    private readonly System.Windows.Forms.Timer _timerBusqueda = new() { Interval = 300 };

    // Banner de error general (409 estudio lleno, etc.)
    private readonly Label lblErrorGeneral = new()
    {
        AutoSize = false,
        Font = Tema.Negrita(9.5f),
        ForeColor = Tema.Rojo,
        BackColor = Tema.RojoFondo,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(10, 4, 10, 4),
        Visible = false,
    };

    // Izquierda: formulario
    private readonly RadioButton rbTelefono = new()
    {
        Text = "Teléfono",
        Appearance = Appearance.Button,
        FlatStyle = FlatStyle.Flat,
        TextAlign = ContentAlignment.MiddleCenter,
        Checked = true,
        Cursor = Cursors.Hand,
    };
    private readonly RadioButton rbPresencial = new()
    {
        Text = "Presencial",
        Appearance = Appearance.Button,
        FlatStyle = FlatStyle.Flat,
        TextAlign = ContentAlignment.MiddleCenter,
        Cursor = Cursors.Hand,
    };

    private readonly TextBox txtCliente = Tema.Campo();
    private readonly Label lblClienteSeleccionado = new()
    {
        AutoSize = true,
        Font = Tema.Negrita(9f),
        ForeColor = Tema.Verde,
    };
    private readonly Label errCliente = Tema.TextoError();
    private readonly ListBox lstClientes = new()
    {
        Font = Tema.Texto(9.5f),
        BorderStyle = BorderStyle.FixedSingle,
        Visible = false,
        IntegralHeight = false,
    };

    private readonly ComboBox cmbServicio = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Font = Tema.Texto(10.5f),
    };
    private readonly Label errServicio = Tema.TextoError();

    private readonly SelectorFecha dtpFecha = new()
    {
        Format = DateTimePickerFormat.Short,
        Font = Tema.Texto(10.5f),
        Width = 140,
    };

    private readonly Label lblEstadoHoras = new()
    {
        AutoSize = false,
        Font = Tema.Texto(9.5f),
        ForeColor = Tema.TextoSecundario,
        TextAlign = ContentAlignment.MiddleCenter,
        Dock = DockStyle.Fill,
        Visible = false,
    };
    private readonly FlowLayoutPanel panelHoras = new()
    {
        AutoScroll = true,
        BackColor = Tema.Tarjeta,
        Padding = new Padding(8),
    };
    private readonly Label errHora = Tema.TextoError();

    private readonly Button btnCancelar = Tema.BotonSecundario("Cancelar");
    private readonly Button btnGuardar = Tema.BotonPrincipal("Guardar reserva");

    // Derecha: panel "Ocupado ese día"
    private readonly Panel panelOcupado = new()
    {
        BackColor = Tema.Tarjeta,
    };
    private readonly Label lblOcupadoTitulo = new()
    {
        Text = "Ocupado ese día",
        Font = Tema.Negrita(11f),
        ForeColor = Tema.TextoClaro,
        AutoSize = true,
        Location = new Point(16, 16),
    };
    private readonly Label lblOcupadoSubtitulo = new()
    {
        Font = Tema.Texto(9f),
        ForeColor = Tema.TextoSecundario,
        AutoSize = true,
        Location = new Point(16, 40),
    };
    private readonly Panel panelListaOcupado = new()
    {
        AutoScroll = true,
        BackColor = Color.Transparent,
        Location = new Point(16, 70),
    };

    public AgendaReserva? ReservaCreada { get; private set; }

    public NuevaReservaForm(DateOnly fechaInicial, FormPrincipal? principal = null)
    {
        _fecha = fechaInicial;
        _principal = principal;

        Text = "Nueva reserva";
        ClientSize = new Size(920, 640);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Tema.Fondo;
        ForeColor = Tema.TextoClaro;
        Font = Tema.Texto();
        Tema.BarraTituloOscura(this);
        CancelButton = btnCancelar;

        ConstruirFormulario();
        ConstruirPanelOcupado();

        _timerBusqueda.Tick += async (_, _) =>
        {
            _timerBusqueda.Stop();
            await BuscarClientesAsync();
        };

        Shown += async (_, _) => await InicializarAsync();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timerBusqueda.Stop();
            _timerBusqueda.Dispose();
        }
        base.Dispose(disposing);
    }

    // ------------------------------------------------------------------ diseño

    private void ConstruirFormulario()
    {
        const int x = 30, ancho = 540;
        var y = 24;

        var lblTitulo = new Label
        {
            Text = "Nueva reserva",
            Font = Tema.Titulo(18f),
            ForeColor = Tema.TextoClaro,
            AutoSize = true,
            Location = new Point(x, y),
        };
        Controls.Add(lblTitulo);
        y += 42;

        lblErrorGeneral.SetBounds(x, y, ancho, 42);
        Controls.Add(lblErrorGeneral);
        y += 50;

        // Origen
        var lblOrigen = Tema.Etiqueta("Origen");
        lblOrigen.Location = new Point(x, y);
        ConfigurarRadioOrigen(rbTelefono, x, y + 22);
        ConfigurarRadioOrigen(rbPresencial, x + 130, y + 22);
        Controls.AddRange(new Control[] { lblOrigen, rbTelefono, rbPresencial });
        y += 70;

        // Cliente
        var lblCliente = Tema.Etiqueta("Cliente (nombre o teléfono)");
        lblCliente.Location = new Point(x, y);
        txtCliente.SetBounds(x, y + 22, ancho, 30);
        txtCliente.PlaceholderText = "Escribe al menos 3 letras o un teléfono…";
        txtCliente.TextChanged += (_, _) => AlCambiarTextoCliente();

        lblClienteSeleccionado.Location = new Point(x, y + 56);
        errCliente.SetBounds(x, y + 56, ancho, 22);

        lstClientes.SetBounds(x, y + 54, ancho, 130);
        Tema.AplicarLista(lstClientes);
        lstClientes.Click += (_, _) => ElegirClienteDeLista();
        lstClientes.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                ElegirClienteDeLista();
                e.Handled = true;
            }
        };

        Controls.AddRange(new Control[]
        {
            lblCliente, txtCliente, lblClienteSeleccionado, errCliente, lstClientes,
        });
        y += 88;

        // Servicio
        var lblServicio = Tema.Etiqueta("Servicio");
        lblServicio.Location = new Point(x, y);
        cmbServicio.SetBounds(x, y + 22, ancho, 30);
        Tema.AplicarCombo(cmbServicio);
        cmbServicio.SelectedIndexChanged += async (_, _) =>
        {
            if (_cargandoServicios) return;
            errServicio.Text = "";
            await CargarDisponibilidadAsync();
        };
        errServicio.SetBounds(x, y + 54, ancho, 20);
        Controls.AddRange(new Control[] { lblServicio, cmbServicio, errServicio });
        y += 80;

        // Fecha y hora
        var lblFecha = Tema.Etiqueta("Noche");
        lblFecha.Location = new Point(x, y);
        dtpFecha.Location = new Point(x, y + 22);
        _cambiandoFecha = true;
        dtpFecha.Value = _fecha.ToDateTime(TimeOnly.MinValue);
        _cambiandoFecha = false;
        dtpFecha.ValueChanged += async (_, _) =>
        {
            if (_cambiandoFecha) return;
            _fecha = DateOnly.FromDateTime(dtpFecha.Value);
            await CargarDatosDelDiaAsync();
        };
        Controls.AddRange(new Control[] { lblFecha, dtpFecha });
        y += 62;

        var lblHora = Tema.Etiqueta("Hora de inicio");
        lblHora.Location = new Point(x, y);
        panelHoras.SetBounds(x, y + 22, ancho, 136);
        Tema.Bordear(panelHoras);
        Tema.BarrasOscuras(panelHoras);
        panelHoras.Controls.Add(lblEstadoHoras);
        errHora.SetBounds(x, y + 160, ancho, 20);
        Controls.AddRange(new Control[] { lblHora, panelHoras, errHora });
        y += 186;

        // Botones
        btnCancelar.SetBounds(x, y, 130, 40);
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        btnGuardar.SetBounds(x + ancho - 190, y, 190, 40);
        btnGuardar.Click += async (_, _) => await GuardarAsync();

        Controls.AddRange(new Control[] { btnCancelar, btnGuardar });

        // El desplegable de coincidencias queda por encima de los demás controles
        lstClientes.BringToFront();
    }

    private void ConfigurarRadioOrigen(RadioButton rb, int x, int y)
    {
        rb.Size = new Size(120, 34);
        rb.Location = new Point(x, y);
        Tema.AplicarOpcion(rb);   // oscuro / verde con texto negro al marcarlo
    }

    private void ConstruirPanelOcupado()
    {
        panelOcupado.SetBounds(600, 24, 290, 586);
        Tema.Bordear(panelOcupado);
        Tema.BarrasOscuras(panelListaOcupado);
        panelListaOcupado.Size = new Size(258, 500);
        lblOcupadoSubtitulo.Text = Formatos.FechaLarga(_fecha);

        panelOcupado.Controls.AddRange(new Control[]
        {
            lblOcupadoTitulo, lblOcupadoSubtitulo, panelListaOcupado,
        });
        Controls.Add(panelOcupado);
    }

    // ------------------------------------------------------------------ carga inicial y datos

    private async Task InicializarAsync()
    {
        await Task.WhenAll(CargarServiciosAsync(), CargarOcupadoAsync());
        await CargarDisponibilidadAsync();
    }

    private async Task CargarServiciosAsync()
    {
        _cargandoServicios = true;
        try
        {
            var servicios = await ApiClient.Instancia.ServiciosActivosAsync();
            cmbServicio.Items.Clear();
            foreach (var s in servicios)
                cmbServicio.Items.Add(new ServicioItem(s));

            if (cmbServicio.Items.Count > 0)
                cmbServicio.SelectedIndex = 0;
            else
                errServicio.Text = "No hay servicios activos disponibles.";
        }
        catch (Exception ex)
        {
            ManejarErrorModal(ex, errServicio);
        }
        finally
        {
            _cargandoServicios = false;
        }
    }

    private async Task CargarDatosDelDiaAsync()
    {
        lblOcupadoSubtitulo.Text = Formatos.FechaLarga(_fecha);
        await Task.WhenAll(CargarDisponibilidadAsync(), CargarOcupadoAsync());
    }

    private async Task CargarDisponibilidadAsync()
    {
        _inicioSeleccionado = null;
        errHora.Text = "";

        if (cmbServicio.SelectedItem is not ServicioItem item)
        {
            LimpiarHoras("Selecciona un servicio.");
            return;
        }

        LimpiarHoras("Cargando horas libres…");
        try
        {
            var disp = await ApiClient.Instancia.DisponibilidadAsync(_fecha, item.Servicio.IdServicio);
            if (disp.Cerrado)
            {
                var motivo = string.IsNullOrWhiteSpace(disp.Motivo) ? "día festivo" : disp.Motivo;
                LimpiarHoras($"Ese día el estudio está cerrado: {motivo}.");
                return;
            }

            PintarHoras(disp.Franjas);
        }
        catch (ApiException ex) when (!ex.EsSesionCaducada && (int)ex.StatusCode < 500)
        {
            LimpiarHoras(ex.Detail);
        }
        catch (Exception ex)
        {
            ManejarErrorModal(ex, errHora);
        }
    }

    private async Task CargarOcupadoAsync()
    {
        PintarMensajeOcupado("Cargando agenda del día…");
        try
        {
            var agenda = await ApiClient.Instancia.AgendaAsync(_fecha);
            if (agenda.Cerrado)
            {
                var motivo = string.IsNullOrWhiteSpace(agenda.Motivo) ? "día festivo" : agenda.Motivo;
                PintarMensajeOcupado($"Estudio cerrado: {motivo}.");
                return;
            }

            PintarListaOcupado(agenda.Reservas);
        }
        catch (ApiException ex) when (!ex.EsSesionCaducada && (int)ex.StatusCode < 500)
        {
            PintarMensajeOcupado(_fecha.DayOfWeek == DayOfWeek.Sunday
                ? "El estudio no abre los domingos."
                : ex.Detail);
        }
        catch (Exception ex)
        {
            ManejarErrorModal(ex, null);
        }
    }

    private void PintarMensajeOcupado(string texto)
    {
        panelListaOcupado.SuspendLayout();
        panelListaOcupado.Controls.Clear();
        panelListaOcupado.Controls.Add(new Label
        {
            Text = texto,
            Font = Tema.Texto(9.5f),
            ForeColor = Tema.TextoSecundario,
            Location = new Point(0, 4),
            Size = new Size(240, 48),
        });
        panelListaOcupado.ResumeLayout();
    }

    private void PintarListaOcupado(List<AgendaReserva> reservas)
    {
        if (reservas.Count == 0)
        {
            PintarMensajeOcupado("No hay franjas ocupadas esta noche.");
            return;
        }

        panelListaOcupado.SuspendLayout();
        panelListaOcupado.Controls.Clear();

        var y = 0;
        foreach (var r in reservas)
        {
            var tarjeta = new Panel
            {
                Location = new Point(0, y),
                Size = new Size(242, 46),
                BackColor = Tema.FondoCampo,
            };
            Tema.Bordear(tarjeta);
            var lbl = new Label
            {
                Text = $"{Formatos.Franja(r.Inicio, r.Fin)} · {Formatos.Origen(r.Origen)} · {r.Cliente.NombreArtistico}",
                Font = Tema.Texto(9f),
                ForeColor = Tema.TextoClaro,
                Location = new Point(8, 6),
                Size = new Size(224, 34),
            };
            tarjeta.Controls.Add(lbl);
            panelListaOcupado.Controls.Add(tarjeta);
            y += 52;
        }

        panelListaOcupado.ResumeLayout();
    }

    // ------------------------------------------------------------------ horas

    private void LimpiarHoras(string? mensaje = null)
    {
        panelHoras.SuspendLayout();
        var botones = panelHoras.Controls.Cast<Control>().Where(c => c != lblEstadoHoras).ToList();
        foreach (var b in botones)
        {
            panelHoras.Controls.Remove(b);
            b.Dispose();
        }

        if (!string.IsNullOrEmpty(mensaje))
        {
            lblEstadoHoras.Text = mensaje;
            lblEstadoHoras.Size = new Size(Math.Max(200, panelHoras.ClientSize.Width - 16), Math.Max(48, panelHoras.ClientSize.Height - 16));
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
        LimpiarHoras();
        if (franjas.Count == 0 || franjas.All(f => !f.Libre))
        {
            LimpiarHoras("No quedan horas libres para ese servicio.");
            return;
        }

        panelHoras.SuspendLayout();
        foreach (var f in franjas)
        {
            var b = new Button
            {
                Text = Formatos.Hora(f.Inicio),
                Size = new Size(74, 34),
                Margin = new Padding(3),
                Font = Tema.Negrita(9f),
                Tag = f.Inicio,
                Enabled = f.Libre,
                Cursor = f.Libre ? Cursors.Hand : Cursors.Default,
            };
            Tema.PrepararFranja(b);
            b.Click += (_, _) => SeleccionarHora(f.Inicio);
            panelHoras.Controls.Add(b);
        }
        panelHoras.ResumeLayout();
    }

    private void SeleccionarHora(DateTime inicio)
    {
        _inicioSeleccionado = inicio;
        errHora.Text = "";

        foreach (var b in panelHoras.Controls.OfType<Button>())
        {
            var esActual = b.Tag is DateTime dt && dt == inicio;
            Tema.MarcarFranja(b, esActual);
        }
    }

    // ------------------------------------------------------------------ buscador de clientes (CA2)

    private void AlCambiarTextoCliente()
    {
        if (_actualizandoTextoCliente) return;

        _clienteSeleccionado = null;
        lblClienteSeleccionado.Text = "";
        errCliente.Text = "";
        txtCliente.BackColor = Tema.FondoCampo;

        var texto = txtCliente.Text.Trim();
        if (texto.Length < 3)
        {
            _timerBusqueda.Stop();
            lstClientes.Visible = false;
            return;
        }

        _timerBusqueda.Stop();
        _timerBusqueda.Start();
    }

    private async Task BuscarClientesAsync()
    {
        var consulta = txtCliente.Text.Trim();
        if (consulta.Length < 3) return;

        try
        {
            var lista = await ApiClient.Instancia.BuscarClientesAsync(consulta);
            // Si mientras llegaba la respuesta el usuario cambió el texto o ya eligió uno, ignorar
            if (txtCliente.Text.Trim() != consulta || _clienteSeleccionado is not null) return;

            _clientesEncontrados = lista;
            lstClientes.Items.Clear();

            if (lista.Count == 0)
            {
                lstClientes.Visible = false;
                return;
            }

            foreach (var c in lista)
                lstClientes.Items.Add($"{c.NombreArtistico} · {Formatos.Telefono(c.Telefono)}");

            lstClientes.Visible = true;
            lstClientes.BringToFront();
        }
        catch (Exception ex)
        {
            lstClientes.Visible = false;
            ManejarErrorModal(ex, errCliente);
        }
    }

    private void ElegirClienteDeLista()
    {
        var idx = lstClientes.SelectedIndex;
        if (idx < 0 || idx >= _clientesEncontrados.Count) return;

        var cliente = _clientesEncontrados[idx];
        _clienteSeleccionado = cliente;

        _actualizandoTextoCliente = true;
        txtCliente.Text = $"{cliente.NombreArtistico} ({Formatos.Telefono(cliente.Telefono)})";
        _actualizandoTextoCliente = false;

        lstClientes.Visible = false;
        errCliente.Text = "";
        txtCliente.BackColor = Tema.FondoCampo;
        lblClienteSeleccionado.Text = $"Cliente seleccionado: {cliente.NombreArtistico} · {Formatos.Telefono(cliente.Telefono)}";
    }

    // ------------------------------------------------------------------ guardar

    private async Task GuardarAsync()
    {
        if (_guardando) return;
        LimpiarErrores();

        int? idCliente = null;
        string? telefono = null;

        if (_clienteSeleccionado is not null)
        {
            idCliente = _clienteSeleccionado.IdCliente;
        }
        else
        {
            // CA11: sin elegir de la lista, solo se acepta un teléfono de 9 dígitos (sin contar espacios)
            var texto = txtCliente.Text.Trim();
            var soloDigitos = texto.Replace(" ", "");
            if (soloDigitos.Length == 9 && soloDigitos.All(char.IsAsciiDigit))
            {
                telefono = texto;
            }
            else
            {
                txtCliente.BackColor = Tema.RojoFondo;
                errCliente.Text = "Elige un cliente de la lista o escribe su teléfono.";
                txtCliente.Focus();
                return;
            }
        }

        if (cmbServicio.SelectedItem is not ServicioItem servicioItem)
        {
            errServicio.Text = "Elige un servicio.";
            return;
        }

        if (_inicioSeleccionado is null)
        {
            errHora.Text = "Elige una hora de inicio.";
            return;
        }

        var peticion = new NuevaReserva
        {
            IdServicio = servicioItem.Servicio.IdServicio,
            Inicio = DateTime.SpecifyKind(_inicioSeleccionado.Value, DateTimeKind.Unspecified),
            Origen = rbPresencial.Checked ? "PRESENCIAL" : "TELEFONO",
            IdCliente = idCliente,
            Telefono = telefono,
        };

        _guardando = true;
        EstadoOcupado(true);

        try
        {
            ReservaCreada = await ApiClient.Instancia.CrearReservaAsync(peticion);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            // CA8: 404 bajo el campo Cliente
            txtCliente.BackColor = Tema.RojoFondo;
            errCliente.Text = ex.Detail;
            txtCliente.Focus();
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            // CA9: 409 destacado en rojo y recargar horas libres
            lblErrorGeneral.Text = ex.Detail;
            lblErrorGeneral.Visible = true;
            await CargarDatosDelDiaAsync();
        }
        catch (ApiException ex) when (!ex.EsSesionCaducada)
        {
            lblErrorGeneral.Text = (int)ex.StatusCode >= 500
                ? "Ha fallado algo en el servidor. Inténtalo de nuevo."
                : ex.Detail;
            lblErrorGeneral.Visible = true;
        }
        catch (Exception ex)
        {
            ManejarErrorModal(ex, lblErrorGeneral);
        }
        finally
        {
            _guardando = false;
            if (!IsDisposed) EstadoOcupado(false);
        }
    }

    private void LimpiarErrores()
    {
        lblErrorGeneral.Visible = false;
        lblErrorGeneral.Text = "";
        errCliente.Text = "";
        errServicio.Text = "";
        errHora.Text = "";
        txtCliente.BackColor = Tema.FondoCampo;
    }

    private void EstadoOcupado(bool ocupado)
    {
        btnGuardar.Enabled = !ocupado;
        btnCancelar.Enabled = !ocupado;
        cmbServicio.Enabled = !ocupado;
        dtpFecha.Enabled = !ocupado;
        UseWaitCursor = ocupado;
    }

    private void ManejarErrorModal(Exception ex, Label? destino)
    {
        if (ex is SinConexionException)
        {
            Close();
            _principal?.MostrarSinConexion();
            return;
        }
        if (ex is ApiException api && api.EsSesionCaducada)
        {
            Close();
            _principal?.SesionCaducada(api.Detail);
            return;
        }

        var mensaje = ex is ApiException a
            ? ((int)a.StatusCode >= 500 ? "Ha fallado algo en el servidor. Inténtalo de nuevo." : a.Detail)
            : "Error inesperado: " + ex.Message;

        if (destino is not null)
        {
            destino.ForeColor = Tema.Rojo;
            destino.Text = mensaje;
            destino.Visible = true;
        }
        else
        {
            MessageBox.Show(mensaje, "L808", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private sealed class ServicioItem
    {
        public Servicio Servicio { get; }
        public ServicioItem(Servicio servicio) => Servicio = servicio;
        public override string ToString() =>
            $"{Servicio.Nombre} ({Formatos.Duracion(Servicio.DuracionMin)} · {Formatos.Precio(Servicio.Precio)})";
    }
}
