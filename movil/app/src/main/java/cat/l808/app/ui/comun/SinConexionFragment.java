package cat.l808.app.ui.comun;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.ProgressBar;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.ViewModelProvider;

import cat.l808.app.R;
import cat.l808.app.api.ApiError;

/**
 * M-99 · Sin conexión. Se abre encima de cualquier pantalla cuando la API no responde.
 * «Reintentar» llama a GET /api/salud: si responde, se vuelve a la pantalla anterior,
 * que se crea de nuevo y repite su carga. Si no, se queda aquí.
 */
public class SinConexionFragment extends Fragment {

    /**
     * Las pantallas llaman a esto cuando reciben un error.
     * Si el error es de conexión, abre M-99 y devuelve true. Si es otro error, no hace nada y devuelve false.
     */
    public static boolean abrirSiHaceFalta(Fragment desde, ApiError error) {
        if (error == null || !error.sinConexion) {
            return false;
        }
        // yaMostrado evita abrir M-99 otra vez al volver a esa pantalla con el mismo error
        if (!error.yaMostrado) {
            error.yaMostrado = true;
            Navegacion.abrir(desde, new SinConexionFragment());
        }
        return true;
    }

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_sin_conexion, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        Button botonReintentar = view.findViewById(R.id.boton_reintentar);
        ProgressBar cargando = view.findViewById(R.id.cargando);

        SinConexionViewModel viewModel = new ViewModelProvider(this).get(SinConexionViewModel.class);

        botonReintentar.setOnClickListener(v -> viewModel.reintentar());

        // Pinta la pantalla según el estado que publica el ViewModel
        viewModel.getEstado().observe(getViewLifecycleOwner(), estado -> {
            boolean esperando = estado.tipo == EstadoUi.Tipo.CARGANDO;
            cargando.setVisibility(esperando ? View.VISIBLE : View.GONE);
            botonReintentar.setEnabled(!esperando);

            if (estado.tipo == EstadoUi.Tipo.EXITO) {
                // La API vuelve a responder: se vuelve a la pantalla de antes
                Navegacion.volver(this);
            }
            // Si es ERROR no se hace nada: se sigue en M-99 y se puede volver a reintentar
        });
    }
}
