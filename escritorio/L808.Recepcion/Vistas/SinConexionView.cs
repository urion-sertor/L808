using L808.Recepcion.Api;
using L808.Recepcion.Util;

namespace L808.Recepcion.Vistas;

/// <summary>
/// E-99 · Sin conexión (Enrique · T-E09)
/// CA1 Franja roja "Sin conexión con el servidor.", "Se ha cortado el beat" y el aviso del Figma.
/// CA2 Reintentar → GET /api/salud; con 200 vuelve a la sección en la que estaba.
/// CA3 La barra lateral sigue visible (esta vista solo ocupa el área principal).
/// </summary>
public class SinConexionView : VistaBase
{
    private readonly Button btnReintentar = Tema.BotonSecundario("Reintentar");
    private readonly Label lblEstado = new() { AutoSize = true, Font = Tema.Texto(9.5f), ForeColor = Tema.TextoSecundario };

    public SinConexionView()
    {
        // ---- franja roja de arriba
        var franja = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Tema.RojoFondo, Padding = new Padding(32, 0, 24, 0) };
        var lblFranja = new Label
        {
            Text = "Sin conexión con el servidor.",
            Font = Tema.Negrita(11f),
            ForeColor = Tema.Rojo,
            AutoSize = true,
            Location = new Point(32, 17),
        };
        btnReintentar.Size = new Size(130, 36);
        btnReintentar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnReintentar.Click += async (_, _) => await ReintentarAsync();
        franja.Controls.AddRange(new Control[] { lblFranja, btnReintentar });
        franja.Resize += (_, _) => btnReintentar.Location = new Point(franja.Width - btnReintentar.Width - 24, 10);

        // ---- contenido
        var lblFecha = new Label
        {
            Text = Formatos.FechaLarga(Formatos.Jornada(DateTime.Now)),
            Font = Tema.Titulo(20f),
            ForeColor = Tema.TextoClaro,
            AutoSize = true,
            Location = new Point(40, 90),
        };
        var lblCabina = new Label
        {
            Text = "Cabina · agenda no disponible",
            Font = Tema.Texto(10.5f),
            ForeColor = Tema.TextoSecundario,
            AutoSize = true,
            Location = new Point(42, 132),
        };

        var tarjeta = new Panel
        {
            BackColor = Tema.Tarjeta,
            Location = new Point(40, 180),
            Size = new Size(560, 210),
        };
        var lblBeat = new Label
        {
            Text = "Se ha cortado el beat",
            Font = Tema.Titulo(22f),
            ForeColor = Tema.TextoClaro,
            AutoSize = true,
            Location = new Point(28, 30),
        };
        var lblAviso = new Label
        {
            Text = "Mientras no vuelva la conexión, no registres reservas en papel sin comprobar " +
                   "después la franja: podría estar ocupada desde la app.",
            Font = Tema.Texto(10.5f),
            ForeColor = Tema.TextoSecundario,
            Location = new Point(30, 90),
            Size = new Size(500, 60),
        };
        lblEstado.Location = new Point(30, 160);
        Tema.Bordear(tarjeta);
        tarjeta.Controls.AddRange(new Control[] { lblBeat, lblAviso, lblEstado });

        Controls.AddRange(new Control[] { lblFecha, lblCabina, tarjeta });
        Controls.Add(franja);   // se añade el último para que el Dock = Top quede arriba del todo
    }

    private async Task ReintentarAsync()
    {
        btnReintentar.Enabled = false;
        lblEstado.Text = "Comprobando la conexión…";

        var hayConexion = await ApiClient.Instancia.SaludAsync();

        if (hayConexion)
        {
            Principal?.VolverDeSinConexion();   // CA2: recarga la sección en la que estaba
            return;
        }

        lblEstado.Text = "Sigue sin haber conexión (" + DateTime.Now.ToString("HH:mm:ss") + ").";
        btnReintentar.Enabled = true;
    }
}
