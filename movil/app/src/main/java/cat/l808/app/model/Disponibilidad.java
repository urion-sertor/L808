package cat.l808.app.model;

import java.util.List;

/** Respuesta de GET /api/reservas/disponibilidad: las franjas de un día para un servicio. */
public class Disponibilidad {
    public String fecha;
    public Servicio servicio;
    public List<Franja> franjas;
    public boolean cerrado;   // true si ese día el estudio está cerrado (festivo)
    public String motivo;     // por ejemplo "Nochebuena" (solo si cerrado es true)
}
