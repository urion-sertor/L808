package cat.l808.app.ui.reserva;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import androidx.activity.OnBackPressedCallback;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentManager;

import java.time.LocalDateTime;
import java.time.format.TextStyle;
import java.util.Locale;

import cat.l808.app.R;
import cat.l808.app.model.Reserva;
import cat.l808.app.ui.MainActivity;

/**
 * M-07 · Pantalla de confirmación tras crear una reserva (POST /api/reservas).
 * Muestra el código generado, resumen de fecha/servicio y permite ir a Mis sesiones.
 */
public class ReservaConfirmadaFragment extends Fragment {

    private static final String ARG_CODIGO = "codigo";
    private static final String ARG_SERVICIO = "servicio";
    private static final String ARG_DURACION = "duracion";
    private static final String ARG_INICIO = "inicio";
    private static final String ARG_FIN = "fin";
    private static final String ARG_PRECIO = "precio";

    /** Empaqueta los datos de la reserva recién devuelta por la API. */
    public static ReservaConfirmadaFragment newInstance(Reserva reserva) {
        ReservaConfirmadaFragment fragment = new ReservaConfirmadaFragment();
        Bundle args = new Bundle();
        args.putString(ARG_CODIGO, reserva.codigo_reserva);
        if (reserva.servicio != null) {
            args.putString(ARG_SERVICIO, reserva.servicio.nombre);
            args.putInt(ARG_DURACION, reserva.servicio.duracion_min);
        }
        args.putString(ARG_INICIO, reserva.inicio);
        args.putString(ARG_FIN, reserva.fin);
        args.putDouble(ARG_PRECIO, reserva.precio);
        fragment.setArguments(args);
        return fragment;
    }

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_reserva_confirmada, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        TextView tvCodigo = view.findViewById(R.id.tvConfirmadaCodigo);
        TextView tvServicio = view.findViewById(R.id.tvConfirmadaServicio);
        TextView tvFechaHora = view.findViewById(R.id.tvConfirmadaFechaHora);
        TextView tvPrecio = view.findViewById(R.id.tvConfirmadaPrecio);

        Bundle args = getArguments();
        if (args != null) {
            String codigo = args.getString(ARG_CODIGO, "");
            String servicio = args.getString(ARG_SERVICIO, "Sesión en cabina");
            int duracion = args.getInt(ARG_DURACION, 60);
            String inicio = args.getString(ARG_INICIO, "");
            String fin = args.getString(ARG_FIN, "");
            double precio = args.getDouble(ARG_PRECIO, 0.0);

            tvCodigo.setText(codigo);
            tvServicio.setText(servicio + " · " + formatearDuracion(duracion));
            tvFechaHora.setText(formatearFechaHora(inicio, fin));
            tvPrecio.setText(formatearPrecio(precio) + " (pago en cabina)");
        }

        // Cambia directamente a la pestaña inferior "Mis sesiones" (M-08)
        view.findViewById(R.id.btnVerMisSesiones).setOnClickListener(v ->
                ((MainActivity) requireActivity()).irAPestana(R.id.nav_sesiones));

        // CA3: «atrás» no vuelve a M-05 con la misma franja (la reserva ya está hecha).
        // Se quitan M-07 y M-05 de la pila y se vuelve al detalle del servicio (M-04).
        requireActivity().getOnBackPressedDispatcher().addCallback(getViewLifecycleOwner(),
                new OnBackPressedCallback(true) {
                    @Override
                    public void handleOnBackPressed() {
                        FragmentManager fm = requireActivity().getSupportFragmentManager();
                        fm.popBackStack();   // M-07
                        fm.popBackStack();   // M-05
                    }
                });

        // Limpia el historial de pantallas abiertas y vuelve a Inicio (M-03)
        view.findViewById(R.id.btnVolverInicioConfirmada).setOnClickListener(v ->
                requireActivity().getSupportFragmentManager()
                        .popBackStack(null, FragmentManager.POP_BACK_STACK_INCLUSIVE));
    }

    private String formatearFechaHora(String inicio, String fin) {
        try {
            LocalDateTime dtInicio = LocalDateTime.parse(inicio);
            Locale es = new Locale("es", "ES");
            String dia = dtInicio.getDayOfWeek().getDisplayName(TextStyle.SHORT, es).replace(".", "");
            dia = dia.substring(0, 1).toUpperCase(es) + dia.substring(1);
            String mes = dtInicio.getMonth().getDisplayName(TextStyle.SHORT, es).replace(".", "");

            String horaIni = inicio.substring(11, 16);
            String horaFin = (fin != null && fin.length() >= 16) ? " – " + fin.substring(11, 16) : "";
            return dia + " " + dtInicio.getDayOfMonth() + " " + mes + " · " + horaIni + horaFin;
        } catch (Exception e) {
            return inicio;
        }
    }

    private String formatearPrecio(double precio) {
        return precio == (long) precio
                ? String.format(Locale.getDefault(), "%d €", (long) precio)
                : String.format(Locale.getDefault(), "%.2f €", precio);
    }

    private String formatearDuracion(int minutos) {
        if (minutos < 60) return minutos + " min";
        int h = minutos / 60;
        int m = minutos % 60;
        return m == 0 ? h + " h" : h + " h " + m + " min";
    }
}