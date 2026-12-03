package cat.l808.app.ui.auth;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.EmailRequest;
import cat.l808.app.model.Mensaje;
import cat.l808.app.ui.comun.EstadoUi;

/**
 * ViewModel de M-15. Pide a la API que envíe el código de 6 cifras al email.
 * También lo usa M-16 para «Reenviar código».
 */
public class RecuperarViewModel extends ViewModel {

    private final MutableLiveData<EstadoUi<Mensaje>> estado = new MutableLiveData<>();

    public LiveData<EstadoUi<Mensaje>> getEstado() {
        return estado;
    }

    /** POST /api/clientes/password/olvidada. Responde lo mismo tenga cuenta o no el email. */
    public void enviarCodigo(String email) {
        estado.setValue(EstadoUi.cargando());

        ApiClient.api().olvidada(new EmailRequest(email)).enqueue(new ApiCallback<Mensaje>() {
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

    /**
     * Borra el estado después de cambiar de pantalla.
     * Si no, al volver atrás desde M-16 se vería otra vez el «éxito» y se abriría M-16 de nuevo.
     */
    public void olvidarEstado() {
        estado.setValue(null);
    }
}
