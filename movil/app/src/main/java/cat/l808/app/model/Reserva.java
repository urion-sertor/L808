package cat.l808.app.model;

/** Una reserva del cliente (POST /api/reservas, GET /api/reservas/mias...). */
public class Reserva {
    public String codigo_reserva;   // por ejemplo "L808-A034"
    public Servicio servicio;       // solo trae id_servicio, nombre y duracion_min
    public String inicio;           // "2026-11-14T01:00:00"
    public String fin;
    public double precio;
    public String estado;           // CONFIRMADA, REALIZADA o CANCELADA
    public String origen;           // APP, TELEFONO o PRESENCIAL
    public String creada_en;
}
