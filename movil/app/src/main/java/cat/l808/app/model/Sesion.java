package cat.l808.app.model;

/** Respuesta del login y del registro: el token y los datos del cliente. */
public class Sesion {
    public String access_token;
    public String token_type;
    public Cliente cliente;
}
