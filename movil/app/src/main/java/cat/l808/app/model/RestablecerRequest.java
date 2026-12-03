package cat.l808.app.model;

/** Lo que se envía a POST /api/clientes/password/restablecer (M-16). */
public class RestablecerRequest {
    public String email;
    public String codigo;
    public String password_nueva;

    public RestablecerRequest(String email, String codigo, String passwordNueva) {
        this.email = email;
        this.codigo = codigo;
        this.password_nueva = passwordNueva;
    }
}
