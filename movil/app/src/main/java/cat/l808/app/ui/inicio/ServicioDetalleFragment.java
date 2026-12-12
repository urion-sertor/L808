package cat.l808.app.ui.inicio;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;

import com.google.android.material.button.MaterialButton;

import java.util.Locale;

import cat.l808.app.R;
import cat.l808.app.model.Servicio;
import cat.l808.app.ui.reserva.ElegirHoraFragment;

public class ServicioDetalleFragment extends Fragment {

    private static final String ARG_ID = "id_servicio";
    private static final String ARG_NOMBRE = "nombre";
    private static final String ARG_DESCRIPCION = "descripcion";
    private static final String ARG_DURACION = "duracion_min";
    private static final String ARG_PRECIO = "precio";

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
        TextView tvNombre = view.findViewById(R.id.tvDetalleNombre);
        TextView tvDuracion = view.findViewById(R.id.tvDetalleDuracion);
        TextView tvPrecio = view.findViewById(R.id.tvDetallePrecio);
        TextView tvDescripcion = view.findViewById(R.id.tvDetalleDescripcion);
        MaterialButton btnReservar = view.findViewById(R.id.btnReservarServicio);

        Bundle args = getArguments();
        if (args != null) {
            String nombre = args.getString(ARG_NOMBRE, "");
            String descripcion = args.getString(ARG_DESCRIPCION, "");
            int duracionMin = args.getInt(ARG_DURACION, 60);
            double precio = args.getDouble(ARG_PRECIO, 25.0);

            tvNombre.setText(nombre);
            tvDuracion.setText(formatearDuracion(duracionMin));
            tvPrecio.setText(formatearPrecio(precio) + " orientativo");
            tvDescripcion.setText(descripcion);
        }

        btnVolver.setOnClickListener(v -> requireActivity().getSupportFragmentManager().popBackStack());

        btnReservar.setOnClickListener(v -> {
            int id = args != null ? args.getInt(ARG_ID, 1) : 1;
            String nombre = args != null ? args.getString(ARG_NOMBRE, "") : "";
            int duracionMin = args != null ? args.getInt(ARG_DURACION, 60) : 60;
            double precio = args != null ? args.getDouble(ARG_PRECIO, 25.0) : 25.0;

            ElegirHoraFragment elegirHora = ElegirHoraFragment.newInstance(id, nombre, duracionMin, precio);
            requireActivity().getSupportFragmentManager().beginTransaction()
                    .replace(R.id.contenedor, elegirHora)
                    .addToBackStack(null)
                    .commit();
        });
    }

    private String formatearPrecio(double precio) {
        if (precio == (long) precio) {
            return String.format(Locale.getDefault(), "%d €", (long) precio);
        }
        return String.format(Locale.getDefault(), "%.2f €", precio);
    }

    private String formatearDuracion(int minutos) {
        if (minutos < 60) {
            return minutos + " min";
        }
        int horas = minutos / 60;
        int resto = minutos % 60;
        return resto == 0 ? horas + " h" : horas + " h " + resto + " min";
    }
}