namespace L808.Recepcion.Api;

/// <summary>
/// Dónde está la API. Es el único sitio donde aparece la URL:
/// si la API se mueve a otro PC, solo se cambia aquí.
/// </summary>
public static class ApiConfig
{
    public const string BaseUrl = "http://127.0.0.1:8000";

    /// <summary>Segundos que se espera una respuesta antes de dar la API por caída (pantalla E-99).</summary>
    public const int TimeoutSegundos = 10;

    /// <summary>
    /// true = la app no llama a la API y responde con los JSON de la carpeta Mocks/
    /// (sacados de specs/api/openapi.json y de Swagger). Sirve para hacer o enseñar pantallas
    /// sin la API encendida. Para la demo y la entrega, siempre false.
    /// </summary>
    public static readonly bool UsarMocks = false;
}
