package cat.l808.app.ui.comun;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import java.util.Map;

import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;

/**
 * ViewModel de M-99. Su único trabajo: preguntar a la API si ya responde (GET /api/salud).
 */
public class SinConexionViewModel extends ViewModel {

    private final MutableLiveData<EstadoUi<Boolean>> estado = new MutableLiveData<>();

    public LiveData<EstadoUi<Boolean>> getEstado() {
        return estado;
    }

    public void reintentar() {
        estado.setValue(EstadoUi.cargando());
        ApiClient.api().salud().enqueue(new ApiCallback<Map<String, String>>() {
            @Override
            public void onOk(Map<String, String> datos) {
                estado.setValue(EstadoUi.exito(true));
            }

            @Override
            public void onError(ApiError error) {
                estado.setValue(EstadoUi.error(error));
            }
        });
    }
}
