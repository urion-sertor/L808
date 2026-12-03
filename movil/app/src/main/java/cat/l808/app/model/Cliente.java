package cat.l808.app.model;

/**
 * Datos de un cliente, tal y como los devuelve la API (GET /api/clientes/me).
 * Los nombres de las variables son IGUALES que en el JSON para que Gson los rellene solo.
 */
public class Cliente {
    public int id_cliente;
    public String nombre_artistico;
    public String nombre_completo;   // puede ser null
    public String email;
    public String telefono;          // puede ser null
    public String avatar_color;      // por ejemplo "#12D3A0"
    public String avatar_url;        // ruta de la foto, o null si no tiene foto
    public String fecha_registro;
    public int sesiones_hechas;
}
