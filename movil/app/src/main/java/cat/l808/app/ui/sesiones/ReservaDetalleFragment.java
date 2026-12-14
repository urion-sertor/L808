package cat.l808.app.ui.sesiones;

import android.app.AlertDialog;
import android.graphics.Color;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;

import com.google.android.material.button.MaterialButton;
import com.google.android.material.card.MaterialCardView;

import java.time.LocalDateTime;
import java.time.format.TextStyle;
import java.util.Locale;

import cat.l808.app.R;
import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.Reserva;
import cat.l808.app.ui.comun.SinConexionFragment;
import cat.l808.app.util.Formatos;
import retrofit2.Call;

/**
 * M-10 · Detalle de una reserva concreta.
 * Consulta GET /api/reservas/{codigo} y permite cancelar si el estado es CONFIRMADA
 * mediante PATCH /api/reservas/{codigo}/cancelar.
 */
public class ReservaDetalleFragment extends Fragment {

    private static final String ARG_CODIGO = "codigo";
    private static final String ARG_SERVICIO = "servicio";
    private static final String ARG_DURACION = "duracion";
    private static final String ARG_INICIO = "inicio";
    private static final String ARG_FIN = "fin";
    private static final String ARG_PRECIO = "precio";
    private static final String ARG_ESTADO = "estado";
    private static final String ARG_ORIGEN = "origen";

    private String codigoReserva;
    private String servicioNombre;
    private int duracionMin;
    private String inicio;
    private String fin;
    private double precio;
    private String estado;
    private String origen;

    private TextView tvEstado;
    private TextView tvCodigo;
    private TextView tvServicio;
    private TextView tvFechaHora;
    private TextView tvPrecio;
    private TextView tvOrigen;
    private MaterialCardView cardError;
    private TextView tvMensajeError;
    private MaterialButton btnCancelar;

    private Call<Reserva> llamadaDetalle;
    private Call<Reserva> llamadaCancelar;

    public static ReservaDetalleFragment newInstance(Reserva r) {
        ReservaDetalleFragment fragment = new ReservaDetalleFragment();
        Bundle args = new Bundle();
        args.putString(ARG_CODIGO, r.codigo_reserva);
        if (r.servicio != null) {
            args.putString(ARG_SERVICIO, r.servicio.nombre);
            args.putInt(ARG_DURACION, r.servicio.duracion_min);
        }
        args.putString(ARG_INICIO, r.inicio);
        args.putString(ARG_FIN, r.fin);
        args.putDouble(ARG_PRECIO, r.precio);
        args.putString(ARG_ESTADO, r.estado);
        args.putString(ARG_ORIGEN, r.origen);
        fragment.setArguments(args);
        return fragment;
    }

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_reserva_detalle, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        tvEstado = view.findViewById(R.id.tvDetalleReservaEstado);
        tvCodigo = view.findViewById(R.id.tvDetalleReservaCodigo);
        tvServicio = view.findViewById(R.id.tvDetalleReservaServicio);
        tvFechaHora = view.findViewById(R.id.tvDetalleReservaFechaHora);
        tvPrecio = view.findViewById(R.id.tvDetalleReservaPrecio);
        tvOrigen = view.findViewById(R.id.tvDetalleReservaOrigen);
        cardError = view.findViewById(R.id.cardErrorDetalleReserva);
        tvMensajeError = view.findViewById(R.id.tvMensajeErrorDetalleReserva);
        btnCancelar = view.findViewById(R.id.btnCancelarReserva);

        Bundle args = getArguments();
        if (args != null) {
            codigoReserva = args.getString(ARG_CODIGO, "");
            servicioNombre = args.getString(ARG_SERVICIO, "Sesión en cabina");
            duracionMin = args.getInt(ARG_DURACION, 60);
            inicio = args.getString(ARG_INICIO, "");
            fin = args.getString(ARG_FIN, "");
            precio = args.getDouble(ARG_PRECIO, 0.0);
            estado = args.getString(ARG_ESTADO, "CONFIRMADA");
            origen = args.getString(ARG_ORIGEN, "APP");
        }

        pintarDatos();
        refrescarDesdeApi();

        view.findViewById(R.id.btnVolverReservaDetalle).setOnClickListener(v ->
                requireActivity().getSupportFragmentManager().popBackStack());

        btnCancelar.setOnClickListener(v -> pedirConfirmacionCancelar());
    }

    private void pintarDatos() {
        tvCodigo.setText(codigoReserva);
        tvServicio.setText(servicioNombre + " · " + formatearDuracion(duracionMin));
        tvFechaHora.setText(formatearFechaHora(inicio, fin));
        tvPrecio.setText(formatearPrecio(precio) + " · Pago en el estudio");
        tvOrigen.setText(formatearOrigen(origen));

        String est = estado != null ? estado.toUpperCase(Locale.ROOT) : "CONFIRMADA";
        tvEstado.setText(Formatos.estado(est));   // «Confirmada», «Cancelada»…

        if ("CANCELADA".equals(est)) {
            tvEstado.setBackgroundColor(Color.parseColor("#2A1515"));
            tvEstado.setTextColor(Color.parseColor("#FF6B6B"));
            btnCancelar.setVisibility(View.GONE);
        } else if ("REALIZADA".equals(est)) {
            tvEstado.setBackgroundColor(Color.parseColor("#23272F"));
            tvEstado.setTextColor(ContextCompat.getColor(requireContext(), R.color.texto_secundario));
            btnCancelar.setVisibility(View.GONE);
        } else {
            tvEstado.setBackgroundColor(Color.parseColor("#0E2E26"));
            tvEstado.setTextColor(ContextCompat.getColor(requireContext(), R.color.verde_principal));
            btnCancelar.setVisibility(View.VISIBLE);
        }
    }

    /** Consulta GET /api/reservas/{codigo} para tener el estado más reciente. */
    private void refrescarDesdeApi() {
        if (codigoReserva == null || codigoReserva.isEmpty()) return;

        llamadaDetalle = ApiClient.api().reserva(codigoReserva);
        llamadaDetalle.enqueue(new ApiCallback<Reserva>() {
            @Override
            public void onOk(Reserva r) {
                if (!isAdded() || r == null) return;
                actualizarCampos(r);
                pintarDatos();
            }

            @Override
            public void onError(ApiError error) {
                if (!isAdded()) return;
                SinConexionFragment.abrirSiHaceFalta(ReservaDetalleFragment.this, error);
            }
        });
    }

    /** Muestra diálogo de confirmación antes de cancelar la sesión. */
    private void pedirConfirmacionCancelar() {
        new AlertDialog.Builder(requireContext())
                .setTitle("¿Cancelar la reserva?")   // M-10 CA3
                .setMessage("¿Seguro que quieres cancelar esta sesión? La hora volverá a quedar libre en el estudio.")
                .setPositiveButton("Sí, cancelar", (dialog, which) -> ejecutarCancelacion())
                .setNegativeButton("No, la mantengo", null)
                .show();
    }

    /** Llama a PATCH /api/reservas/{codigo}/cancelar. */
    private void ejecutarCancelacion() {
        cardError.setVisibility(View.GONE);
        btnCancelar.setEnabled(false);

        llamadaCancelar = ApiClient.api().cancelar(codigoReserva);
        llamadaCancelar.enqueue(new ApiCallback<Reserva>() {
            @Override
            public void onOk(Reserva actualizada) {
                if (!isAdded()) return;
                btnCancelar.setEnabled(true);
                if (actualizada != null) {
                    actualizarCampos(actualizada);
                } else {
                    estado = "CANCELADA";
                }
                pintarDatos();
                Toast.makeText(requireContext(), "Reserva cancelada correctamente", Toast.LENGTH_SHORT).show();
            }

            @Override
            public void onError(ApiError error) {
                if (!isAdded()) return;
                btnCancelar.setEnabled(true);
                if (!SinConexionFragment.abrirSiHaceFalta(ReservaDetalleFragment.this, error)) {
                    tvMensajeError.setText(error.detail);
                    cardError.setVisibility(View.VISIBLE);
                }
            }
        });
    }

    private void actualizarCampos(Reserva r) {
        codigoReserva = r.codigo_reserva;
        if (r.servicio != null) {
            servicioNombre = r.servicio.nombre;
            duracionMin = r.servicio.duracion_min;
        }
        inicio = r.inicio;
        fin = r.fin;
        precio = r.precio;
        estado = r.estado;
        origen = r.origen;
    }

    private String formatearOrigen(String valor) {
        if ("TELEFONO".equalsIgnoreCase(valor)) return "Teléfono";
        if ("PRESENCIAL".equalsIgnoreCase(valor)) return "En el estudio";
        return "App móvil";
    }

    private String formatearFechaHora(String inicio, String fin) {
        try {
            LocalDateTime dt = LocalDateTime.parse(inicio);
            Locale es = new Locale("es", "ES");
            String dia = dt.getDayOfWeek().getDisplayName(TextStyle.FULL, es);
            dia = dia.substring(0, 1).toUpperCase(es) + dia.substring(1);
            String mes = dt.getMonth().getDisplayName(TextStyle.SHORT, es).replace(".", "");
            String horaIni = inicio.substring(11, 16);
            String horaFin = (fin != null && fin.length() >= 16) ? " – " + fin.substring(11, 16) : "";
            return dia + " " + dt.getDayOfMonth() + " " + mes + " · " + horaIni + horaFin;
        } catch (Exception e) {
            return inicio != null ? inicio : "";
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

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        if (llamadaDetalle != null) llamadaDetalle.cancel();
        if (llamadaCancelar != null) llamadaCancelar.cancel();
    }
}
