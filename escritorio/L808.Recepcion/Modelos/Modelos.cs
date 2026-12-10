namespace L808.Recepcion.Modelos;

// Clases que reflejan los JSON de la API.
// Los nombres van en PascalCase (IdTrabajador) y el ApiClient los convierte
// automáticamente a snake_case (id_trabajador), así que no hace falta [JsonPropertyName].

// ------------------------------------------------------------------ trabajadores y sesión

public class Trabajador
{
    public int IdTrabajador { get; set; }
    public string Nombre { get; set; } = "";
    public string Usuario { get; set; } = "";
    public string Rol { get; set; } = "";          // "ENCARGADO" o "RECEPCION"
}

public class SesionTrabajador
{
    public string AccessToken { get; set; } = "";
    public string TokenType { get; set; } = "bearer";
    public Trabajador Trabajador { get; set; } = new();
}

// ------------------------------------------------------------------ servicios

public class Servicio
{
    public int IdServicio { get; set; }
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public int DuracionMin { get; set; }
    public decimal Precio { get; set; }
    public bool ActivoApp { get; set; }
}

/// <summary>Lo que se envía al crear (POST) o editar (PUT) un servicio.</summary>
public class ServicioEntrada
{
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public int? DuracionMin { get; set; }      // null = no se ha elegido (la API lo marca como obligatorio)
    public decimal? Precio { get; set; }       // null = vacío o no es un número
    public bool ActivoApp { get; set; } = true;
}

// ------------------------------------------------------------------ agenda y reservas

public class ServicioAgenda
{
    public int IdServicio { get; set; }
    public string Nombre { get; set; } = "";
    public int DuracionMin { get; set; }
}

public class ClienteAgenda
{
    public int IdCliente { get; set; }
    public string NombreArtistico { get; set; } = "";
    public string? Telefono { get; set; }
}

public class TrabajadorResumen
{
    public int IdTrabajador { get; set; }
    public string Nombre { get; set; } = "";
}

public class AgendaReserva
{
    public string CodigoReserva { get; set; } = "";
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public string Estado { get; set; } = "";       // CONFIRMADA, REALIZADA o CANCELADA
    public string Origen { get; set; } = "";       // APP, TELEFONO o PRESENCIAL
    public decimal Precio { get; set; }
    public ServicioAgenda Servicio { get; set; } = new();
    public ClienteAgenda Cliente { get; set; } = new();
    public TrabajadorResumen? RegistradaPor { get; set; }   // null = la hizo el cliente desde la app
}

public class AgendaDia
{
    public DateOnly Fecha { get; set; }
    public bool Cerrado { get; set; }
    public string? Motivo { get; set; }
    public List<AgendaReserva> Reservas { get; set; } = new();
}

/// <summary>Un cliente del buscador de E-03 (GET /api/agenda/clientes?q=).</summary>
public class ClienteResumen
{
    public int IdCliente { get; set; }
    public string NombreArtistico { get; set; } = "";
    public string? NombreCompleto { get; set; }
    public string? Telefono { get; set; }
    public string Email { get; set; } = "";
}

/// <summary>Lo que se envía en POST /api/agenda/reservas (E-03).</summary>
public class NuevaReserva
{
    public int IdServicio { get; set; }
    public DateTime Inicio { get; set; }
    public string Origen { get; set; } = "TELEFONO";   // TELEFONO o PRESENCIAL
    public int? IdCliente { get; set; }                // si se eligió de la lista
    public string? Telefono { get; set; }              // si se escribió un número
}

// ------------------------------------------------------------------ disponibilidad

public class ServicioDisponibilidad
{
    public int IdServicio { get; set; }
    public string Nombre { get; set; } = "";
    public int DuracionMin { get; set; }
    public decimal Precio { get; set; }
}

public class Franja
{
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public bool Libre { get; set; }
}

public class Disponibilidad
{
    public DateOnly Fecha { get; set; }
    public bool Cerrado { get; set; }
    public string? Motivo { get; set; }
    public ServicioDisponibilidad Servicio { get; set; } = new();
    public List<Franja> Franjas { get; set; } = new();
}

// ------------------------------------------------------------------ días cerrados (E-07)

public class DiaCerrado
{
    public DateOnly Fecha { get; set; }
    public string Motivo { get; set; } = "";
    public TrabajadorResumen CerradoPor { get; set; } = new();
}

/// <summary>Respuesta con solo un mensaje: {"detail": "..."}</summary>
public class Mensaje
{
    public string Detail { get; set; } = "";
}
