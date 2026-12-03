package cat.l808.app.model;

/** Lo que se envía a POST /api/reservas (M-05): qué servicio y a qué hora empieza. */
public class ReservaRequest {
    public int id_servicio;
    public String inicio;   // "2026-11-14T01:00:00"

    public ReservaRequest(int idServicio, String inicio) {
        this.id_servicio = idServicio;
        this.inicio = inicio;
    }
}
