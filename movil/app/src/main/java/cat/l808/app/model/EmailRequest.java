package cat.l808.app.model;

/** Lo que se envía a POST /api/clientes/password/olvidada (M-15). */
public class EmailRequest {
    public String email;

    public EmailRequest(String email) {
        this.email = email;
    }
}
