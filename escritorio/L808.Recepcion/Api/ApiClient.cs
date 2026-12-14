using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using L808.Recepcion.Modelos;

namespace L808.Recepcion.Api;

/// <summary>
/// Todas las llamadas a la API pasan por aquí.
/// - Hay un único HttpClient para toda la app (crear uno por petición agota las conexiones).
/// - Si hay token, se envía solo en cada petición (Authorization: Bearer ...).
/// - Si la respuesta no es 2xx lanza ApiException con el "detail" de la API.
/// - Si no hay conexión, hay timeout o la API responde 503, lanza SinConexionException.
/// Uso: var agenda = await ApiClient.Instancia.AgendaAsync(fecha);
/// </summary>
public class ApiClient
{
    public static ApiClient Instancia { get; } = new ApiClient();

    private readonly HttpClient _http;

    /// <summary>JSON en snake_case, como lo usa la API (id_servicio, access_token...).</summary>
    public static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private ApiClient()
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(ApiConfig.BaseUrl),
            Timeout = TimeSpan.FromSeconds(ApiConfig.TimeoutSegundos),
        };
    }

    /// <summary>El token de la sesión actual. Lo pone y lo quita SesionManager.</summary>
    public string? Token
    {
        get => _http.DefaultRequestHeaders.Authorization?.Parameter;
        set => _http.DefaultRequestHeaders.Authorization =
            string.IsNullOrEmpty(value) ? null : new AuthenticationHeaderValue("Bearer", value);
    }

    // ================================================================ trabajadores (Enrique)

    /// <summary>POST /api/trabajadores/login (E-01)</summary>
    public Task<SesionTrabajador> LoginAsync(string usuario, string password) =>
        EnviarAsync<SesionTrabajador>(HttpMethod.Post, "/api/trabajadores/login", new { usuario, password });

    /// <summary>GET /api/trabajadores/me (barra lateral y comprobar la sesión guardada)</summary>
    public Task<Trabajador> MeAsync() =>
        EnviarAsync<Trabajador>(HttpMethod.Get, "/api/trabajadores/me");

    // ================================================================ agenda (Oriol)

    /// <summary>GET /api/agenda?fecha=AAAA-MM-DD (E-02 y panel "Ocupado ese día" de E-03)</summary>
    public Task<AgendaDia> AgendaAsync(DateOnly fecha) =>
        EnviarAsync<AgendaDia>(HttpMethod.Get, $"/api/agenda?fecha={Fecha(fecha)}");

    /// <summary>GET /api/agenda/buscar (E-04). Los parámetros null no se envían.</summary>
    public Task<List<AgendaReserva>> BuscarAsync(string? cliente, DateOnly? desde, DateOnly? hasta, string? estado)
    {
        var filtros = new List<string>();
        if (!string.IsNullOrWhiteSpace(cliente)) filtros.Add("cliente=" + Uri.EscapeDataString(cliente.Trim()));
        if (desde is not null) filtros.Add("desde=" + Fecha(desde.Value));
        if (hasta is not null) filtros.Add("hasta=" + Fecha(hasta.Value));
        if (!string.IsNullOrWhiteSpace(estado)) filtros.Add("estado=" + estado);
        var url = "/api/agenda/buscar" + (filtros.Count > 0 ? "?" + string.Join("&", filtros) : "");
        return EnviarAsync<List<AgendaReserva>>(HttpMethod.Get, url);
    }

    /// <summary>GET /api/agenda/clientes?q= (buscador de clientes de E-03)</summary>
    public Task<List<ClienteResumen>> BuscarClientesAsync(string q) =>
        EnviarAsync<List<ClienteResumen>>(HttpMethod.Get, "/api/agenda/clientes?q=" + Uri.EscapeDataString(q.Trim()));

    /// <summary>POST /api/agenda/reservas (E-03)</summary>
    public Task<AgendaReserva> CrearReservaAsync(NuevaReserva r) =>
        EnviarAsync<AgendaReserva>(HttpMethod.Post, "/api/agenda/reservas", r);

    /// <summary>PATCH /api/agenda/reservas/{codigo}/realizada (E-02)</summary>
    public Task<AgendaReserva> MarcarRealizadaAsync(string codigo) =>
        EnviarAsync<AgendaReserva>(HttpMethod.Patch, $"/api/agenda/reservas/{Uri.EscapeDataString(codigo)}/realizada");

    /// <summary>PATCH /api/agenda/reservas/{codigo}/cancelar (E-02 y E-04)</summary>
    public Task<AgendaReserva> CancelarAsync(string codigo) =>
        EnviarAsync<AgendaReserva>(HttpMethod.Patch, $"/api/agenda/reservas/{Uri.EscapeDataString(codigo)}/cancelar");

    /// <summary>PATCH /api/agenda/reservas/{codigo}/mover (E-02b)</summary>
    public Task<AgendaReserva> MoverAsync(string codigo, DateTime inicio) =>
        EnviarAsync<AgendaReserva>(
            HttpMethod.Patch,
            $"/api/agenda/reservas/{Uri.EscapeDataString(codigo)}/mover",
            new { inicio = DateTime.SpecifyKind(inicio, DateTimeKind.Unspecified) });

    /// <summary>GET /api/reservas/disponibilidad (horas libres de E-03)</summary>
    public Task<Disponibilidad> DisponibilidadAsync(DateOnly fecha, int idServicio) =>
        EnviarAsync<Disponibilidad>(HttpMethod.Get, $"/api/reservas/disponibilidad?fecha={Fecha(fecha)}&id_servicio={idServicio}");

    // ================================================================ servicios (Enrique)

    /// <summary>GET /api/servicios: solo los visibles en la app (desplegable de E-03)</summary>
    public Task<List<Servicio>> ServiciosActivosAsync() =>
        EnviarAsync<List<Servicio>>(HttpMethod.Get, "/api/servicios");

    /// <summary>GET /api/servicios/gestion: todos, también los desactivados (E-05)</summary>
    public Task<List<Servicio>> ServiciosGestionAsync() =>
        EnviarAsync<List<Servicio>>(HttpMethod.Get, "/api/servicios/gestion");

    /// <summary>POST /api/servicios (E-06)</summary>
    public Task<Servicio> CrearServicioAsync(ServicioEntrada s) =>
        EnviarAsync<Servicio>(HttpMethod.Post, "/api/servicios", s);

    /// <summary>PUT /api/servicios/{id} (E-06b)</summary>
    public Task<Servicio> EditarServicioAsync(int id, ServicioEntrada s) =>
        EnviarAsync<Servicio>(HttpMethod.Put, $"/api/servicios/{id}", s);

    /// <summary>PATCH /api/servicios/{id}/visibilidad (interruptor "Visible en la app" de E-05)</summary>
    public Task<Servicio> VisibilidadAsync(int id, bool activo) =>
        EnviarAsync<Servicio>(HttpMethod.Patch, $"/api/servicios/{id}/visibilidad", new { activo_app = activo });

    // ================================================================ días cerrados (Enrique · E-07)

    /// <summary>GET /api/dias-cerrados?desde=: próximos días cerrados</summary>
    public Task<List<DiaCerrado>> DiasCerradosAsync(DateOnly? desde = null) =>
        EnviarAsync<List<DiaCerrado>>(HttpMethod.Get,
            "/api/dias-cerrados" + (desde is null ? "" : "?desde=" + Fecha(desde.Value)));

    /// <summary>POST /api/dias-cerrados: cerrar una noche</summary>
    public Task<DiaCerrado> CerrarDiaAsync(DateOnly fecha, string motivo) =>
        EnviarAsync<DiaCerrado>(HttpMethod.Post, "/api/dias-cerrados", new { fecha = Fecha(fecha), motivo });

    /// <summary>DELETE /api/dias-cerrados/{fecha}: volver a abrirla</summary>
    public Task<Mensaje> AbrirDiaAsync(DateOnly fecha) =>
        EnviarAsync<Mensaje>(HttpMethod.Delete, "/api/dias-cerrados/" + Fecha(fecha));

    // ================================================================ sistema

    /// <summary>GET /api/salud: true si la API y la base de datos responden (botón Reintentar de E-99).</summary>
    public async Task<bool> SaludAsync()
    {
        if (ApiConfig.UsarMocks) return true;   // en modo mocks no hay API que comprobar

        try
        {
            using var respuesta = await _http.GetAsync("/api/salud");
            return respuesta.IsSuccessStatusCode;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }

    // ================================================================ parte común

    /// <summary>Envía la petición, comprueba la respuesta y convierte el JSON en el tipo T.</summary>
    private async Task<T> EnviarAsync<T>(HttpMethod metodo, string url, object? cuerpo = null)
    {
        // Modo mocks (SDD): respuestas de ejemplo sacadas del esquema, sin llamar a la API
        if (ApiConfig.UsarMocks)
            return await Mocks.ResponderAsync<T>(metodo, url, Json);

        using var peticion = new HttpRequestMessage(metodo, url);
        if (cuerpo is not null)
            peticion.Content = JsonContent.Create(cuerpo, cuerpo.GetType(), options: Json);

        HttpResponseMessage respuesta;
        try
        {
            respuesta = await _http.SendAsync(peticion);
        }
        catch (HttpRequestException ex)
        {
            throw new SinConexionException("Sin conexión con el servidor.", ex);
        }
        catch (TaskCanceledException ex)   // timeout
        {
            throw new SinConexionException("El servidor no responde.", ex);
        }

        using (respuesta)
        {
            if (respuesta.StatusCode == HttpStatusCode.ServiceUnavailable)
                throw new SinConexionException("La base de datos no responde.");

            if (!respuesta.IsSuccessStatusCode)
                throw await LeerErrorAsync(respuesta);

            var datos = await respuesta.Content.ReadFromJsonAsync<T>(Json);
            return datos ?? throw new ApiException(respuesta.StatusCode, "La respuesta de la API está vacía.");
        }
    }

    /// <summary>Lee {"detail": "...", "errores": [{"campo", "mensaje"}]} de una respuesta de error.</summary>
    private static async Task<ApiException> LeerErrorAsync(HttpResponseMessage respuesta)
    {
        var detail = $"Error {(int)respuesta.StatusCode}";
        var errores = new List<ErrorCampo>();
        try
        {
            using var doc = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
            var raiz = doc.RootElement;
            if (raiz.TryGetProperty("detail", out var d) && d.ValueKind == JsonValueKind.String)
                detail = d.GetString() ?? detail;
            if (raiz.TryGetProperty("errores", out var lista) && lista.ValueKind == JsonValueKind.Array)
                errores = lista.Deserialize<List<ErrorCampo>>(Json) ?? errores;
        }
        catch (JsonException)
        {
            // La respuesta no era JSON: nos quedamos con "Error 500", etc.
        }
        // 500 u otro 5xx: fallo interno de la API. Mensaje común de la constitución.
        if ((int)respuesta.StatusCode >= 500)
            detail = "Ha fallado algo en el servidor. Inténtalo de nuevo.";

        return new ApiException(respuesta.StatusCode, detail, errores);
    }

    private static string Fecha(DateOnly fecha) => fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
