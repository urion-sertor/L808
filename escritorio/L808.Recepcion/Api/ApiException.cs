using System.Net;

namespace L808.Recepcion.Api;

/// <summary>Un campo con error, tal como lo devuelve la API en la lista "errores".</summary>
public class ErrorCampo
{
    public string Campo { get; set; } = "";
    public string Mensaje { get; set; } = "";
}

/// <summary>
/// La API ha respondido, pero con un error (400, 401, 404, 409...).
/// Detail es el mensaje en castellano que hay que enseñar al usuario tal cual.
/// </summary>
public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public string Detail { get; }
    public List<ErrorCampo> Errores { get; }

    public ApiException(HttpStatusCode statusCode, string detail, List<ErrorCampo>? errores = null)
        : base(detail)
    {
        StatusCode = statusCode;
        Detail = detail;
        Errores = errores ?? new List<ErrorCampo>();
    }

    /// <summary>401: el token falta, no vale o ha caducado (a las 2 horas).</summary>
    public bool EsSesionCaducada => StatusCode == HttpStatusCode.Unauthorized;

    /// <summary>Devuelve el mensaje del campo indicado, o null si ese campo no tiene error.</summary>
    public string? ErrorDe(string campo) =>
        Errores.FirstOrDefault(e => e.Campo == campo)?.Mensaje;
}

/// <summary>
/// No se ha podido hablar con la API: está apagada, no hay red, ha tardado demasiado
/// o la base de datos no responde (503). FormPrincipal la captura y muestra E-99.
/// </summary>
public class SinConexionException : Exception
{
    public SinConexionException(string mensaje, Exception? causa = null) : base(mensaje, causa) { }
}
