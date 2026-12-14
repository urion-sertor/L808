using L808.Recepcion.Api;
using L808.Recepcion.Modelos;
using L808.Recepcion.Util;

namespace L808.Recepcion.Vistas;

/// <summary>
/// E-07 · Horario y festivos (Enrique · T-E11). Pantalla nueva, sin Figma: mismo estilo que E-05.
/// CA1 Horario fijo: "Lunes a sábado · 19:00 – 04:00. Domingos cerrado."
/// CA2 Tabla "Días cerrados" (GET /api/dias-cerrados): Fecha, Motivo, Cerrado por y botón Abrir.
/// CA3 Formulario "Cerrar un día": Fecha y Motivo → POST /api/dias-cerrados. Con 201 se recarga la tabla.
/// CA4 Motivo vacío → rojo bajo el campo (400 con errores); el resto de 400 y los 409, encima del formulario.
/// CA5 Abrir pide confirmación → DELETE /api/dias-cerrados/{fecha}.
/// CA6 Sin días cerrados (vacío): "No hay ningún día cerrado próximamente."
/// </summary>
public class HorarioView : VistaBase
{
    private const int ColFecha = 24, ColMotivo = 220, ColPor = 520, ColAbrir = 700;
    private const int AltoFila = 52;

    private readonly Panel tabla = new() { BackColor = Tema.Tarjeta, AutoScroll = true };
    private readonly Panel filas = new() { BackColor = Tema.Tarjeta };
    private readonly Label lblMensajeTabla = Tema.TextoError();

    private readonly SelectorFecha dtpFecha = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dddd, dd/MM/yyyy",
        Font = Tema.Texto(10.5f),
    };
    private readonly TextBox txtMotivo = Tema.Campo();
    private readonly Label errMotivo = Tema.TextoError();
    private readonly Label lblMensajeForm = Tema.TextoError();
    private readonly Button btnCerrar = Tema.BotonPrincipal("Cerrar día");

    public HorarioView()
    {
        AutoScroll = true;
        Tema.BarrasOscuras(this);
        Tema.Bordear(tabla);
        Tema.BarrasOscuras(tabla);
        const int x = 40;

        var lblTitulo = new Label
        {
            Text = "Horario y festivos", Font = Tema.Titulo(20f), ForeColor = Tema.TextoClaro,
            AutoSize = true, Location = new Point(x, 32),
        };

        // ---- CA1: horario fijo
        var horario = new Panel { Location = new Point(x, 84), Size = new Size(820, 64), BackColor = Tema.Tarjeta };
        horario.Controls.Add(new Label
        {
            Text = "Lunes a sábado · 19:00 – 04:00", Font = Tema.Negrita(12f), ForeColor = Tema.Verde,
            AutoSize = true, Location = new Point(20, 12),
        });
        horario.Controls.Add(new Label
        {
            Text = "Domingos cerrado. El horario es fijo; aquí se cierran noches concretas (festivos, vacaciones…).",
            Font = Tema.Texto(9.5f), ForeColor = Tema.TextoSecundario, AutoSize = true, Location = new Point(20, 38),
        });

        // ---- CA3: formulario "Cerrar un día"
        var lblForm = new Label
        {
            Text = "Cerrar un día", Font = Tema.Titulo(13f), ForeColor = Tema.TextoClaro,
            AutoSize = true, Location = new Point(x, 170),
        };
        var lblFecha = Tema.Etiqueta("Fecha (la noche)");
        lblFecha.Location = new Point(x, 206);
        dtpFecha.SetBounds(x, 230, 240, 30);
        dtpFecha.MinDate = DateTime.Today;
        dtpFecha.Value = SiguienteDiaAbierto(DateTime.Today);

        var lblMotivo = Tema.Etiqueta("Motivo");
        lblMotivo.Location = new Point(x + 260, 206);
        txtMotivo.SetBounds(x + 260, 230, 330, 30);
        txtMotivo.MaxLength = 100;
        txtMotivo.PlaceholderText = "Ej. Nochebuena, vacaciones, mantenimiento";
        errMotivo.SetBounds(x + 260, 263, 330, 22);

        btnCerrar.SetBounds(x + 610, 226, 210, 38);
        btnCerrar.Click += async (_, _) => await CerrarDiaAsync();
        lblMensajeForm.SetBounds(x, 288, 820, 40);

        // ---- CA2: tabla de días cerrados
        var lblTabla = new Label
        {
            Text = "Próximos días cerrados", Font = Tema.Titulo(13f), ForeColor = Tema.TextoClaro,
            AutoSize = true, Location = new Point(x, 336),
        };
        lblMensajeTabla.SetBounds(x, 366, 820, 22);
        tabla.SetBounds(x, 392, 820, 260);
        tabla.Controls.Add(CrearCabecera());
        filas.SetBounds(0, 44, 818, 214);
        tabla.Controls.Add(filas);
        ContenedorEstado = filas;   // "Cargando…" y "No hay ningún día cerrado…" salen dentro de la tabla

        Controls.AddRange(new Control[]
        {
            lblTitulo, horario, lblForm, lblFecha, dtpFecha, lblMotivo, txtMotivo, errMotivo,
            btnCerrar, lblMensajeForm, lblTabla, lblMensajeTabla, tabla,
        });
    }

    public override async Task CargarAsync()
    {
        lblMensajeTabla.Text = "";
        filas.Controls.Clear();
        MostrarCargando();
        try
        {
            var dias = await ApiClient.Instancia.DiasCerradosAsync();
            Pintar(dias);
        }
        catch (Exception ex)
        {
            ManejarError(ex, lblMensajeTabla);
        }
    }

    // ------------------------------------------------------------------ tabla

    private static Panel CrearCabecera()
    {
        var cabecera = new Panel { Location = new Point(0, 0), Size = new Size(818, 44), BackColor = Tema.FondoCampo };
        foreach (var (texto, x) in new[] { ("Fecha", ColFecha), ("Motivo", ColMotivo), ("Cerrado por", ColPor), ("", ColAbrir) })
            cabecera.Controls.Add(new Label
            {
                Text = texto, Font = Tema.Negrita(9.5f), ForeColor = Tema.TextoSecundario, AutoSize = true, Location = new Point(x, 13),
            });
        return cabecera;
    }

    private void Pintar(List<DiaCerrado> dias)
    {
        filas.SuspendLayout();
        filas.Controls.Clear();

        if (dias.Count == 0)
        {
            filas.ResumeLayout();
            MostrarVacio("No hay ningún día cerrado próximamente.");   // CA6
            return;
        }

        OcultarEstado();
        var y = 0;
        foreach (var dia in dias)
        {
            filas.Controls.Add(CrearFila(dia, y));
            y += AltoFila;
        }
        filas.Height = Math.Max(214, y);
        filas.ResumeLayout();
    }

    private Panel CrearFila(DiaCerrado dia, int y)
    {
        var fila = new Panel { Location = new Point(0, y), Size = new Size(818, AltoFila), BackColor = Tema.Tarjeta };
        fila.Paint += (_, e) =>
        {
            using var linea = new Pen(Tema.Borde);
            e.Graphics.DrawLine(linea, 0, AltoFila - 1, fila.Width, AltoFila - 1);
        };

        Texto(fila, $"{Formatos.FechaCorta(dia.Fecha)}/{dia.Fecha:yyyy}", ColFecha, Tema.Negrita(10.5f), Tema.TextoClaro);
        var motivo = Texto(fila, dia.Motivo, ColMotivo, Tema.Texto(10.5f), Tema.TextoClaro);
        motivo.AutoSize = false;
        motivo.AutoEllipsis = true;
        motivo.Size = new Size(ColPor - ColMotivo - 16, 22);
        Texto(fila, dia.CerradoPor.Nombre, ColPor, Tema.Texto(10f), Tema.TextoSecundario);

        var btnAbrir = Tema.BotonSecundario("Abrir");
        btnAbrir.SetBounds(ColAbrir, 10, 90, 32);
        btnAbrir.Click += async (_, _) => await AbrirDiaAsync(dia, btnAbrir);
        fila.Controls.Add(btnAbrir);
        return fila;
    }

    private static Label Texto(Control padre, string texto, int x, Font fuente, Color color)
    {
        var lbl = new Label { Text = texto, Font = fuente, ForeColor = color, AutoSize = true, Location = new Point(x, 16), BackColor = Color.Transparent };
        padre.Controls.Add(lbl);
        return lbl;
    }

    // ------------------------------------------------------------------ acciones

    /// <summary>CA3 y CA4</summary>
    private async Task CerrarDiaAsync()
    {
        lblMensajeForm.Text = "";
        errMotivo.Text = "";
        txtMotivo.BackColor = Tema.FondoCampo;

        btnCerrar.Enabled = false;
        btnCerrar.Text = "Cerrando…";
        try
        {
            var fecha = DateOnly.FromDateTime(dtpFecha.Value);
            await ApiClient.Instancia.CerrarDiaAsync(fecha, txtMotivo.Text.Trim());
            txtMotivo.Clear();
            lblMensajeForm.ForeColor = Tema.Verde;
            lblMensajeForm.Text = $"Cerrado: {Formatos.FechaLarga(fecha)}. Ya no se puede reservar esa noche.";
            await CargarAsync();
        }
        catch (ApiException ex) when (!ex.EsSesionCaducada && ex.ErrorDe("motivo") is { } mensaje)
        {
            txtMotivo.BackColor = Tema.RojoFondo;   // CA4: motivo vacío bajo el campo
            errMotivo.Text = mensaje;
            txtMotivo.Focus();
        }
        catch (Exception ex)
        {
            ManejarError(ex, lblMensajeForm);       // CA4: el resto (pasado, domingo, ya cerrado, con reservas)
        }
        finally
        {
            btnCerrar.Enabled = true;
            btnCerrar.Text = "Cerrar día";
        }
    }

    /// <summary>CA5</summary>
    private async Task AbrirDiaAsync(DiaCerrado dia, Button boton)
    {
        var respuesta = MessageBox.Show(
            $"¿Volver a abrir la noche del {Formatos.FechaLarga(dia.Fecha)} ({dia.Motivo})?\nSe podrá reservar otra vez desde el móvil y la recepción.",
            "Abrir día", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (respuesta != DialogResult.Yes) return;

        boton.Enabled = false;
        lblMensajeTabla.Text = "";
        try
        {
            await ApiClient.Instancia.AbrirDiaAsync(dia.Fecha);
            await CargarAsync();
        }
        catch (Exception ex)
        {
            if (!boton.IsDisposed) boton.Enabled = true;
            ManejarError(ex, lblMensajeTabla);
        }
    }

    /// <summary>Hoy, o el lunes si hoy es domingo (los domingos ya está cerrado).</summary>
    private static DateTime SiguienteDiaAbierto(DateTime dia) =>
        dia.DayOfWeek == DayOfWeek.Sunday ? dia.AddDays(1) : dia;
}
