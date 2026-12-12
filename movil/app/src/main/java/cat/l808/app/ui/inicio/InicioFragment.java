package cat.l808.app.ui.inicio;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;

import java.util.ArrayList;
import java.util.List;

import cat.l808.app.R;
import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.Cliente;
import cat.l808.app.model.Servicio;
import cat.l808.app.sesion.SesionManager;
import cat.l808.app.ui.comun.SinConexionFragment;
import retrofit2.Call;

/**
 * M-03 · Pantalla de Inicio.
 * Saluda al artista con sesión iniciada y muestra la lista de servicios disponibles.
 */
public class InicioFragment extends Fragment {

    private TextView tvDisponibles;
    private final List<Servicio> listaServicios = new ArrayList<>();
    private ServicioAdapter adapter;
    private Call<List<Servicio>> llamadaServicios;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_inicio, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        TextView tvSaludoNombre = view.findViewById(R.id.tvSaludoNombre);
        tvDisponibles = view.findViewById(R.id.tvDisponibles);
        RecyclerView rvServicios = view.findViewById(R.id.rvServicios);

        // Ponemos el nombre artístico guardado en la sesión (o "Artista" si aún no cargó)
        Cliente cliente = SesionManager.getCliente();
        if (cliente != null && cliente.nombre_artistico != null && !cliente.nombre_artistico.isEmpty()) {
            tvSaludoNombre.setText(cliente.nombre_artistico);
        } else {
            tvSaludoNombre.setText("Artista");
        }

        tvDisponibles.setText("Cargando...");

        // Configuramos la lista y qué ocurre al tocar una tarjeta de servicio (abre M-04)
        rvServicios.setLayoutManager(new LinearLayoutManager(requireContext()));
        adapter = new ServicioAdapter(listaServicios, servicio -> {
            ServicioDetalleFragment detalle = ServicioDetalleFragment.newInstance(servicio);
            requireActivity().getSupportFragmentManager().beginTransaction()
                    .replace(R.id.contenedor, detalle)
                    .addToBackStack(null) // Permite volver atrás con el botón del móvil o la flecha
                    .commit();
        });
        rvServicios.setAdapter(adapter);

        // Pedimos el catálogo a la API
        cargarServicios();
    }

    /** Llama a GET /api/servicios y rellena el RecyclerView. */
    private void cargarServicios() {
        llamadaServicios = ApiClient.api().servicios();
        llamadaServicios.enqueue(new ApiCallback<List<Servicio>>() {
            @Override
            public void onOk(List<Servicio> datos) {
                if (!isAdded()) return; // Evita fallos si el usuario ya salió de esta pantalla
                listaServicios.clear();
                if (datos != null) {
                    listaServicios.addAll(datos);
                }
                tvDisponibles.setText(listaServicios.size() + " disponibles");
                adapter.notifyDataSetChanged();
            }

            @Override
            public void onError(ApiError error) {
                if (!isAdded()) return;
                tvDisponibles.setText("0 disponibles");
                // Si no hay internet o la API está caída, abre M-99 automáticamente
                if (!SinConexionFragment.abrirSiHaceFalta(InicioFragment.this, error)) {
                    Toast.makeText(requireContext(), error.detail, Toast.LENGTH_SHORT).show();
                }
            }
        });
    }

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        // Cancelamos la petición si el usuario cambia de pestaña antes de que responda
        if (llamadaServicios != null) {
            llamadaServicios.cancel();
        }
    }
}