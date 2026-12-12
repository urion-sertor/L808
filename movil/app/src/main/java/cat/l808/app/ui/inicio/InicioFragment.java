package cat.l808.app.ui.inicio;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;

import java.util.ArrayList;
import java.util.List;

import cat.l808.app.R;
import cat.l808.app.model.Servicio;

public class InicioFragment extends Fragment {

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
        TextView tvDisponibles = view.findViewById(R.id.tvDisponibles);
        RecyclerView rvServicios = view.findViewById(R.id.rvServicios);

        tvSaludoNombre.setText("Dj Groma");

        List<Servicio> listaPrueba = obtenerServiciosMaquetado();
        tvDisponibles.setText(listaPrueba.size() + " disponibles");

        rvServicios.setLayoutManager(new LinearLayoutManager(requireContext()));
        ServicioAdapter adapter = new ServicioAdapter(listaPrueba, servicio -> {
            ServicioDetalleFragment detalle = ServicioDetalleFragment.newInstance(servicio);
            requireActivity().getSupportFragmentManager().beginTransaction()
                    .replace(R.id.contenedor, detalle)
                    .addToBackStack(null)
                    .commit();
        });
        rvServicios.setAdapter(adapter);
    }

    private List<Servicio> obtenerServiciosMaquetado() {
        List<Servicio> lista = new ArrayList<>();
        lista.add(crearServicio(1, "Freestyle exprés", "Algo rápido y al lío", 30, 12.0));
        lista.add(crearServicio(2, "Batalla grabada", "Dos micros, vídeo y audio", 60, 25.0));
        lista.add(crearServicio(3, "Grabación de tema", "Con mezcla básica", 120, 45.0));
        lista.add(crearServicio(4, "Sesión para EP", "De 3 a 5 temas", 300, 100.0));
        return lista;
    }

    private Servicio crearServicio(int id, String nombre, String descripcion, int duracionMin, double precio) {
        Servicio s = new Servicio();
        s.id_servicio = id;
        s.nombre = nombre;
        s.descripcion = descripcion;
        s.duracion_min = duracionMin;
        s.precio = precio;
        s.activo_app = true;
        return s;
    }
}