package cat.l808.app.model;

/** Un servicio del catálogo (GET /api/servicios). */
public class Servicio {
    public int id_servicio;
    public String nombre;
    public String descripcion;
    public int duracion_min;
    public double precio;
    public boolean activo_app;
}
