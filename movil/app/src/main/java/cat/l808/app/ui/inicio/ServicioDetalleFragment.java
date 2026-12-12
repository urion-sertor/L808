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

import com.google.android.material.button.MaterialButton;

import java.util.Locale;

import cat.l808.app.R;
import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.Servicio;
import cat.l808.app.ui.comun.SinConexionFragment;
import cat.l808.app.ui.reserva.ElegirHoraFragment;
import retrofit2.Call;

/**
 * M-04 · Detalle del servicio seleccionado.
 * Muestra nombre, duración, precio orientativo, descripción y el botón para elegir hora.
 */
public class ServicioDetalleFragment extends Fragment {

    // Claves para pasar los datos del servicio dentro del Bundle
    private static final String ARG_ID = "id_servicio";
    private static final String ARG_NOMBRE = "nombre";
    private static final String ARG_DESCRIPCION = "descripcion";
    private static final String ARG_DURACION = "duracion_min";
    private static final String ARG_PRECIO = "precio";

    private int idServicio;
    private String nombre;
    private String descripcion;
    private int duracionMin;
    private double precio;

    private TextView tvNombre;
    private TextView tvDuracion;
    private TextView tvPrecio;
    private TextView tvDescripcion;
    private Call<Servicio> llamadaDetalle;

    /** Crea el fragmento empaquetando los datos básicos del servicio tocado en Inicio. */
    public static ServicioDetalleFragment newInstance(Servicio servicio) {
        ServicioDetalleFragment fragment = new ServicioDetalleFragment();
        Bundle args = new Bundle();
        args.putInt(ARG_ID, servicio.id_servicio);
        args.putString(ARG_NOMBRE, servicio.nombre);
        args.putString(ARG_DESCRIPCION, servicio.descripcion);
        args.putInt(ARG_DURACION, servicio.duracion_min);
        args.putDouble(ARG_PRECIO, servicio.precio);
        fragment.setArguments(args);
        return fragment;
    }

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_servicio_detalle, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        View btnVolver = view.findViewById(R.id.btnVolverDetalle);
        tvNombre = view.findViewById(R.id.tvDetalleNombre);
        tvDuracion = view.findViewById(R.id.tvDetalleDuracion);
        tvPrecio = view.findViewById(R.id.tvDetallePrecio);
        tvDescripcion = view.findViewById(R.id.tvDetalleDescripcion);
        MaterialButton btnReservar = view.findViewById(R.id.btnReservarServicio);

        // Recuperamos los datos recibidos al abrir la pantalla
        Bundle args = getArguments();
        if (args != null) {
            idServicio = args.getInt(ARG_ID, 1);
            nombre = args.getString(ARG_NOMBRE, "");
            descripcion = args.getString(ARG_DESCRIPCION, "");
            duracionMin = args.getInt(ARG_DURACION, 60);
            precio = args.getDouble(ARG_PRECIO, 25.0);
        }

        // Pintamos al instante con lo que ya traíamos y refrescamos desde la API
        pintarDatos();
        cargarDetalleApi();

        btnVolver.setOnClickListener(v -> requireActivity().getSupportFragmentManager().popBackStack());

        // Al pulsar "Reservar este servicio", pasamos a M-05 (Elegir día y hora)
        btnReservar.setOnClickListener(v -> {
            ElegirHoraFragment elegirHora = ElegirHoraFragment.newInstance(idServicio, nombre, duracionMin, precio);
            requireActivity().getSupportFragmentManager().beginTransaction()
                    .replace(R.id.contenedor, elegirHora)
                    .addToBackStack(null)
                    .commit();
        });
    }

    /** Rellena los textos de la interfaz con los datos actuales del servicio. */
    private void pintarDatos() {
        tvNombre.setText(nombre);
        tvDuracion.setText(formatearDuracion(duracionMin));
        tvPrecio.setText(formatearPrecio(precio) + " orientativo");
        tvDescripcion.setText(descripcion);
    }

    /** Consulta GET /api/servicios/{id} por si el precio o descripción han cambiado. */
    private void cargarDetalleApi() {
        llamadaDetalle = ApiClient.api().servicio(idServicio);
        llamadaDetalle.enqueue(new ApiCallback<Servicio>() {
            @Override
            public void onOk(Servicio s) {
                if (!isAdded() || s == null) return;
                nombre = s.nombre;
                descripcion = s.descripcion;
                duracionMin = s.duracion_min;
                precio = s.precio;
                pintarDatos();
            }

            @Override
            public void onError(ApiError error) {
                if (!isAdded()) return;
                if (!SinConexionFragment.abrirSiHaceFalta(ServicioDetalleFragment.this, error)) {
                    Toast.makeText(requireContext(), error.detail, Toast.LENGTH_SHORT).show();
                }
            }
        });
    }

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        if (llamadaDetalle != null) {
            llamadaDetalle.cancel();
        }
    }

    /** Muestra el precio sin decimales si es entero (25 €) o con 2 decimales (12.50 €). */
    private String formatearPrecio(double precio) {
        if (precio == (long) precio) {
            return String.format(Locale.getDefault(), "%d €", (long) precio);
        }
        return String.format(Locale.getDefault(), "%.2f €", precio);
    }

    /** Convierte minutos a texto legible (ej. 30 -> "30 min", 120 -> "2 h"). */
    private String formatearDuracion(int minutos) {
        if (minutos < 60) {
            return minutos + " min";
        }
        int horas = minutos / 60;
        int resto = minutos % 60;
        return resto == 0 ? horas + " h" : horas + " h " + resto + " min";
    }
}