package cat.l808.app.ui.auth;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.RegistroRequest;
import cat.l808.app.model.Sesion;
import cat.l808.app.sesion.SesionManager;
import cat.l808.app.ui.comun.EstadoUi;

/**
 * ViewModel de M-02. Crea la cuenta y, si va bien, guarda la sesión (el registro ya devuelve el token).
 */
public class RegistroViewModel extends ViewModel {

    private final MutableLiveData<EstadoUi<Sesion>> estado = new MutableLiveData<>();

    public LiveData<EstadoUi<Sesion>> getEstado() {
        return estado;
    }

    /** POST /api/clientes/registro. El teléfono puede ir null (es opcional). */
    public void crearCuenta(String nombre, String email, String telefono, String password) {
        estado.setValue(EstadoUi.cargando());

        RegistroRequest datos = new RegistroRequest(nombre, email, telefono, password);
        ApiClient.api().registro(datos).enqueue(new ApiCallback<Sesion>() {
            @Override
            public void onOk(Sesion sesion) {
                // CA2: se guarda el token del registro y se entra sin pasar por el login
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
