namespace L808.Recepcion.Util;

/// <summary>
/// Colores y fuentes del Figma. Las vistas usan siempre esto, nunca colores sueltos,
/// para que toda la app se vea igual.
/// </summary>
public static class Tema
{
    // ------------------------------------------------------------ colores del Figma
    public static readonly Color Negro = ColorTranslator.FromHtml("#0E0F11");      // barra lateral, textos
    public static readonly Color Fondo = ColorTranslator.FromHtml("#EEF1EF");      // fondo de las pantallas
    public static readonly Color Verde = ColorTranslator.FromHtml("#12D3A0");      // botones principales, activo
    public static readonly Color VerdeOscuro = ColorTranslator.FromHtml("#0B7A5C"); // textos sobre fondo claro
    public static readonly Color Blanco = Color.White;
    public static readonly Color Gris = ColorTranslator.FromHtml("#5A6360");       // textos secundarios
    public static readonly Color GrisClaro = ColorTranslator.FromHtml("#D9DEDC");  // bordes y líneas
    public static readonly Color GrisBarra = ColorTranslator.FromHtml("#9AA3A0");  // textos de la barra lateral
    public static readonly Color Rojo = ColorTranslator.FromHtml("#E5484D");       // errores
    public static readonly Color RojoFondo = ColorTranslator.FromHtml("#FDECEC");  // franja de error

    // ------------------------------------------------------------ fuentes
    // Si Archivo Black o Inter no están instaladas en Windows, se usa Segoe UI.
    private static readonly string FuenteTitulos = Existe("Archivo Black") ? "Archivo Black" : "Segoe UI";
    private static readonly string FuenteTexto = Existe("Inter") ? "Inter" : "Segoe UI";

    public static Font Titulo(float tamano = 20f) =>
        new(FuenteTitulos, tamano, FuenteTitulos == "Segoe UI" ? FontStyle.Bold : FontStyle.Regular);

    public static Font Texto(float tamano = 10f, FontStyle estilo = FontStyle.Regular) =>
        new(FuenteTexto, tamano, estilo);

    public static Font Negrita(float tamano = 10f) => Texto(tamano, FontStyle.Bold);

    // ------------------------------------------------------------ controles con el estilo L808

    /// <summary>Botón verde con texto negro (acción principal: Entrar, Guardar, Nueva reserva...).</summary>
    public static Button BotonPrincipal(string texto)
    {
        var b = new Button
        {
            Text = texto,
            BackColor = Verde,
            ForeColor = Negro,
            FlatStyle = FlatStyle.Flat,
            Font = Negrita(10.5f),
            Height = 42,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
        };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    /// <summary>Botón blanco con borde (acción secundaria: Cancelar, Actualizar...).</summary>
    public static Button BotonSecundario(string texto)
    {
        var b = new Button
        {
            Text = texto,
            BackColor = Blanco,
            ForeColor = Negro,
            FlatStyle = FlatStyle.Flat,
            Font = Texto(10f),
            Height = 38,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
        };
        b.FlatAppearance.BorderColor = GrisClaro;
        return b;
    }

    /// <summary>Etiqueta pequeña encima de un campo ("Usuario", "Contraseña"...).</summary>
    public static Label Etiqueta(string texto) => new()
    {
        Text = texto,
        AutoSize = true,
        Font = Negrita(9.5f),
        ForeColor = Negro,
    };

    /// <summary>Caja de texto con la fuente de la app.</summary>
    public static TextBox Campo() => new()
    {
        Font = Texto(11f),
        BorderStyle = BorderStyle.FixedSingle,
        BackColor = Blanco,
    };

    /// <summary>Texto de error en rojo, oculto hasta que se rellena.</summary>
    public static Label TextoError() => new()
    {
        AutoSize = false,
        Height = 22,
        Font = Texto(9.5f),
        ForeColor = Rojo,
        Text = "",
    };

    /// <summary>Cuadrado verde con "L808", como el logo del Figma.</summary>
    public static Label Logo(int lado = 48) => new()
    {
        Text = "L808",
        Size = new Size(lado, lado),
        BackColor = Verde,
        ForeColor = Blanco,
        Font = Titulo(lado / 4.2f),
        TextAlign = ContentAlignment.MiddleCenter,
    };

    private static bool Existe(string familia)
    {
        using var f = new Font(familia, 10f);
        return f.Name.Equals(familia, StringComparison.OrdinalIgnoreCase);
    }
}
