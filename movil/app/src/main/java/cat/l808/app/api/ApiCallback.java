package cat.l808.app.api;

import cat.l808.app.App;
import cat.l808.app.sesion.SesionManager;
import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

/**
 * Respuesta común a TODAS las llamadas a la API. Decide qué hacer según el código:
 *
 *   200 / 201          -> onOk(datos)
 *   401 con sesión     -> borra el token y vuelve al login (el token ha caducado)
 *   503 o sin red      -> onError con sinConexion = true (la pantalla abre M-99)
 *   500 (u otro 5xx)   -> onError con «Ha fallado algo en el servidor...»
 *   400 / 401 / 404 / 409 -> onError con el detail (y los errores por campo) de la API
 *
 * Se usa así:  api.perfil().enqueue(new ApiCallback<Cliente>() { ... });
 * enqueue hace la petición en segundo plano y luego llama a onOk / onError en el hilo de la pantalla.
 */
public abstract class ApiCallback<T> implements Callback<T> {

    /** La API ha respondido bien. */
    public abstract void onOk(T datos);

    /** La API ha respondido con un error, o no se ha podido hablar con ella. */
    public abstract void onError(ApiError error);

    @Override
    public void onResponse(Call<T> call, Response<T> respuesta) {
        int codigo = respuesta.code();

        if (respuesta.isSuccessful()) {
            onOk(respuesta.body());
        } else if (codigo == 401 && SesionManager.hayToken()) {
            // Teníamos sesión y la API ya no la acepta: token caducado (dura 2 horas)
            SesionManager.cerrarSesion();
            App.irAlLogin();
        } else if (codigo == 503) {
            onError(ApiError.sinConexion());
        } else if (codigo >= 500) {
            onError(ApiError.servidor(codigo));
        } else {
            // 400, 404, 409 y el 401 del login («Email o contraseña incorrectos.»)
            onError(ApiError.leer(respuesta));
        }
    }

    @Override
    public void onFailure(Call<T> call, Throwable t) {
        // Si la pantalla canceló la petición a propósito, no se muestra nada
        if (call.isCanceled()) {
            return;
        }
        // Sin wifi, API apagada o se ha tardado demasiado
        onError(ApiError.sinConexion());
    }
}
