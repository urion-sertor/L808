using System.Globalization;

namespace L808.Recepcion.Util;

/// <summary>
/// Cómo se escriben fechas, horas, precios y duraciones en toda la app,
/// con los mismos formatos que el Figma. Todos usan esta clase para que coincidan.
/// </summary>
public static class Formatos
{
    private static readonly CultureInfo Es = new("es-ES");

    /// <summary>"Viernes 13 de noviembre" (título de E-02 y E-99)</summary>
    public static string FechaLarga(DateOnly fecha) =>
        Capitalizar(fecha.ToString("dddd d 'de' MMMM", Es));

    /// <summary>"Vie 13/11" (tabla de E-04)</summary>
    public static string FechaCorta(DateOnly fecha) =>
        Capitalizar(fecha.ToString("ddd", Es).TrimEnd('.')) + " " + fecha.ToString("dd/MM", Es);

    /// <summary>"13/11/2026" (campos de fecha)</summary>
    public static string FechaNumerica(DateOnly fecha) => fecha.ToString("dd/MM/yyyy", Es);

    /// <summary>"01:00"</summary>
    public static string Hora(DateTime momento) => momento.ToString("HH:mm", Es);

    /// <summary>"01:00 – 02:00"</summary>
    public static string Franja(DateTime inicio, DateTime fin) => $"{Hora(inicio)} – {Hora(fin)}";

    /// <summary>"25 €", o "12,50 €" si tiene céntimos</summary>
    public static string Precio(decimal precio) =>
        (precio % 1 == 0 ? precio.ToString("0", Es) : precio.ToString("0.00", Es)) + " €";

    /// <summary>"30 min", "1 h", "2 h", "5 h"</summary>
    public static string Duracion(int minutos) =>
        minutos < 60 ? $"{minutos} min"
        : minutos % 60 == 0 ? $"{minutos / 60} h"
        : $"{minutos / 60} h {minutos % 60}";

    /// <summary>"ENCARGADO" → "encargado", "RECEPCION" → "recepción" (barra lateral)</summary>
    public static string Rol(string rol) => rol.ToUpperInvariant() switch
    {
        "ENCARGADO" => "encargado",
        "RECEPCION" => "recepción",
        _ => rol.ToLowerInvariant(),
    };

    /// <summary>"CONFIRMADA" → "Confirmada"</summary>
    public static string Estado(string estado) => Capitalizar(estado.ToLowerInvariant());

    /// <summary>"TELEFONO" → "Teléfono", "PRESENCIAL" → "Presencial", "APP" → "App"</summary>
    public static string Origen(string origen) => origen.ToUpperInvariant() switch
    {
        "TELEFONO" => "Teléfono",
        "PRESENCIAL" => "Presencial",
        "APP" => "App",
        _ => origen,
    };

    /// <summary>"670777808" → "670 777 808"</summary>
    public static string Telefono(string? telefono)
    {
        if (string.IsNullOrWhiteSpace(telefono)) return "—";
        var t = telefono.Replace(" ", "");
        return t.Length == 9 ? $"{t[..3]} {t[3..6]} {t[6..]}" : t;
    }

    /// <summary>
    /// La "noche" a la que pertenece una hora: las reservas de 00:00 a 04:00
    /// son de la noche del día anterior (el estudio abre de 19:00 a 04:00).
    /// </summary>
    public static DateOnly Jornada(DateTime momento) =>
        DateOnly.FromDateTime(momento.Hour < 5 ? momento.AddDays(-1) : momento);

    private static string Capitalizar(string texto) =>
        string.IsNullOrEmpty(texto) ? texto : char.ToUpper(texto[0], Es) + texto[1..];
}
