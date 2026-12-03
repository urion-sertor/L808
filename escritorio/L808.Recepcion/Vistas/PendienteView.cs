using L808.Recepcion.Util;

namespace L808.Recepcion.Vistas;

/// <summary>
/// Hueco temporal para una sección que aún no está hecha.
/// Cuando la vista de verdad exista, se cambia la línea correspondiente en
/// FormPrincipal.CrearVista() y este archivo se puede borrar.
/// </summary>
public class PendienteView : VistaBase
{
    public PendienteView(string titulo, string quien)
    {
        var lblTitulo = new Label
        {
            Text = titulo,
            Font = Tema.Titulo(20f),
            ForeColor = Tema.Negro,
            AutoSize = true,
            Location = new Point(40, 36),
        };
        var lblQuien = new Label
        {
            Text = "Pantalla pendiente · " + quien,
            Font = Tema.Texto(11f),
            ForeColor = Tema.Gris,
            AutoSize = true,
            Location = new Point(42, 84),
        };
        Controls.AddRange(new Control[] { lblTitulo, lblQuien });
    }
}
