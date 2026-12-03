package cat.l808.app.api;

import com.google.gson.Gson;

import java.util.ArrayList;
import java.util.List;

import retrofit2.Response;

/**
 * Un error de la API, ya preparado para enseñarlo en pantalla.
 *
 * La API siempre responde los errores así:
 *   {"detail": "Mensaje para el usuario"}
 * y si hay campos mal rellenados, además:
 *   {"detail": "Datos no válidos", "errores": [{"campo": "email", "mensaje": "Email no válido"}]}
 */
public class ApiError {

    /** Un campo con problema: el nombre del campo y su mensaje. */
    public static class ErrorCampo {
        public String campo;
        public String mensaje;
    }

    public static final String MENSAJE_SERVIDOR = "Ha fallado algo en el servidor. Inténtalo de nuevo.";
    public static final String MENSAJE_SIN_CONEXION = "No hay conexión con el estudio.";

    public String detail;
    public List<ErrorCampo> errores = new ArrayList<>();
    public int codigo;              // código HTTP (400, 404, 409...). 0 si no hubo respuesta
    public boolean sinConexion;     // true si no se pudo hablar con la API (se muestra M-99)
    public boolean yaMostrado;      // para no abrir M-99 dos veces por el mismo error

    /** Lee el cuerpo de una respuesta de error de la API. */
    public static ApiError leer(Response<?> respuesta) {
        ApiError error = null;
        try {
            if (respuesta.errorBody() != null) {
                error = new Gson().fromJson(respuesta.errorBody().charStream(), ApiError.class);
            }
        } catch (Exception e) {
            // El cuerpo no era el JSON esperado: se queda con el mensaje genérico de abajo
        }
        if (error == null) {
            error = new ApiError();
        }
        if (error.errores == null) {
            error.errores = new ArrayList<>();
        }
        if (error.detail == null) {
            error.detail = MENSAJE_SERVIDOR;
        }
        error.codigo = respuesta.code();
        return error;
    }

    /** Error 500: un fallo inesperado de la API. */
    public static ApiError servidor(int codigo) {
        ApiError error = new ApiError();
        error.detail = MENSAJE_SERVIDOR;
        error.codigo = codigo;
        return error;
    }

    /** No hay red, la API está apagada, ha tardado demasiado o responde 503. */
    public static ApiError sinConexion() {
        ApiError error = new ApiError();
        error.detail = MENSAJE_SIN_CONEXION;
        error.sinConexion = true;
        return error;
    }

    /** Error creado por la propia app (por ejemplo, «Las contraseñas no coinciden»). */
    public static ApiError local(String campo, String mensaje) {
        ApiError error = new ApiError();
        error.detail = mensaje;
        ErrorCampo ec = new ErrorCampo();
        ec.campo = campo;
        ec.mensaje = mensaje;
        error.errores.add(ec);
        return error;
    }

    /** Devuelve el mensaje de error de un campo concreto, o null si ese campo está bien. */
    public String errorDe(String campo) {
        for (ErrorCampo e : errores) {
            if (campo.equals(e.campo)) {
                return e.mensaje;
            }
        }
        return null;
    }

    /** true si la API ha marcado algún campo concreto (se pinta bajo cada campo, no arriba). */
    public boolean tieneErroresDeCampo() {
        return !errores.isEmpty();
    }
}
