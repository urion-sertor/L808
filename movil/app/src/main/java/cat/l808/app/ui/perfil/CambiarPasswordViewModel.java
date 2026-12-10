package cat.l808.app.ui.perfil;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.Mensaje;
import cat.l808.app.model.PasswordRequest;
import cat.l808.app.ui.comun.EstadoUi;

/**
 * ViewModel de M-13. Cambia la contraseña del cliente que ha iniciado sesión.
 */
public class CambiarPasswordViewModel extends ViewModel {

    private final MutableLiveData<EstadoUi<Mensaje>> estado = new MutableLiveData<>();

    public LiveData<EstadoUi<Mensaje>> getEstado() {
        return estado;
    }

    /** PUT /api/clientes/me/password */
    public void cambiar(String actual, String nueva) {
        estado.setValue(EstadoUi.cargando());

        ApiClient.api().cambiarPassword(new PasswordRequest(actual, nueva)).enqueue(new ApiCallback<Mensaje>() {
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

    /** Errores que comprueba la propia app antes de llamar (contraseñas distintas). */
    public void errorLocal(ApiError error) {
        estado.setValue(EstadoUi.error(error));
    }
}
