package cat.l808.app.model;

/** Lo que se envía a POST /api/clientes/registro. El teléfono es opcional (puede ir null). */
public class RegistroRequest {
    public String nombre_artistico;
    public String email;
    public String telefono;
    public String password;

    public RegistroRequest(String nombreArtistico, String email, String telefono, String password) {
        this.nombre_artistico = nombreArtistico;
        this.email = email;
        this.telefono = telefono;
        this.password = password;
    }
}
