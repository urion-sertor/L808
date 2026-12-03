using System.Globalization;
using L808.Recepcion.Api;
using L808.Recepcion.Modelos;
using L808.Recepcion.Util;

namespace L808.Recepcion.Vistas;

/// <summary>
/// E-06 · Crear servicio y E-06b · Editar servicio (Enrique · T-E08)
/// Es una vista (va dentro de FormPrincipal, con la barra lateral visible, como en el Figma).
///
/// E-06  CA1 Nombre, Descripción, Duración (30 min, 1 h, 2 h, 5 h), Precio orientativo (€)
///           y "Visible en la app al guardar".
///       CA2 Guardar servicio → POST /api/servicios. Con 201 vuelve a E-05.
///       CA3 Con 400 y errores: cada campo en rojo con su mensaje y arriba
///           "Revisa los N campos marcados en rojo."
///       CA4 Con 409 ("Ya existe un servicio con ese nombre.") el mensaje sale bajo Nombre.
///       CA5 Sin "1 h 30": la API solo acepta 30, 60, 120 y 300 minutos.
/// E-06b CA1 Mismo formulario con los datos cargados; Guardar cambios → PUT /api/servicios/{id}.
///       CA2 Desactivar servicio → PATCH .../visibilidad con activo_app = false (no se borran).
///       CA3 Mismos errores que E-06.
/// </summary>
public class ServicioForm : VistaBase
{
    private static readonly (int Minutos, string Texto)[] Duraciones =
        { (30, "30 min"), (60, "1 h"), (120, "2 h"), (300, "5 h") };

    private readonly Servicio? _servicio;     // null = crear (E-06); con valor = editar (E-06b)
    private bool EsEdicion => _servicio is not null;

    private readonly Label lblResumen = new()
    {
        AutoSize = false, Size = new Size(560, 34), Font = Tema.Negrita(10f),
        ForeColor = Tema.Rojo, BackColor = Tema.RojoFondo, TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(10, 0, 0, 0), Visible = false,
    };

    private readonly TextBox txtNombre = Tema.Campo();
    private readonly TextBox txtDescripcion = Tema.Campo();
    private readonly List<RadioButton> botonesDuracion = new();
    private readonly TextBox txtPrecio = Tema.Campo();
    private readonly CheckBox chkVisible = new();

    private readonly Label errNombre = Tema.TextoError();
    private readonly Label errDescripcion = Tema.TextoError();
    private readonly Label errDuracion = Tema.TextoError();
    private readonly Label errPrecio = Tema.TextoError();

    private readonly Button btnGuardar;
    private readonly Button btnCancelar = Tema.BotonSecundario("Cancelar");
    private readonly Button btnDesactivar = Tema.BotonSecundario("Desactivar servicio");

    public ServicioForm(Servicio? servicio)
    {
        _servicio = servicio;
        btnGuardar = Tema.BotonPrincipal(EsEdicion ? "Guardar cambios" : "Guardar servicio");
        AutoScroll = true;

        const int x = 40, ancho = 560;
        var y = 32;

        var lblTitulo = new Label
        {
            Text = EsEdicion ? "Editar servicio" : "Nuevo servicio",
            Font = Tema.Titulo(20f), ForeColor = Tema.Negro, AutoSize = true, Location = new Point(x, y),
        };
        Controls.Add(lblTitulo);
        y += 54;

        lblResumen.Location = new Point(x, y);
        Controls.Add(lblResumen);
        y += 46;

        // ---- Nombre
        y = AñadirCampo("Nombre del servicio", txtNombre, errNombre, x, y, ancho, 30);
        txtNombre.PlaceholderText = "Ej. Batalla grabada";
        txtNombre.MaxLength = 80;

        // ---- Descripción
        txtDescripcion.Multiline = true;
        txtDescripcion.ScrollBars = ScrollBars.Vertical;
        txtDescripcion.MaxLength = 255;
        txtDescripcion.PlaceholderText = "Grabas un vídeo dentro de la cabina con tu tema.";
        y = AñadirCampo("Descripción", txtDescripcion, errDescripcion, x, y, ancho, 70);

        // ---- Duración: 4 botones, solo uno marcado (CA5: sin 1 h 30)
        var lblDuracion = Tema.Etiqueta("Duración");
        lblDuracion.Location = new Point(x, y);
        Controls.Add(lblDuracion);
        var bx = x;
        foreach (var (minutos, texto) in Duraciones)
        {
            var b = new RadioButton
            {
                Text = texto, Tag = minutos, Appearance = Appearance.Button, FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter, Size = new Size(100, 36), Location = new Point(bx, y + 24),
                Font = Tema.Texto(10f), BackColor = Tema.Blanco, Cursor = Cursors.Hand,
            };
            b.FlatAppearance.BorderColor = Tema.GrisClaro;
            b.FlatAppearance.CheckedBackColor = Tema.Verde;
            b.CheckedChanged += (_, _) => b.Font = b.Checked ? Tema.Negrita(10f) : Tema.Texto(10f);
            botonesDuracion.Add(b);
            Controls.Add(b);
            bx += 110;
        }
        errDuracion.SetBounds(x, y + 64, ancho, 22);
        Controls.Add(errDuracion);
        y += 96;

        // ---- Precio
        y = AñadirCampo("Precio orientativo (€)", txtPrecio, errPrecio, x, y, 160, 30);

        // ---- Visible en la app
        chkVisible.Text = "Visible en la app al guardar";
        chkVisible.Font = Tema.Texto(10f);
        chkVisible.AutoSize = true;
        chkVisible.Checked = true;
        chkVisible.Location = new Point(x, y);
        Controls.Add(chkVisible);
        y += 48;

        // ---- Botones
        btnCancelar.SetBounds(x, y, 130, 42);
        btnGuardar.SetBounds(x + ancho - 190, y, 190, 42);
        btnCancelar.Click += (_, _) => Volver();
        btnGuardar.Click += async (_, _) => await GuardarAsync();
        Controls.AddRange(new Control[] { btnCancelar, btnGuardar });

        if (EsEdicion)
        {
            btnDesactivar.SetBounds(x + 140, y, 190, 42);
            btnDesactivar.ForeColor = Tema.Rojo;
            btnDesactivar.Click += async (_, _) => await DesactivarAsync();
            Controls.Add(btnDesactivar);
            Rellenar(_servicio!);
        }
    }

    // ------------------------------------------------------------------ diseño

    private int AñadirCampo(string etiqueta, TextBox campo, Label error, int x, int y, int ancho, int alto)
    {
        var lbl = Tema.Etiqueta(etiqueta);
        lbl.Location = new Point(x, y);
        campo.SetBounds(x, y + 24, ancho, alto);
        error.SetBounds(x, y + 26 + alto, 560, 22);
        Controls.AddRange(new Control[] { lbl, campo, error });
        return y + 54 + alto;
    }

    /// <summary>E-06b CA1: el formulario con los datos del servicio.</summary>
    private void Rellenar(Servicio s)
    {
        txtNombre.Text = s.Nombre;
        txtDescripcion.Text = s.Descripcion;
        txtPrecio.Text = s.Precio.ToString(s.Precio % 1 == 0 ? "0" : "0.00", CultureInfo.GetCultureInfo("es-ES"));
        chkVisible.Checked = s.ActivoApp;
        foreach (var b in botonesDuracion)
            b.Checked = (int)b.Tag! == s.DuracionMin;

        if (!s.ActivoApp)
            btnDesactivar.Visible = false;   // ya está desactivado: se activa con la casilla o desde E-05
    }

    // ------------------------------------------------------------------ guardar

    private async Task GuardarAsync()
    {
        LimpiarErrores();

        var precioTexto = txtPrecio.Text.Trim();
        var entrada = new ServicioEntrada
        {
            Nombre = txtNombre.Text.Trim(),
            Descripcion = txtDescripcion.Text.Trim(),
            DuracionMin = botonesDuracion.FirstOrDefault(b => b.Checked)?.Tag as int?,
            Precio = LeerPrecio(precioTexto),
            ActivoApp = chkVisible.Checked,
        };

        Ocupado(true);
        try
        {
            if (EsEdicion)
                await ApiClient.Instancia.EditarServicioAsync(_servicio!.IdServicio, entrada);   // E-06b CA1
            else
                await ApiClient.Instancia.CrearServicioAsync(entrada);                         // E-06 CA2

            Volver();
        }
        catch (ApiException ex) when (!ex.EsSesionCaducada)
        {
            Ocupado(false);
            MostrarErrores(ex, precioTexto);
        }
        catch (Exception ex)
        {
            Ocupado(false);
            ManejarError(ex);   // 401 → login · sin conexión → E-99
        }
    }

    /// <summary>E-06b CA2: desactivar (los servicios no se borran).</summary>
    private async Task DesactivarAsync()
    {
        var respuesta = MessageBox.Show(
            $"«{_servicio!.Nombre}» dejará de verse en la app. Las reservas que ya tiene no cambian.\n\n¿Desactivar el servicio?",
            "Desactivar servicio", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (respuesta != DialogResult.Yes) return;

        LimpiarErrores();
        Ocupado(true);
        try
        {
            await ApiClient.Instancia.VisibilidadAsync(_servicio.IdServicio, false);
            Volver();
        }
        catch (Exception ex)
        {
            Ocupado(false);
            var api = ManejarError(ex, lblResumen);
            if (api is not null) lblResumen.Visible = true;
        }
    }

    // ------------------------------------------------------------------ errores

    /// <summary>CA3 y CA4: marca en rojo los campos que devuelve la API.</summary>
    private void MostrarErrores(ApiException ex, string precioTexto)
    {
        // 409: nombre repetido → bajo Nombre
        if (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            Marcar(txtNombre, errNombre, ex.Detail);
            txtNombre.Focus();
            return;
        }

        if (ex.Errores.Count == 0)   // otro error sin campos (404...): arriba
        {
            lblResumen.Text = ex.Detail;
            lblResumen.Visible = true;
            return;
        }

        var marcados = 0;
        foreach (var error in ex.Errores)
        {
            var mensaje = error.Mensaje;
            switch (error.Campo)
            {
                case "nombre": Marcar(txtNombre, errNombre, mensaje); marcados++; break;
                case "descripcion": Marcar(txtDescripcion, errDescripcion, mensaje); marcados++; break;
                case "duracion_min":
                    errDuracion.Text = mensaje == "Campo obligatorio" ? "Elige una duración" : mensaje;
                    marcados++;
                    break;
                case "precio":
                    // Si se escribió algo que no es un número, la API lo recibe vacío: lo explicamos mejor
                    if (precioTexto.Length > 0 && mensaje == "Campo obligatorio") mensaje = "Tiene que ser un número";
                    Marcar(txtPrecio, errPrecio, mensaje);
                    marcados++;
                    break;
            }
        }

        lblResumen.Text = marcados == 1
            ? "Revisa el campo marcado en rojo."
            : $"Revisa los {marcados} campos marcados en rojo.";
        lblResumen.Visible = true;
    }

    private static void Marcar(TextBox campo, Label error, string mensaje)
    {
        campo.BackColor = Tema.RojoFondo;
        error.Text = mensaje;
    }

    private void LimpiarErrores()
    {
        lblResumen.Visible = false;
        lblResumen.ForeColor = Tema.Rojo;
        foreach (var c in new[] { txtNombre, txtDescripcion, txtPrecio }) c.BackColor = Tema.Blanco;
        foreach (var e in new[] { errNombre, errDescripcion, errDuracion, errPrecio }) e.Text = "";
    }

    // ------------------------------------------------------------------ ayudas

    /// <summary>Acepta "25", "12,50" o "12.50". Devuelve null si está vacío o no es un número.</summary>
    private static decimal? LeerPrecio(string texto)
    {
        texto = texto.Replace("€", "").Trim().Replace(',', '.');
        return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out var precio)
            ? precio
            : null;
    }

    private void Ocupado(bool ocupado)
    {
        btnGuardar.Enabled = btnCancelar.Enabled = btnDesactivar.Enabled = !ocupado;
        UseWaitCursor = ocupado;
    }

    /// <summary>Vuelve a E-05 (que recarga la lista).</summary>
    private void Volver() => Principal?.Mostrar(Seccion.Servicios);
}
