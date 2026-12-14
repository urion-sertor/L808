package cat.l808.app.ui.reserva;

import android.graphics.Paint;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import android.widget.ProgressBar;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;
import androidx.recyclerview.widget.GridLayoutManager;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;

import com.google.android.material.button.MaterialButton;
import com.google.android.material.card.MaterialCardView;

import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.format.TextStyle;
import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

import cat.l808.app.R;
import cat.l808.app.api.ApiCallback;
import cat.l808.app.api.ApiClient;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.Disponibilidad;
import cat.l808.app.model.Franja;
import cat.l808.app.model.Reserva;
import cat.l808.app.model.ReservaRequest;
import cat.l808.app.ui.comun.Navegacion;
import cat.l808.app.ui.comun.SinConexionFragment;
import retrofit2.Call;

/**
 * M-05 y M-06 · Selección de día y hora libre para un servicio.
 * Consulta la disponibilidad real en la API, muestra franjas libres/ocupadas
 * y envía la reserva (gestionando el aviso si la hora se llena justo antes).
 */
public class ElegirHoraFragment extends Fragment {

    private static final String ARG_ID = "id_servicio";
    private static final String ARG_NOMBRE = "nombre";
    private static final String ARG_DURACION = "duracion_min";
    private static final String ARG_PRECIO = "precio";

    // Datos del servicio elegido en M-04
    private int idServicio;
    private String nombreServicio;
    private int duracionMin;
    private double precioServicio;

    // Estado de la selección actual
    private List<LocalDate> diasApertura;
    private int diaSeleccionadoPos = 0;
    private final List<Franja> franjasActuales = new ArrayList<>();
    private int franjaSeleccionadaPos = -1; // -1 significa que aún no hay hora marcada

    // Vistas de la pantalla
    private TextView tvTituloHorasLibres;
    private TextView tvResumenTuSesion;
    private LinearLayout layoutResumenSesion;
    private MaterialButton btnConfirmar;
    private MaterialCardView cardError;
    private TextView tvMensajeError;
    private ProgressBar cargandoFranjas;
    private TextView tvSinHorasLibres;
    private FranjaAdapter franjaAdapter;

    private Call<Disponibilidad> llamadaDisponibilidad;
    private Call<Reserva> llamadaReservar;

    public static ElegirHoraFragment newInstance(int idServicio, String nombre, int duracionMin, double precio) {
        ElegirHoraFragment fragment = new ElegirHoraFragment();
        Bundle args = new Bundle();
        args.putInt(ARG_ID, idServicio);
        args.putString(ARG_NOMBRE, nombre);
        args.putInt(ARG_DURACION, duracionMin);
        args.putDouble(ARG_PRECIO, precio);
        fragment.setArguments(args);
        return fragment;
    }

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_elegir_hora, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        Bundle args = getArguments();
        if (args != null) {
            idServicio = args.getInt(ARG_ID, 2);
            nombreServicio = args.getString(ARG_NOMBRE, "Batalla grabada");
            duracionMin = args.getInt(ARG_DURACION, 60);
            precioServicio = args.getDouble(ARG_PRECIO, 25.0);
        }

        View btnVolver = view.findViewById(R.id.btnVolverHora);
        TextView tvResumenServicio = view.findViewById(R.id.tvResumenServicioHora);
        RecyclerView rvDias = view.findViewById(R.id.rvDias);
        tvTituloHorasLibres = view.findViewById(R.id.tvTituloHorasLibres);
        RecyclerView rvFranjas = view.findViewById(R.id.rvFranjas);
        cargandoFranjas = view.findViewById(R.id.cargandoFranjas);
        tvSinHorasLibres = view.findViewById(R.id.tvSinHorasLibres);
        cardError = view.findViewById(R.id.cardErrorReserva);
        tvMensajeError = view.findViewById(R.id.tvMensajeErrorReserva);
        layoutResumenSesion = view.findViewById(R.id.layoutResumenSesion);
        tvResumenTuSesion = view.findViewById(R.id.tvResumenTuSesion);
        btnConfirmar = view.findViewById(R.id.btnConfirmarReserva);

        tvResumenServicio.setText(nombreServicio + " · " + formatearDuracion(duracionMin) + " · " + formatearPrecio(precioServicio));

        btnVolver.setOnClickListener(v -> requireActivity().getSupportFragmentManager().popBackStack());

        // 1. Carrusel horizontal con los próximos 7 días abiertos (de lunes a sábado)
        diasApertura = generarProximos7DiasApertura();
        rvDias.setLayoutManager(new LinearLayoutManager(requireContext(), LinearLayoutManager.HORIZONTAL, false));
        DiaAdapter diaAdapter = new DiaAdapter(diasApertura, pos -> {
            diaSeleccionadoPos = pos;
            franjaSeleccionadaPos = -1;
            actualizarEstadoSeleccion();
            cargarDisponibilidad(diasApertura.get(pos), true);
        });
        rvDias.setAdapter(diaAdapter);

        // 2. Cuadrícula de 3 columnas con las horas del día seleccionado
        rvFranjas.setLayoutManager(new GridLayoutManager(requireContext(), 3));
        franjaAdapter = new FranjaAdapter(franjasActuales, pos -> {
            franjaSeleccionadaPos = pos;
            cardError.setVisibility(View.GONE);
            actualizarEstadoSeleccion();
        });
        rvFranjas.setAdapter(franjaAdapter);

        // Cargamos por defecto las horas del primer día disponible
        cargarDisponibilidad(diasApertura.get(0), true);

        // 3. Botón inferior para enviar la reserva a la API
        btnConfirmar.setOnClickListener(v -> confirmarReserva());
    }

    /**
     * Pide a GET /api/reservas/disponibilidad las horas libres y ocupadas de una fecha.
     * @param ocultarError false cuando recargamos tras un error 409 para no borrar el aviso rojo.
     */
    private void cargarDisponibilidad(LocalDate fecha, boolean ocultarError) {
        if (ocultarError) {
            cardError.setVisibility(View.GONE);
        }

        // Actualiza el subtítulo (ej. "Horas libres · Sábado 12")
        Locale es = new Locale("es", "ES");
        String diaNombre = fecha.getDayOfWeek().getDisplayName(TextStyle.FULL, es);
        diaNombre = diaNombre.substring(0, 1).toUpperCase(es) + diaNombre.substring(1);
        tvTituloHorasLibres.setText("Horas libres · " + diaNombre + " " + fecha.getDayOfMonth());

        // Si había una consulta anterior en curso al cambiar rápido de día, la cancelamos
        if (llamadaDisponibilidad != null) {
            llamadaDisponibilidad.cancel();
        }

        // Se quitan ya las franjas del día anterior, para que no se pueda reservar
        // una de ellas mientras llegan las del día nuevo (CA7: indicador de carga)
        franjasActuales.clear();
        franjaSeleccionadaPos = -1;
        franjaAdapter.notifyDataSetChanged();
        actualizarEstadoSeleccion();
        tvSinHorasLibres.setVisibility(View.GONE);
        cargandoFranjas.setVisibility(View.VISIBLE);

        llamadaDisponibilidad = ApiClient.api().disponibilidad(fecha.toString(), idServicio);
        llamadaDisponibilidad.enqueue(new ApiCallback<Disponibilidad>() {
            @Override
            public void onOk(Disponibilidad disp) {
                if (!isAdded()) return;
                cargandoFranjas.setVisibility(View.GONE);
                if (disp == null) return;
                franjasActuales.clear();
                franjaSeleccionadaPos = -1;
                actualizarEstadoSeleccion();

                // Si ese día es festivo o cerrado en el estudio, mostramos el motivo
                if (disp.cerrado) {
                    franjaAdapter.notifyDataSetChanged();
                    // CA6: «El estudio está cerrado ese día: Nochebuena.»
                    String motivo = (disp.motivo != null && !disp.motivo.isEmpty())
                            ? ": " + disp.motivo + "."
                            : ".";
                    tvMensajeError.setText("El estudio está cerrado ese día" + motivo);
                    cardError.setVisibility(View.VISIBLE);
                    return;
                }

                if (disp.franjas != null) {
                    franjasActuales.addAll(disp.franjas);
                }

                // CA7: si no queda ninguna franja libre, se avisa en lugar de la cuadrícula
                boolean hayLibres = false;
                for (Franja f : franjasActuales) {
                    if (f.libre) {
                        hayLibres = true;
                        break;
                    }
                }
                if (!hayLibres) {
                    franjasActuales.clear();
                    tvSinHorasLibres.setVisibility(View.VISIBLE);
                }
                franjaAdapter.notifyDataSetChanged();
            }

            @Override
            public void onError(ApiError error) {
                if (!isAdded()) return;
                cargandoFranjas.setVisibility(View.GONE);
                if (!SinConexionFragment.abrirSiHaceFalta(ElegirHoraFragment.this, error)) {
                    tvMensajeError.setText(error.detail);
                    cardError.setVisibility(View.VISIBLE);
                }
            }
        });
    }

    /** Envía POST /api/reservas con el servicio y la hora elegida. */
    private void confirmarReserva() {
        if (franjaSeleccionadaPos < 0 || franjaSeleccionadaPos >= franjasActuales.size()) return;

        Franja elegida = franjasActuales.get(franjaSeleccionadaPos);
        // Bloqueamos el botón mientras responde el servidor para evitar dobles reservas
        btnConfirmar.setEnabled(false);
        btnConfirmar.setAlpha(0.6f);

        llamadaReservar = ApiClient.api().reservar(new ReservaRequest(idServicio, elegida.inicio));
        llamadaReservar.enqueue(new ApiCallback<Reserva>() {
            @Override
            public void onOk(Reserva reserva) {
                if (!isAdded()) return;
                // Navegacion.abrir no cierra la app si la respuesta llega con la app en segundo plano
                Navegacion.abrir(ElegirHoraFragment.this, ReservaConfirmadaFragment.newInstance(reserva));
            }

            @Override
            public void onError(ApiError error) {
                if (!isAdded()) return;
                btnConfirmar.setEnabled(true);
                btnConfirmar.setAlpha(1.0f);

                if (SinConexionFragment.abrirSiHaceFalta(ElegirHoraFragment.this, error)) {
                    return;
                }

                // M-06: Si otro cliente reservó esa hora antes (HTTP 409), enseñamos el error
                // y recargamos las franjas para marcarla como ocupada
                tvMensajeError.setText(error.detail);
                cardError.setVisibility(View.VISIBLE);

                elegida.libre = false;
                franjaSeleccionadaPos = -1;
                franjaAdapter.notifyDataSetChanged();
                actualizarEstadoSeleccion();
                cargarDisponibilidad(diasApertura.get(diaSeleccionadoPos), false);
            }
        });
    }

    /** Actualiza el resumen inferior ("Tu sesión") y activa/desactiva el botón Confirmar. */
    private void actualizarEstadoSeleccion() {
        if (franjaSeleccionadaPos >= 0 && franjaSeleccionadaPos < franjasActuales.size()) {
            LocalDate fecha = diasApertura.get(diaSeleccionadoPos);
            Franja f = franjasActuales.get(franjaSeleccionadaPos);
            Locale es = new Locale("es", "ES");
            String diaCorto = fecha.getDayOfWeek().getDisplayName(TextStyle.SHORT, es);
            diaCorto = diaCorto.substring(0, 1).toUpperCase(es) + diaCorto.substring(1).replace(".", "");

            String tramo = (f.fin != null && !f.fin.isEmpty())
                    ? extraerHora(f.inicio) + " – " + extraerHora(f.fin)
                    : extraerHora(f.inicio);

            tvResumenTuSesion.setText(diaCorto + " " + fecha.getDayOfMonth() + " · " + tramo);
            layoutResumenSesion.setVisibility(View.VISIBLE);
            btnConfirmar.setEnabled(true);
            btnConfirmar.setAlpha(1.0f);
        } else {
            layoutResumenSesion.setVisibility(View.INVISIBLE);
            btnConfirmar.setEnabled(false);
            btnConfirmar.setAlpha(0.45f);
        }
    }

    /** Extrae "HH:mm" tanto si la API manda "2026-11-14T01:00:00" como si manda "01:00". */
    private String extraerHora(String valor) {
        if (valor == null) return "";
        if (valor.contains("T") && valor.length() >= 16) {
            return valor.substring(11, 16);
        }
        if (valor.length() >= 5) {
            return valor.substring(0, 5);
        }
        return valor;
    }

    /** Genera los próximos 7 días naturales saltándose los domingos (estudio cerrado). */
    private List<LocalDate> generarProximos7DiasApertura() {
        List<LocalDate> lista = new ArrayList<>();
        LocalDate cursor = LocalDate.now();
        while (lista.size() < 7) {
            if (cursor.getDayOfWeek() != DayOfWeek.SUNDAY) {
                lista.add(cursor);
            }
            cursor = cursor.plusDays(1);
        }
        return lista;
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
        if (llamadaDisponibilidad != null) llamadaDisponibilidad.cancel();
        if (llamadaReservar != null) llamadaReservar.cancel();
    }

    /** Adaptador para las tarjetas horizontales de selección de día. */
    private static class DiaAdapter extends RecyclerView.Adapter<DiaAdapter.DiaVH> {
        interface OnDiaClick { void onClick(int pos); }
        private final List<LocalDate> dias;
        private final OnDiaClick listener;
        private int seleccionado = 0;

        DiaAdapter(List<LocalDate> dias, OnDiaClick listener) {
            this.dias = dias;
            this.listener = listener;
        }

        @NonNull
        @Override
        public DiaVH onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
            View v = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_dia, parent, false);
            return new DiaVH(v);
        }

        @Override
        public void onBindViewHolder(@NonNull DiaVH holder, int position) {
            LocalDate fecha = dias.get(position);
            Locale es = new Locale("es", "ES");
            String corto = fecha.getDayOfWeek().getDisplayName(TextStyle.SHORT, es).replace(".", "");
            corto = corto.substring(0, 1).toUpperCase(es) + corto.substring(1);

            holder.tvSemana.setText(corto);
            holder.tvNumero.setText(String.valueOf(fecha.getDayOfMonth()));

            // Pinta el día seleccionado en verde y el resto en oscuro
            boolean activo = position == seleccionado;
            holder.card.setCardBackgroundColor(ContextCompat.getColor(holder.itemView.getContext(),
                    activo ? R.color.verde_principal : R.color.superficie_tarjeta));
            holder.card.setStrokeWidth(activo ? 0 : 1);
            holder.tvSemana.setTextColor(ContextCompat.getColor(holder.itemView.getContext(),
                    activo ? R.color.fondo_oscuro : R.color.texto_secundario));
            holder.tvNumero.setTextColor(ContextCompat.getColor(holder.itemView.getContext(),
                    activo ? R.color.fondo_oscuro : R.color.texto_claro));

            holder.itemView.setOnClickListener(v -> {
                int anterior = seleccionado;
                seleccionado = holder.getAdapterPosition();
                notifyItemChanged(anterior);
                notifyItemChanged(seleccionado);
                listener.onClick(seleccionado);
            });
        }

        @Override
        public int getItemCount() { return dias.size(); }

        static class DiaVH extends RecyclerView.ViewHolder {
            MaterialCardView card;
            TextView tvSemana, tvNumero;
            DiaVH(@NonNull View itemView) {
                super(itemView);
                card = itemView.findViewById(R.id.cardDia);
                tvSemana = itemView.findViewById(R.id.tvDiaSemana);
                tvNumero = itemView.findViewById(R.id.tvDiaNumero);
            }
        }
    }

    /** Adaptador para la cuadrícula de horas (libres, ocupadas tachadas y seleccionada). */
    private class FranjaAdapter extends RecyclerView.Adapter<FranjaAdapter.FranjaVH> {
        interface OnFranjaClick { void onClick(int pos); }
        private final List<Franja> franjas;
        private final OnFranjaClick listener;

        FranjaAdapter(List<Franja> franjas, OnFranjaClick listener) {
            this.franjas = franjas;
            this.listener = listener;
        }

        @NonNull
        @Override
        public FranjaVH onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
            View v = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_franja, parent, false);
            return new FranjaVH(v);
        }

        @Override
        public void onBindViewHolder(@NonNull FranjaVH holder, int position) {
            Franja f = franjas.get(position);
            holder.tvHora.setText(extraerHora(f.inicio));

            if (!f.libre) {
                // Hora ocupada: texto tachado, apagado y sin clic
                holder.tvHora.setPaintFlags(holder.tvHora.getPaintFlags() | Paint.STRIKE_THRU_TEXT_FLAG);
                holder.tvHora.setTextColor(ContextCompat.getColor(holder.itemView.getContext(), R.color.texto_secundario));
                holder.card.setCardBackgroundColor(ContextCompat.getColor(holder.itemView.getContext(), R.color.fondo_oscuro));
                holder.card.setStrokeColor(ContextCompat.getColor(holder.itemView.getContext(), R.color.borde_sutil));
                holder.itemView.setEnabled(false);
                holder.itemView.setAlpha(0.5f);
            } else {
                // Hora libre: quitamos tachado y resaltamos en verde si es la elegida
                holder.tvHora.setPaintFlags(holder.tvHora.getPaintFlags() & (~Paint.STRIKE_THRU_TEXT_FLAG));
                holder.itemView.setEnabled(true);
                holder.itemView.setAlpha(1.0f);
                boolean elegida = position == franjaSeleccionadaPos;
                holder.card.setCardBackgroundColor(ContextCompat.getColor(holder.itemView.getContext(),
                        elegida ? R.color.verde_oscuro : R.color.superficie_tarjeta));
                holder.card.setStrokeColor(ContextCompat.getColor(holder.itemView.getContext(),
                        elegida ? R.color.verde_principal : R.color.borde_sutil));
                holder.tvHora.setTextColor(ContextCompat.getColor(holder.itemView.getContext(),
                        elegida ? R.color.verde_principal : R.color.texto_claro));

                holder.itemView.setOnClickListener(v -> {
                    int anterior = franjaSeleccionadaPos;
                    franjaSeleccionadaPos = holder.getAdapterPosition();
                    if (anterior >= 0) notifyItemChanged(anterior);
                    notifyItemChanged(franjaSeleccionadaPos);
                    listener.onClick(franjaSeleccionadaPos);
                });
            }
        }

        @Override
        public int getItemCount() { return franjas.size(); }

        class FranjaVH extends RecyclerView.ViewHolder {
            MaterialCardView card;
            TextView tvHora;
            FranjaVH(@NonNull View itemView) {
                super(itemView);
                card = itemView.findViewById(R.id.cardFranja);
                tvHora = itemView.findViewById(R.id.tvHoraFranja);
            }
        }
    }
}