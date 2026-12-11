using System.Text.Json;
using L808.Recepcion.Api;
using L808.Recepcion.Modelos;

namespace L808.Recepcion.Sesion;

/// <summary>
/// Guarda quién ha iniciado sesión y su token.
/// - Siempre en memoria mientras la app está abierta.
/// - Si se marca "Mantener la sesión en este ordenador", también en
///   %AppData%\L808\sesion.json, para no pedir el login al volver a abrir la app.
/// El token caduca a los 120 minutos igualmente (lo decide la API).
/// </summary>
public static class SesionManager
{
    private static readonly string Carpeta =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "L808");

    private static readonly string Archivo = Path.Combine(Carpeta, "sesion.json");

    /// <summary>El trabajador que ha iniciado sesión (null si nadie).</summary>
    public static Trabajador? Trabajador { get; private set; }

    public static bool HaySesion => !string.IsNullOrEmpty(ApiClient.Instancia.Token);

    /// <summary>Se llama después de un login correcto.</summary>
    public static void Iniciar(SesionTrabajador sesion, bool mantener)
    {
        ApiClient.Instancia.Token = sesion.AccessToken;
        Trabajador = sesion.Trabajador;

        if (mantener)
            GuardarToken(sesion.AccessToken);
        else
            BorrarArchivo();
    }

    /// <summary>Actualiza los datos del trabajador (después de GET /api/trabajadores/me).</summary>
    public static void ActualizarTrabajador(Trabajador trabajador) => Trabajador = trabajador;

    /// <summary>
    /// Si hay un token guardado en el archivo, lo carga en ApiClient.
    /// Devuelve true si había uno. Luego hay que comprobar que sigue valiendo con MeAsync().
    /// </summary>
    public static bool CargarTokenGuardado()
    {
        try
        {
            if (!File.Exists(Archivo)) return false;
            var datos = JsonSerializer.Deserialize<SesionGuardada>(File.ReadAllText(Archivo));
            if (string.IsNullOrEmpty(datos?.Token)) return false;
            ApiClient.Instancia.Token = datos.Token;
            return true;
        }
        catch (Exception)   // archivo dañado o sin permisos: como si no existiera
        {
            BorrarArchivo();
            return false;
        }
    }

    /// <summary>Cerrar sesión o sesión caducada: se borra todo.</summary>
    public static void Cerrar()
    {
        ApiClient.Instancia.Token = null;
        Trabajador = null;
        BorrarArchivo();
    }

    private static void GuardarToken(string token)
    {
        try
        {
            Directory.CreateDirectory(Carpeta);
            File.WriteAllText(Archivo, JsonSerializer.Serialize(new SesionGuardada { Token = token }));
        }
        catch (Exception)
        {
            // Si no se puede escribir, simplemente no se mantiene la sesión.
        }
    }

    private static void BorrarArchivo()
    {
        try { if (File.Exists(Archivo)) File.Delete(Archivo); }
        catch (Exception) { /* no es grave */ }
    }

    private class SesionGuardada
    {
        public string Token { get; set; } = "";
    }
}
