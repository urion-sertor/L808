package cat.l808.app.ui.perfil;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import java.util.Map;

import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.Cliente;
import cat.l808.app.sesion.SesionManager;
import cat.l808.app.ui.comun.EstadoUi;
import okhttp3.MediaType;
import okhttp3.MultipartBody;
import okhttp3.RequestBody;

/**
 * ViewModel de M-12. Tiene dos estados separados:
 *  - estadoGuardar: «Guardar cambios» (PATCH /api/clientes/me)
 *  - estadoFoto:    subir una foto     (PUT /api/clientes/me/avatar), que se sube nada más elegirla
 */
public class DatosAvatarViewModel extends ViewModel {

    private final MutableLiveData<EstadoUi<Cliente>> estadoGuardar = new MutableLiveData<>();
    private final MutableLiveData<EstadoUi<Cliente>> estadoFoto = new MutableLiveData<>();

    public LiveData<EstadoUi<Cliente>> getEstadoGuardar() {
        return estadoGuardar;
    }

    public LiveData<EstadoUi<Cliente>> getEstadoFoto() {
        return estadoFoto;
    }

    /**
     * CA3: envía SOLO los campos que han cambiado, por ejemplo {"telefono": "600111222"}.
     * Si se ha elegido un color, va también aquí ("avatar_color") y la API quita la foto.
     */
    public void guardar(Map<String, Object> cambios) {
        estadoGuardar.setValue(EstadoUi.cargando());

        ApiClient.api().editarPerfil(cambios).enqueue(new ApiCallback<Cliente>() {
            @Override
            public void onOk(Cliente cliente) {
                SesionManager.guardarCliente(cliente);   // CA6: los datos guardados quedan al día
                estadoGuardar.setValue(EstadoUi.exito(cliente));
            }

            @Override
            public void onError(ApiError error) {
                estadoGuardar.setValue(EstadoUi.error(error));
            }
        });
    }

    /**
     * CA4: sube la foto elegida en la galería.
     * Se envía como "multipart" (un formulario con un archivo) con el nombre de campo "foto".
     */
    public void subirFoto(byte[] bytes, String tipo) {
        estadoFoto.setValue(EstadoUi.cargando());

        RequestBody cuerpo = RequestBody.create(bytes, MediaType.parse(tipo));
        String nombreArchivo = "avatar." + tipo.replace("image/", "");   // avatar.jpeg, avatar.png...
        MultipartBody.Part foto = MultipartBody.Part.createFormData("foto", nombreArchivo, cuerpo);

        ApiClient.api().subirAvatar(foto).enqueue(new ApiCallback<Cliente>() {
            @Override
            public void onOk(Cliente cliente) {
                SesionManager.guardarCliente(cliente);
                estadoFoto.setValue(EstadoUi.exito(cliente));
            }

            @Override
            public void onError(ApiError error) {
                // Por ejemplo, 400 «La foto no puede pesar más de 2 MB.»
                estadoFoto.setValue(EstadoUi.error(error));
            }
        });
    }
}
