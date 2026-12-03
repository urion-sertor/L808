package cat.l808.app.model;

/** Lo que se envía a PUT /api/clientes/me/password (M-13). */
public class PasswordRequest {
    public String password_actual;
    public String password_nueva;

    public PasswordRequest(String actual, String nueva) {
        this.password_actual = actual;
        this.password_nueva = nueva;
    }
}
