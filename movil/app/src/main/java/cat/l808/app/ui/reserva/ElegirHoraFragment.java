package cat.l808.app.ui.reserva;

import android.graphics.Paint;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import android.widget.TextView;
import android.widget.Toast;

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
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.time.format.TextStyle;
import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

import cat.l808.app.R;
import cat.l808.app.model.Franja;

public class ElegirHoraFragment extends Fragment {

    private static final String ARG_ID = "id_servicio";
    private static final String ARG_NOMBRE = "nombre";
    private static final String ARG_DURACION = "duracion_min";
    private static final String ARG_PRECIO = "precio";

    private int idServicio;
    private String nombreServicio;
    private int duracionMin;
    private double precioServicio;

    private List<LocalDate> diasApertura;
    private int diaSeleccionadoPos = 0;
    private List<Franja> franjasActuales = new ArrayList<>();
    private int franjaSeleccionadaPos = -1;

    private TextView tvTituloHorasLibres;
    private TextView tvResumenTuSesion;
    private LinearLayout layoutResumenSesion;
    private MaterialButton btnConfirmar;
    private MaterialCardView cardError;
    private TextView tvMensajeError;
    private FranjaAdapter franjaAdapter;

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
        cardError = view.findViewById(R.id.cardErrorReserva);
        tvMensajeError = view.findViewById(R.id.tvMensajeErrorReserva);
        layoutResumenSesion = view.findViewById(R.id.layoutResumenSesion);
        tvResumenTuSesion = view.findViewById(R.id.tvResumenTuSesion);
        btnConfirmar = view.findViewById(R.id.btnConfirmarReserva);

        tvResumenServicio.setText(nombreServicio + " · " + formatearDuracion(duracionMin) + " · " + formatearPrecio(precioServicio));

        btnVolver.setOnClickListener(v -> requireActivity().getSupportFragmentManager().popBackStack());

        diasApertura = generarProximos7DiasApertura();
        rvDias.setLayoutManager(new LinearLayoutManager(requireContext(), LinearLayoutManager.HORIZONTAL, false));
        DiaAdapter diaAdapter = new DiaAdapter(diasApertura, pos -> {
            diaSeleccionadoPos = pos;
            franjaSeleccionadaPos = -1;
            cardError.setVisibility(View.GONE);
            actualizarEstadoSeleccion();
            cargarFranjasMaquetado(diasApertura.get(pos));
        });
        rvDias.setAdapter(diaAdapter);

        rvFranjas.setLayoutManager(new GridLayoutManager(requireContext(), 3));
        franjaAdapter = new FranjaAdapter(franjasActuales, pos -> {
            franjaSeleccionadaPos = pos;
            cardError.setVisibility(View.GONE);
            actualizarEstadoSeleccion();
        });
        rvFranjas.setAdapter(franjaAdapter);

        cargarFranjasMaquetado(diasApertura.get(0));

        btnConfirmar.setOnClickListener(v -> {
            if (franjaSeleccionadaPos < 0) return;
            Franja elegida = franjasActuales.get(franjaSeleccionadaPos);
            String horaElegida = extraerHora(elegida.inicio);

            if ("01:00".equals(horaElegida)) {
                elegida.libre = false;
                franjaSeleccionadaPos = -1;
                franjaAdapter.notifyDataSetChanged();
                actualizarEstadoSeleccion();
                tvMensajeError.setText("Estudio lleno. A las 01:00 la cabina ya está reservada. Elige otra hora.");
                cardError.setVisibility(View.VISIBLE);
                return;
            }

            Toast.makeText(requireContext(), "Reserva confirmada (M-07): " + horaElegida, Toast.LENGTH_SHORT).show();
        });
    }

    private void cargarFranjasMaquetado(LocalDate fecha) {
        Locale es = new Locale("es", "ES");
        String diaNombre = fecha.getDayOfWeek().getDisplayName(TextStyle.FULL, es);
        diaNombre = diaNombre.substring(0, 1).toUpperCase(es) + diaNombre.substring(1);
        tvTituloHorasLibres.setText("Horas libres · " + diaNombre + " " + fecha.getDayOfMonth());

        franjasActuales.clear();
        String[] horas = {"19:00", "20:00", "21:00", "22:00", "23:00", "00:00", "01:00", "02:00", "03:00"};
        DateTimeFormatter fmt = DateTimeFormatter.ofPattern("HH:mm");

        for (String h : horas) {
            LocalTime inicio = LocalTime.parse(h, fmt);
            LocalTime fin = inicio.plusMinutes(duracionMin);

            Franja f = new Franja();
            f.inicio = fecha + "T" + h + ":00";
            f.fin = fecha + "T" + fin.format(fmt) + ":00";
            f.libre = !h.equals("21:00") && !h.equals("00:00");
            franjasActuales.add(f);
        }
        franjaAdapter.notifyDataSetChanged();
    }

    private void actualizarEstadoSeleccion() {
        if (franjaSeleccionadaPos >= 0 && franjaSeleccionadaPos < franjasActuales.size()) {
            LocalDate fecha = diasApertura.get(diaSeleccionadoPos);
            Franja f = franjasActuales.get(franjaSeleccionadaPos);
            Locale es = new Locale("es", "ES");
            String diaCorto = fecha.getDayOfWeek().getDisplayName(TextStyle.SHORT, es);
            diaCorto = diaCorto.substring(0, 1).toUpperCase(es) + diaCorto.substring(1).replace(".", "");

            tvResumenTuSesion.setText(diaCorto + " " + fecha.getDayOfMonth() + " · " + extraerHora(f.inicio) + " – " + extraerHora(f.fin));
            layoutResumenSesion.setVisibility(View.VISIBLE);
            btnConfirmar.setEnabled(true);
            btnConfirmar.setAlpha(1.0f);
        } else {
            layoutResumenSesion.setVisibility(View.INVISIBLE);
            btnConfirmar.setEnabled(false);
            btnConfirmar.setAlpha(0.45f);
        }
    }

    private String extraerHora(String valor) {
        if (valor == null) return "";
        if (valor.contains("T") && valor.length() >= 16) {
            return valor.substring(11, 16);
        }
        return valor;
    }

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
                holder.tvHora.setPaintFlags(holder.tvHora.getPaintFlags() | Paint.STRIKE_THRU_TEXT_FLAG);
                holder.tvHora.setTextColor(ContextCompat.getColor(holder.itemView.getContext(), R.color.texto_secundario));
                holder.card.setCardBackgroundColor(ContextCompat.getColor(holder.itemView.getContext(), R.color.fondo_oscuro));
                holder.card.setStrokeColor(ContextCompat.getColor(holder.itemView.getContext(), R.color.borde_sutil));
                holder.itemView.setEnabled(false);
                holder.itemView.setAlpha(0.5f);
            } else {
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