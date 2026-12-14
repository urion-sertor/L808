using System.Runtime.InteropServices;

namespace L808.Recepcion.Util;

/// <summary>
/// Colores y fuentes de la app. Tema oscuro, con los mismos colores que la app móvil
/// (movil/app/src/main/res/values/colors.xml). Las vistas usan siempre esto, nunca colores
/// sueltos, para que toda la app se vea igual.
/// </summary>
public static class Tema
{
    // ------------------------------------------------------------ colores (tema oscuro, como el móvil)
    public static readonly Color Fondo = ColorTranslator.FromHtml("#0E0F11");           // fondo de las pantallas
    public static readonly Color Tarjeta = ColorTranslator.FromHtml("#16191C");         // tarjetas, paneles, filas y barra lateral
    public static readonly Color FondoCampo = ColorTranslator.FromHtml("#1C2024");           // campos, combos, cabeceras de tabla y hover
    public static readonly Color Borde = ColorTranslator.FromHtml("#262A2E");           // bordes y separadores
    public static readonly Color LineaHora = ColorTranslator.FromHtml("#3A4045");       // líneas de las horas de la agenda (más visibles que Borde)
    public static readonly Color TextoClaro = ColorTranslator.FromHtml("#EEF1EF");           // texto principal
    public static readonly Color TextoSecundario = ColorTranslator.FromHtml("#9AA19E"); // texto secundario
    public static readonly Color Verde = ColorTranslator.FromHtml("#12D3A0");           // botones principales, activo, éxito
    public static readonly Color VerdeTenue = ColorTranslator.FromHtml("#0E2E26");      // fondo suave verde (seleccionado en listas)
    public static readonly Color TextoSobreVerde = ColorTranslator.FromHtml("#0E0F11"); // texto encima del verde y del azul
    public static readonly Color TextoSobreColor = ColorTranslator.FromHtml("#2B3330"); // segunda línea de texto encima del verde y del azul
    public static readonly Color Azul = ColorTranslator.FromHtml("#7CC7FF");            // reservas por teléfono o presenciales (agenda)
    public static readonly Color Rojo = ColorTranslator.FromHtml("#FF6B5A");            // errores
    public static readonly Color RojoFondo = ColorTranslator.FromHtml("#261416");       // franja de error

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
            ForeColor = TextoSobreVerde,
            FlatStyle = FlatStyle.Flat,
            Font = Negrita(10.5f),
            Height = 42,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#3BE0B5");
        b.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#0FB98C");
        return b;
    }

    /// <summary>Botón oscuro con borde (acción secundaria: Cancelar, Actualizar...).</summary>
    public static Button BotonSecundario(string texto)
    {
        var b = new Button
        {
            Text = texto,
            BackColor = FondoCampo,
            ForeColor = TextoClaro,
            FlatStyle = FlatStyle.Flat,
            Font = Texto(10f),
            Height = 38,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
        };
        b.FlatAppearance.BorderColor = Borde;
        b.FlatAppearance.MouseOverBackColor = Borde;
        b.FlatAppearance.MouseDownBackColor = Tarjeta;
        return b;
    }

    /// <summary>Etiqueta pequeña encima de un campo ("Usuario", "Contraseña"...).</summary>
    public static Label Etiqueta(string texto) => new()
    {
        Text = texto,
        AutoSize = true,
        Font = Negrita(9.5f),
        ForeColor = TextoClaro,
    };

    /// <summary>Caja de texto con la fuente y los colores de la app.</summary>
    public static TextBox Campo()
    {
        var campo = new TextBox
        {
            Font = Texto(11f),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = FondoCampo,
            ForeColor = TextoClaro,
        };
        BarrasOscuras(campo);   // por si es de varias líneas (Descripción)
        return campo;
    }

    /// <summary>
    /// Desplegable oscuro: el marco y la flecha con el tema oscuro de Windows ("DarkMode_CFD")
    /// y las opciones dibujadas a mano (la elegida en verde suave, como en las listas).
    /// </summary>
    public static void AplicarCombo(ComboBox combo)
    {
        combo.FlatStyle = FlatStyle.Standard;
        combo.BackColor = FondoCampo;
        combo.ForeColor = TextoClaro;
        combo.DrawMode = DrawMode.OwnerDrawFixed;
        combo.ItemHeight = Math.Max(combo.ItemHeight, combo.Font.Height + 6);
        combo.DrawItem += (_, e) =>
        {
            var enLaCaja = (e.State & DrawItemState.ComboBoxEdit) != 0;
            var elegido = !enLaCaja && (e.State & DrawItemState.Selected) != 0;
            using (var fondo = new SolidBrush(elegido ? VerdeTenue : FondoCampo))
                e.Graphics.FillRectangle(fondo, e.Bounds);
            if (e.Index < 0) return;
            var texto = combo.GetItemText(combo.Items[e.Index]);
            var zona = new Rectangle(e.Bounds.X + 4, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
            var color = !combo.Enabled ? TextoSecundario : (elegido ? Verde : TextoClaro);
            TextRenderer.DrawText(e.Graphics, texto, combo.Font, zona, color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        };
        void Aplicar() => Nativo.SetWindowTheme(combo.Handle, "DarkMode_CFD", null);
        if (combo.IsHandleCreated) Aplicar();
        combo.HandleCreated += (_, _) => Aplicar();
    }

    /// <summary>Lista oscura; el elemento elegido se marca en verde suave en lugar del azul de Windows.</summary>
    public static void AplicarLista(ListBox lista)
    {
        lista.BackColor = FondoCampo;
        lista.ForeColor = TextoClaro;
        lista.BorderStyle = BorderStyle.FixedSingle;
        lista.DrawMode = DrawMode.OwnerDrawFixed;
        lista.ItemHeight = Math.Max(lista.ItemHeight, lista.Font.Height + 8);
        lista.DrawItem += (_, e) =>
        {
            if (e.Index < 0) return;
            var elegido = (e.State & DrawItemState.Selected) != 0;
            using (var fondo = new SolidBrush(elegido ? VerdeTenue : FondoCampo))
                e.Graphics.FillRectangle(fondo, e.Bounds);
            var texto = lista.GetItemText(lista.Items[e.Index]);
            var zona = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, texto, lista.Font, zona, elegido ? Verde : TextoClaro,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        };
        BarrasOscuras(lista);
    }

    /// <summary>
    /// Casilla (CheckBox normal) oscura. Windows pinta el cuadrado siempre en blanco,
    /// así que se dibuja a mano: cuadrado oscuro con borde gris, o verde con la marca en negro.
    /// </summary>
    public static void AplicarCasilla(CheckBox casilla)
    {
        casilla.ForeColor = TextoClaro;
        casilla.BackColor = Color.Transparent;
        casilla.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.Clear(casilla.Parent?.BackColor ?? Fondo);
            const int lado = 14;
            var caja = new Rectangle(0, (casilla.Height - lado) / 2, lado, lado);
            using (var fondo = new SolidBrush(casilla.Checked ? Verde : FondoCampo))
                g.FillRectangle(fondo, caja);
            using (var borde = new Pen(casilla.Checked ? Verde : TextoSecundario))
                g.DrawRectangle(borde, caja);
            if (casilla.Checked)
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var marca = new Pen(TextoSobreVerde, 2f);
                g.DrawLines(marca, new[]
                {
                    new PointF(caja.Left + 3, caja.Top + 7),
                    new PointF(caja.Left + 6, caja.Top + 10),
                    new PointF(caja.Right - 3, caja.Top + 4),
                });
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.Default;
            }
            var zonaTexto = new Rectangle(lado + 6, 0, casilla.Width - lado - 6, casilla.Height);
            TextRenderer.DrawText(g, casilla.Text, casilla.Font, zonaTexto,
                casilla.Enabled ? casilla.ForeColor : TextoSecundario,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        };
    }

    /// <summary>
    /// Botón de opción con aspecto de botón (Teléfono / Presencial, 30 min / 1 h...):
    /// oscuro si no está marcado y verde con texto negro si lo está.
    /// </summary>
    public static void AplicarOpcion(RadioButton opcion, float tamano = 9.5f)
    {
        opcion.FlatStyle = FlatStyle.Flat;
        opcion.UseVisualStyleBackColor = false;
        opcion.FlatAppearance.BorderColor = Borde;
        opcion.FlatAppearance.CheckedBackColor = Verde;
        opcion.FlatAppearance.MouseOverBackColor = Borde;
        void Pintar()
        {
            opcion.BackColor = opcion.Checked ? Verde : FondoCampo;
            opcion.ForeColor = opcion.Checked ? TextoSobreVerde : TextoClaro;
            opcion.Font = opcion.Checked ? Negrita(tamano) : Texto(tamano);
            opcion.FlatAppearance.MouseOverBackColor = opcion.Checked ? Verde : Borde;
        }
        Pintar();
        opcion.CheckedChanged += (_, _) => Pintar();
    }

    /// <summary>
    /// Prepara el botón de una hora (E-03 y cambiar hora). Las horas ocupadas están deshabilitadas:
    /// Windows pinta su texto en un gris que casi no se ve sobre fondo oscuro, así que se dibuja
    /// a mano, en gris claro y tachado.
    /// </summary>
    public static void PrepararFranja(Button boton)
    {
        boton.FlatStyle = FlatStyle.Flat;
        boton.UseVisualStyleBackColor = false;
        MarcarFranja(boton, false);
        boton.Paint += (_, e) =>
        {
            if (boton.Enabled) return;
            e.Graphics.Clear(Tarjeta);
            using (var borde = new Pen(Borde))
                e.Graphics.DrawRectangle(borde, 0, 0, boton.Width - 1, boton.Height - 1);
            using var tachada = new Font(boton.Font, boton.Font.Style | FontStyle.Strikeout);
            TextRenderer.DrawText(e.Graphics, boton.Text, tachada, boton.ClientRectangle, TextoSecundario,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
    }

    /// <summary>Colores del botón de una hora: libre (oscuro), elegida (verde) u ocupada.</summary>
    public static void MarcarFranja(Button boton, bool elegida)
    {
        boton.BackColor = !boton.Enabled ? Tarjeta : (elegida ? Verde : FondoCampo);
        boton.ForeColor = elegida ? TextoSobreVerde : TextoClaro;
        boton.FlatAppearance.BorderColor = elegida ? Verde : Borde;
        boton.FlatAppearance.MouseOverBackColor = elegida ? Verde : Borde;
    }

    /// <summary>
    /// Borde de 1 px con el color de los bordes alrededor de un panel (en lugar del BorderStyle
    /// de Windows, que sale negro). Se dibuja en el control padre, justo por fuera del panel,
    /// para que no se mueva ni se borre cuando el panel tiene scroll.
    /// </summary>
    public static void Bordear(Control control)
    {
        Control? padre = null;
        void Pintar(object? _, PaintEventArgs e)
        {
            if (!control.Visible) return;
            var r = control.Bounds;
            using var lapiz = new Pen(Borde);
            e.Graphics.DrawRectangle(lapiz, r.X - 1, r.Y - 1, r.Width + 1, r.Height + 1);
        }
        void Repintar(object? _, EventArgs __) => padre?.Invalidate();
        void CambiarPadre()
        {
            if (padre is not null) padre.Paint -= Pintar;
            padre = control.Parent;
            if (padre is not null) { padre.Paint += Pintar; padre.Invalidate(); }
        }
        control.ParentChanged += (_, _) => CambiarPadre();
        control.LocationChanged += Repintar;
        control.SizeChanged += Repintar;
        control.VisibleChanged += Repintar;
        CambiarPadre();
    }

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
        ForeColor = TextoSobreVerde,
        Font = Titulo(lado / 4.2f),
        TextAlign = ContentAlignment.MiddleCenter,
    };

    // ------------------------------------------------------------ ayudas de Windows

    /// <summary>
    /// Barras de desplazamiento oscuras (tema "DarkMode_Explorer" de Windows 10/11) en un panel,
    /// lista o caja de texto con scroll. En versiones de Windows sin ese tema no hace nada.
    /// </summary>
    public static void BarrasOscuras(Control control)
    {
        void Aplicar() => Nativo.SetWindowTheme(control.Handle, "DarkMode_Explorer", null);
        if (control.IsHandleCreated) Aplicar();
        control.HandleCreated += (_, _) => Aplicar();
    }

    /// <summary>Barra de título oscura en una ventana (Windows 10 20H1 o posterior).</summary>
    public static void BarraTituloOscura(Form ventana)
    {
        void Aplicar()
        {
            var si = 1;
            Nativo.DwmSetWindowAttribute(ventana.Handle, Nativo.DwmaModoOscuro, ref si, sizeof(int));
        }
        if (ventana.IsHandleCreated) Aplicar();
        ventana.HandleCreated += (_, _) => Aplicar();
    }

    private static bool Existe(string familia)
    {
        using var f = new Font(familia, 10f);
        return f.Name.Equals(familia, StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>
/// Botón que no dibuja el marco de foco ni el de "botón por defecto" (los del menú lateral):
/// sobre el fondo oscuro ese marco se ve como un recuadro claro alrededor del botón.
/// </summary>
public class BotonPlano : Button
{
    protected override bool ShowFocusCues => false;
    public override void NotifyDefault(bool value) => base.NotifyDefault(false);
}

/// <summary>Llamadas a Windows para el tema oscuro (barras de scroll, barra de título y calendario).</summary>
internal static class Nativo
{
    public const int DwmaModoOscuro = 20;   // DWMWA_USE_IMMERSIVE_DARK_MODE

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    public static extern int SetWindowTheme(IntPtr hwnd, string? pszSubAppName, string? pszSubIdList);

    [DllImport("dwmapi.dll")]
    public static extern int DwmSetWindowAttribute(IntPtr hwnd, int atributo, ref int valor, int tamano);

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, ref Rect lParam);

    [DllImport("user32.dll")]
    public static extern IntPtr GetParent(IntPtr hwnd);

    [DllImport("user32.dll")]
    public static extern bool SetWindowPos(IntPtr hwnd, IntPtr despuesDe, int x, int y, int ancho, int alto, uint opciones);

    [StructLayout(LayoutKind.Sequential)]
    public struct Rect { public int Left, Top, Right, Bottom; }
}
