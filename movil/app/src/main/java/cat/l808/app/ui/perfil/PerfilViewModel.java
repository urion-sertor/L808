package cat.l808.app.ui.perfil;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.Cliente;
import cat.l808.app.sesion.SesionManager;
import cat.l808.app.ui.comun.EstadoUi;

/**
 * ViewModel de M-11. Es el EJEMPLO de MVVM que copian las demás pantallas con datos:
 *
 *  1. El Fragment llama a cargar().
 *  2. El ViewModel publica CARGANDO y hace la llamada con enqueue (en segundo plano).
 *  3. Cuando la API responde, publica EXITO con los datos, o ERROR con el motivo.
 *  4. El Fragment, que está observando "estado", pinta lo que toque.
 *
 * El ViewModel sobrevive a los giros de pantalla, así que no se repite la llamada sin motivo.
 */
public class PerfilViewModel extends ViewModel {

    private final MutableLiveData<EstadoUi<Cliente>> estado = new MutableLiveData<>();

    public LiveData<EstadoUi<Cliente>> getEstado() {
        return estado;
    }

    /** GET /api/clientes/me */
    public void cargar() {
        estado.setValue(EstadoUi.cargando());

        ApiClient.api().perfil().enqueue(new ApiCallback<Cliente>() {
            @Override
            public void onOk(Cliente cliente) {
                SesionManager.guardarCliente(cliente);   // los datos guardados quedan al día
                estado.setValue(EstadoUi.exito(cliente));
            }

            @Override
            public void onError(ApiError error) {
                estado.setValue(EstadoUi.error(error));
            }
        });
    }

    /** CA3: borra el token y los datos guardados. */
    public void cerrarSesion() {
        SesionManager.cerrarSesion();
    }
}
