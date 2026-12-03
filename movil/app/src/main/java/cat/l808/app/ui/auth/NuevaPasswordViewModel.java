package cat.l808.app.ui.auth;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.Mensaje;
import cat.l808.app.model.RestablecerRequest;
import cat.l808.app.ui.comun.EstadoUi;

/**
 * ViewModel de M-16. Envía el código y la contraseña nueva a la API.
 */
public class NuevaPasswordViewModel extends ViewModel {

    private final MutableLiveData<EstadoUi<Mensaje>> estado = new MutableLiveData<>();

    public LiveData<EstadoUi<Mensaje>> getEstado() {
        return estado;
    }

    /** POST /api/clientes/password/restablecer */
    public void cambiar(String email, String codigo, String passwordNueva) {
        estado.setValue(EstadoUi.cargando());

        RestablecerRequest datos = new RestablecerRequest(email, codigo, passwordNueva);
        ApiClient.api().restablecer(datos).enqueue(new ApiCallback<Mensaje>() {
            @Override
            public void onOk(Mensaje mensaje) {
                estado.setValue(EstadoUi.exito(mensaje));
            }

            @Override
            public void onError(ApiError error) {
                estado.setValue(EstadoUi.error(error));
            }
        });
    }

    /** Errores que comprueba la propia app antes de llamar (por ejemplo, contraseñas distintas). */
    public void errorLocal(ApiError error) {
        estado.setValue(EstadoUi.error(error));
    }
}
