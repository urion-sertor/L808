package cat.l808.app.ui.auth;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.LoginRequest;
import cat.l808.app.model.Sesion;
import cat.l808.app.sesion.SesionManager;
import cat.l808.app.ui.comun.EstadoUi;

/**
 * ViewModel de M-01. Hace la llamada de login y publica el estado para que la pantalla lo pinte.
 */
public class LoginViewModel extends ViewModel {

    private final MutableLiveData<EstadoUi<Sesion>> estado = new MutableLiveData<>();

    public LiveData<EstadoUi<Sesion>> getEstado() {
        return estado;
    }

    /** POST /api/clientes/login */
    public void entrar(String email, String password) {
        estado.setValue(EstadoUi.cargando());

        ApiClient.api().login(new LoginRequest(email, password)).enqueue(new ApiCallback<Sesion>() {
            @Override
            public void onOk(Sesion sesion) {
                // Se guarda el token (cifrado) y los datos del cliente para el resto de pantallas
                SesionManager.guardarSesion(sesion.access_token, sesion.cliente);
                estado.setValue(EstadoUi.exito(sesion));
            }

            @Override
            public void onError(ApiError error) {
                estado.setValue(EstadoUi.error(error));
            }
        });
    }
}
