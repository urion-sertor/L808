package cat.l808.app.model;

/** Lo que se envía a POST /api/clientes/login. */
public class LoginRequest {
    public String email;
    public String password;

    public LoginRequest(String email, String password) {
        this.email = email;
        this.password = password;
    }
}
