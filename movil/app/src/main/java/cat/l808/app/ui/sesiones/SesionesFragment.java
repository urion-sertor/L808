package cat.l808.app.ui.sesiones;

import android.graphics.Color;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import android.widget.ProgressBar;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;
import androidx.swiperefreshlayout.widget.SwipeRefreshLayout;

import com.google.android.material.button.MaterialButton;

import java.util.ArrayList;
import java.util.List;

import cat.l808.app.R;
import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.Reserva;
import cat.l808.app.ui.MainActivity;
import cat.l808.app.ui.comun.SinConexionFragment;
import retrofit2.Call;

/**
 * M-08 y M-09 · Pestaña Mis sesiones.
 * Alterna entre "proximas" (M-08) e "historial" (M-09) llamando a GET /api/reservas/mias.
 */
public class SesionesFragment extends Fragment {

    private String tipoActual = "proximas"; // "proximas" o "historial"

    private TextView tabProximas;
    private TextView tabHistorial;
    private ProgressBar cargando;
    private LinearLayout layoutVacio;
    private TextView tvVacioTitulo;
    private TextView tvVacioSubtitulo;
    private MaterialButton btnIrAInicio;
    private RecyclerView rvReservas;
    private SwipeRefreshLayout swipe;

    private final List<Reserva> listaReservas = new ArrayList<>();
    private ReservaAdapter adapter;
    private Call<List<Reserva>> llamadaReservas;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_sesiones, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        tabProximas = view.findViewById(R.id.tabProximas);
        tabHistorial = view.findViewById(R.id.tabHistorial);
        cargando = view.findViewById(R.id.cargandoSesiones);
        layoutVacio = view.findViewById(R.id.layoutSesionesVacio);
        tvVacioTitulo = view.findViewById(R.id.tvVacioTitulo);
        tvVacioSubtitulo = view.findViewById(R.id.tvVacioSubtitulo);
        btnIrAInicio = view.findViewById(R.id.btnIrAInicioVacio);
        rvReservas = view.findViewById(R.id.rvReservas);
        swipe = view.findViewById(R.id.swipeSesiones);

        // CA5: deslizar hacia abajo recarga la lista. Solo se activa si la lista está arriba del todo
        // (el hijo del SwipeRefreshLayout es un FrameLayout, que no sabe si la lista tiene scroll).
        swipe.setColorSchemeResources(R.color.verde_principal);
        swipe.setOnChildScrollUpCallback((padre, hijo) ->
                rvReservas.getVisibility() == View.VISIBLE && rvReservas.canScrollVertically(-1));
        swipe.setOnRefreshListener(() -> cargarReservas(true));

        rvReservas.setLayoutManager(new LinearLayoutManager(requireContext()));
        adapter = new ReservaAdapter(listaReservas, reserva -> {
            // Al tocar una reserva, abre M-10 (Detalle y cancelación)
            ReservaDetalleFragment detalle = ReservaDetalleFragment.newInstance(reserva);
            requireActivity().getSupportFragmentManager().beginTransaction()
                    .replace(R.id.contenedor, detalle)
                    .addToBackStack(null)
                    .commit();
        });
        rvReservas.setAdapter(adapter);

        tabProximas.setOnClickListener(v -> cambiarPestana("proximas"));
        tabHistorial.setOnClickListener(v -> cambiarPestana("historial"));

        btnIrAInicio.setOnClickListener(v ->
                ((MainActivity) requireActivity()).irAPestana(R.id.nav_inicio));

        actualizarEstiloPestanas();
        cargarReservas();
    }

    private void cambiarPestana(String nuevoTipo) {
        if (tipoActual.equals(nuevoTipo)) return;
        tipoActual = nuevoTipo;
        actualizarEstiloPestanas();
        cargarReservas();
    }

    /** Resalta en verde la pestaña activa ("Próximas" o "Historial"). */
    private void actualizarEstiloPestanas() {
        boolean esProximas = "proximas".equals(tipoActual);

        tabProximas.setBackgroundColor(esProximas
                ? ContextCompat.getColor(requireContext(), R.color.verde_principal)
                : Color.TRANSPARENT);
        tabProximas.setTextColor(ContextCompat.getColor(requireContext(),
                esProximas ? R.color.fondo_oscuro : R.color.texto_secundario));

        tabHistorial.setBackgroundColor(!esProximas
                ? ContextCompat.getColor(requireContext(), R.color.verde_principal)
                : Color.TRANSPARENT);
        tabHistorial.setTextColor(ContextCompat.getColor(requireContext(),
                !esProximas ? R.color.fondo_oscuro : R.color.texto_secundario));
    }

    /** Carga normal (al abrir la pestaña o cambiar entre Próximas e Historial). */
    private void cargarReservas() {
        cargarReservas(false);
    }

    /**
     * Llama a GET /api/reservas/mias?tipo=proximas|historial.
     * @param deslizando true si viene de deslizar hacia abajo: la lista se queda a la vista
     *                   y el indicador es el del SwipeRefreshLayout.
     */
    private void cargarReservas(boolean deslizando) {
        if (llamadaReservas != null) {
            llamadaReservas.cancel();
        }

        if (!deslizando) {
            swipe.setRefreshing(false);
            cargando.setVisibility(View.VISIBLE);
            layoutVacio.setVisibility(View.GONE);
            rvReservas.setVisibility(View.GONE);
        }

        llamadaReservas = ApiClient.api().misReservas(tipoActual);
        llamadaReservas.enqueue(new ApiCallback<List<Reserva>>() {
            @Override
            public void onOk(List<Reserva> datos) {
                if (!isAdded()) return;
                cargando.setVisibility(View.GONE);
                swipe.setRefreshing(false);
                listaReservas.clear();
                if (datos != null) {
                    listaReservas.addAll(datos);
                }
                adapter.notifyDataSetChanged();

                if (listaReservas.isEmpty()) {
                    mostrarEstadoVacio();
                } else {
                    layoutVacio.setVisibility(View.GONE);
                    rvReservas.setVisibility(View.VISIBLE);
                }
            }

            @Override
            public void onError(ApiError error) {
                if (!isAdded()) return;
                cargando.setVisibility(View.GONE);
                swipe.setRefreshing(false);
                if (!SinConexionFragment.abrirSiHaceFalta(SesionesFragment.this, error)) {
                    Toast.makeText(requireContext(), error.detail, Toast.LENGTH_SHORT).show();
                }
            }
        });
    }

    private void mostrarEstadoVacio() {
        layoutVacio.setVisibility(View.VISIBLE);
        rvReservas.setVisibility(View.GONE);

        // M-08 CA3 y M-09 CA3: el mismo mensaje en las dos pestañas, con su texto
        tvVacioTitulo.setText("Aún no has soltado ninguna barra");
        if ("proximas".equals(tipoActual)) {
            tvVacioSubtitulo.setText("Elige un servicio en Inicio y reserva tu turno en la cabina.");
            btnIrAInicio.setVisibility(View.VISIBLE);
        } else {
            tvVacioSubtitulo.setText("Aquí aparecerán las sesiones que ya hayas hecho en el estudio.");
            btnIrAInicio.setVisibility(View.GONE);
        }
    }

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        if (llamadaReservas != null) {
            llamadaReservas.cancel();
        }
    }
}