package cat.l808.app.api;

import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.nio.charset.StandardCharsets;

import cat.l808.app.App;
import okhttp3.Interceptor;
import okhttp3.MediaType;
import okhttp3.Protocol;
import okhttp3.Request;
import okhttp3.Response;
import okhttp3.ResponseBody;

/**
 * Mocks: cuando ApiConfig.USAR_MOCKS es true, esta clase "se hace pasar" por la API.
 * Intercepta cada petición y, en vez de enviarla, responde con un JSON de ejemplo de assets/mocks/.
 * Esos JSON están copiados del esquema de la API (specs/api/openapi.json) con los datos de l808.sql.
 *
 * Sirve para hacer y probar pantallas sin tener la API encendida.
 */
public class MockInterceptor implements Interceptor {

    /** Tiempo de espera falso, para que se vea el estado CARGANDO como con la API de verdad. */
    private static final int ESPERA_MS = 600;

    @Override
    public Response intercept(Chain chain) throws IOException {
        Request peticion = chain.request();
        String metodo = peticion.method();                    // "GET", "POST"...
        String ruta = peticion.url().encodedPath();           // "/api/servicios"
        String tipo = peticion.url().queryParameter("tipo");  // solo en /api/reservas/mias

        String archivo = elegirArchivo(metodo, ruta, tipo);

        try {
            Thread.sleep(ESPERA_MS);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
        }

        // Si no hay JSON para esa petición, se responde 404 con un detail, como haría la API
        if (archivo == null) {
            return respuesta(peticion, 404, "{\"detail\": \"No hay mock para " + metodo + " " + ruta + "\"}");
        }

        // Los POST que crean algo responden 201, como la API
        int codigo = 200;
        if (metodo.equals("POST") && (ruta.endsWith("/registro") || ruta.equals("/api/reservas"))) {
            codigo = 201;
        }
        return respuesta(peticion, codigo, leerAsset("mocks/" + archivo));
    }

    /** Qué archivo de assets/mocks/ corresponde a cada petición. */
    private String elegirArchivo(String metodo, String ruta, String tipo) {
        if (ruta.equals("/api/salud")) return "salud.json";

        // Cuenta del cliente
        if (ruta.equals("/api/clientes/login")) return "sesion.json";
        if (ruta.equals("/api/clientes/registro")) return "sesion.json";
        if (ruta.equals("/api/clientes/me")) return "cliente.json";            // GET y PATCH
        if (ruta.equals("/api/clientes/me/avatar")) return "cliente.json";     // PUT y DELETE
        if (ruta.equals("/api/clientes/me/password")) return "mensaje_password.json";
        if (ruta.equals("/api/clientes/password/olvidada")) return "mensaje_olvidada.json";
        if (ruta.equals("/api/clientes/password/restablecer")) return "mensaje_restablecer.json";

        // Catálogo
        if (ruta.equals("/api/servicios")) return "servicios.json";
        if (ruta.startsWith("/api/servicios/")) return "servicio.json";

        // Reservas
        if (ruta.equals("/api/reservas/disponibilidad")) return "disponibilidad.json";
        if (ruta.equals("/api/reservas/mias")) {
            return "historial".equals(tipo) ? "mias_historial.json" : "mias_proximas.json";
        }
        if (ruta.equals("/api/reservas") && metodo.equals("POST")) return "reserva.json";
        if (ruta.endsWith("/cancelar")) return "reserva_cancelada.json";
        if (ruta.startsWith("/api/reservas/")) return "reserva.json";

        return null;
    }

    /** Monta una respuesta HTTP falsa con el código y el JSON indicados. */
    private Response respuesta(Request peticion, int codigo, String json) {
        return new Response.Builder()
                .request(peticion)
                .protocol(Protocol.HTTP_1_1)
                .code(codigo)
                .message("Mock")
                .body(ResponseBody.create(json, MediaType.get("application/json; charset=utf-8")))
                .build();
    }

    /** Lee un archivo de la carpeta assets como texto. */
    private String leerAsset(String ruta) throws IOException {
        try (InputStream entrada = App.contexto().getAssets().open(ruta)) {
            ByteArrayOutputStream salida = new ByteArrayOutputStream();
            byte[] trozo = new byte[4096];
            int leidos;
            while ((leidos = entrada.read(trozo)) != -1) {
                salida.write(trozo, 0, leidos);
            }
            return salida.toString(StandardCharsets.UTF_8.name());
        }
    }
}
