namespace L808.Recepcion.Util;

/// <summary>
/// DateTimePicker con el tema oscuro. El DateTimePicker de Windows no respeta BackColor,
/// así que aquí se pinta a mano (fondo, borde, casilla, fecha y flecha). Todo lo demás
/// (Value, Checked, MinDate, ValueChanged, el teclado y el calendario desplegable) es el
/// control de Windows de siempre: las vistas lo usan exactamente igual.
/// Al calendario desplegable se le quita el tema visual de Windows para que acepte
/// los colores oscuros de Calendar*.
/// </summary>
public class SelectorFecha : DateTimePicker
{
    private const int DtmGetMonthCal = 0x1008;     // DTM_GETMONTHCAL
    private const int McmGetMinReqRect = 0x1009;   // MCM_GETMINREQRECT
    private const uint SwpNoMove = 0x0002, SwpNoZOrder = 0x0004, SwpNoActivate = 0x0010;

    public SelectorFecha()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        Height = 30;

        CalendarMonthBackground = Tema.FondoCampo;
        CalendarForeColor = Tema.TextoClaro;
        // Sin tema, Windows usa el color de fondo del título también para los nombres de los días (L M X...):
        // con el verde se leen bien sobre el fondo oscuro, y el título va en verde con texto negro.
        CalendarTitleBackColor = Tema.Verde;
        CalendarTitleForeColor = Tema.TextoSobreVerde;
        CalendarTrailingForeColor = Tema.TextoSecundario;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var zona = ClientRectangle;

        using (var fondo = new SolidBrush(Enabled ? Tema.FondoCampo : Tema.Tarjeta))
            g.FillRectangle(fondo, zona);
        using (var borde = new Pen(Focused ? Tema.Verde : Tema.Borde))
            g.DrawRectangle(borde, 0, 0, zona.Width - 1, zona.Height - 1);

        var x = 7;
        var activo = Enabled && (!ShowCheckBox || Checked);

        // Casilla de "con fecha / sin fecha" (ShowCheckBox): en el mismo sitio donde la pone Windows
        if (ShowCheckBox)
        {
            var lado = 13;
            var caja = new Rectangle(6, (zona.Height - lado) / 2, lado, lado);
            using (var fondoCaja = new SolidBrush(Checked ? Tema.Verde : Tema.Tarjeta))
                g.FillRectangle(fondoCaja, caja);
            using (var bordeCaja = new Pen(Checked ? Tema.Verde : Tema.TextoSecundario))
                g.DrawRectangle(bordeCaja, caja);
            if (Checked)
            {
                using var marca = new Pen(Tema.TextoSobreVerde, 2f);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.DrawLines(marca, new[]
                {
                    new PointF(caja.Left + 3, caja.Top + 6.5f),
                    new PointF(caja.Left + 5.5f, caja.Top + 9.5f),
                    new PointF(caja.Right - 3, caja.Top + 3.5f),
                });
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.Default;
            }
            x = caja.Right + 6;
        }

        // Fecha
        const int anchoFlecha = 20;
        var zonaTexto = new Rectangle(x, 0, Math.Max(0, zona.Width - x - anchoFlecha), zona.Height);
        TextRenderer.DrawText(g, TextoFecha(), Font, zonaTexto, activo ? Tema.TextoClaro : Tema.TextoSecundario,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

        // Flecha del desplegable
        var cx = zona.Width - anchoFlecha / 2 - 1;
        var cy = zona.Height / 2;
        using var flecha = new SolidBrush(Enabled ? Tema.TextoSecundario : Tema.Borde);
        g.FillPolygon(flecha, new[] { new Point(cx - 4, cy - 2), new Point(cx + 4, cy - 2), new Point(cx, cy + 2) });
    }

    private string TextoFecha() => Format switch
    {
        DateTimePickerFormat.Custom => Value.ToString(CustomFormat ?? "d"),
        DateTimePickerFormat.Long => Value.ToLongDateString(),
        DateTimePickerFormat.Time => Value.ToLongTimeString(),
        _ => Value.ToShortDateString(),
    };

    // Se repinta cuando cambia algo que se ve
    protected override void OnValueChanged(EventArgs eventargs) { base.OnValueChanged(eventargs); Invalidate(); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
    protected override void OnMouseUp(MouseEventArgs mevent) { base.OnMouseUp(mevent); Invalidate(); }   // casilla marcada / desmarcada

    /// <summary>Calendario desplegable oscuro: sin tema de Windows y con el tamaño que necesita.</summary>
    protected override void OnDropDown(EventArgs eventargs)
    {
        var calendario = Nativo.SendMessage(Handle, DtmGetMonthCal, IntPtr.Zero, IntPtr.Zero);
        if (calendario != IntPtr.Zero)
        {
            Nativo.SetWindowTheme(calendario, "", "");
            var r = new Nativo.Rect();
            Nativo.SendMessage(calendario, McmGetMinReqRect, IntPtr.Zero, ref r);
            int ancho = r.Right - r.Left, alto = r.Bottom - r.Top;
            if (ancho > 0 && alto > 0)
            {
                // La ventana que contiene el calendario se hizo para el calendario con tema: se ajusta
                Nativo.SetWindowPos(calendario, IntPtr.Zero, 0, 0, ancho, alto, SwpNoMove | SwpNoZOrder | SwpNoActivate);
                var ventana = Nativo.GetParent(calendario);
                if (ventana != IntPtr.Zero)
                    Nativo.SetWindowPos(ventana, IntPtr.Zero, 0, 0, ancho + 2, alto + 2, SwpNoMove | SwpNoZOrder | SwpNoActivate);
            }
        }
        base.OnDropDown(eventargs);
    }
}
