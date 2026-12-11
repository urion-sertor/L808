using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace L808.Recepcion.Api;

/// <summary>
/// Respuestas simuladas para cuando ApiConfig.UsarMocks = true (T-E12 · SDD).
///
/// Cada petición se traduce a un archivo de la carpeta Mocks/ que hay junto al .exe:
///   GET  /api/agenda?fecha=2026-11-13        → Mocks/GET_agenda.json
///   GET  /api/servicios/gestion              → Mocks/GET_servicios_gestion.json
///   PATCH /api/agenda/reservas/L808-A034/mover → Mocks/PATCH_agenda_reservas_{codigo}_mover.json
/// Los códigos, números y fechas de la ruta se cambian por {codigo}, {id} y {fecha}.
/// Los JSON se copiaron de las respuestas reales de la API (Swagger), así que tienen
/// exactamente el formato de specs/api/openapi.json.
/// </summary>
public static class Mocks
{
    private static readonly string Carpeta = Path.Combine(AppContext.BaseDirectory, "Mocks");

    public static async Task<T> ResponderAsync<T>(HttpMethod metodo, string url, JsonSerializerOptions json)
    {
        await Task.Delay(400);   // simula la espera de la red, para ver el estado "Cargando…"

        var archivo = Path.Combine(Carpeta, NombreArchivo(metodo, url));
        if (!File.Exists(archivo))
            throw new ApiException(HttpStatusCode.NotFound,
                $"Modo mocks: no hay respuesta de ejemplo para {metodo} {url} ({Path.GetFileName(archivo)}).");

        await using var lectura = File.OpenRead(archivo);
        var datos = await JsonSerializer.DeserializeAsync<T>(lectura, json);
        return datos ?? throw new ApiException(HttpStatusCode.OK, "El mock está vacío.");
    }

    /// <summary>"GET /api/agenda/reservas/L808-A034/mover?x=1" → "GET_agenda_reservas_{codigo}_mover.json"</summary>
    public static string NombreArchivo(HttpMethod metodo, string url)
    {
        var ruta = url.Split('?')[0].Replace("/api/", "").Trim('/');
        var partes = ruta.Split('/').Select(p =>
            Regex.IsMatch(p, @"^L808-", RegexOptions.IgnoreCase) ? "{codigo}"
            : Regex.IsMatch(p, @"^\d{4}-\d{2}-\d{2}$") ? "{fecha}"
            : Regex.IsMatch(p, @"^\d+$") ? "{id}"
            : p);
        return $"{metodo.Method}_{string.Join("_", partes).Replace('-', '_')}.json";
    }
}
