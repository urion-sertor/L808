package cat.l808.app.ui.sesiones;

import android.graphics.Color;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.core.content.ContextCompat;
import androidx.recyclerview.widget.RecyclerView;

import java.time.LocalDateTime;
import java.time.format.TextStyle;
import java.util.List;
import java.util.Locale;

import cat.l808.app.R;
import cat.l808.app.model.Reserva;
import cat.l808.app.util.Formatos;

/**
 * Adaptador del RecyclerView de Mis sesiones (M-08 y M-09).
 * Pinta cada reserva con su estado en color (CONFIRMADA, REALIZADA o CANCELADA).
 */
public class ReservaAdapter extends RecyclerView.Adapter<ReservaAdapter.ReservaVH> {

    public interface OnReservaClick {
        void onClick(Reserva reserva);
    }

    private final List<Reserva> reservas;
    private final OnReservaClick listener;

    public ReservaAdapter(List<Reserva> reservas, OnReservaClick listener) {
        this.reservas = reservas;
        this.listener = listener;
    }

    @NonNull
    @Override
    public ReservaVH onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        View v = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_reserva, parent, false);
        return new ReservaVH(v);
    }

    @Override
    public void onBindViewHolder(@NonNull ReservaVH holder, int position) {
        Reserva r = reservas.get(position);

        holder.tvServicio.setText(r.servicio != null ? r.servicio.nombre : "Sesión en cabina");
        holder.tvFechaHora.setText(formatearFechaHora(r.inicio, r.fin));
        holder.tvCodigo.setText(r.codigo_reserva);
        holder.tvPrecio.setText(formatearPrecio(r.precio));

        String estado = r.estado != null ? r.estado.toUpperCase(Locale.ROOT) : "CONFIRMADA";
        holder.tvEstado.setText(Formatos.estado(estado));   // «Confirmada», «Cancelada»…

        // Colorea la etiqueta según el estado de la reserva
        if ("CANCELADA".equals(estado)) {
            holder.tvEstado.setBackgroundColor(Color.parseColor("#2A1515"));
            holder.tvEstado.setTextColor(Color.parseColor("#FF6B6B"));
        } else if ("REALIZADA".equals(estado)) {
            holder.tvEstado.setBackgroundColor(Color.parseColor("#23272F"));
            holder.tvEstado.setTextColor(ContextCompat.getColor(holder.itemView.getContext(), R.color.texto_secundario));
        } else {
            holder.tvEstado.setBackgroundColor(Color.parseColor("#0E2E26"));
            holder.tvEstado.setTextColor(ContextCompat.getColor(holder.itemView.getContext(), R.color.verde_principal));
        }

        // Al pulsar una tarjeta, abre M-10 (Detalle de reserva)
        holder.itemView.setOnClickListener(v -> {
            if (listener != null) {
                listener.onClick(r);
            }
        });
    }

    @Override
    public int getItemCount() {
        return reservas.size();
    }

    private String formatearFechaHora(String inicio, String fin) {
        try {
            LocalDateTime dt = LocalDateTime.parse(inicio);
            Locale es = new Locale("es", "ES");
            String dia = dt.getDayOfWeek().getDisplayName(TextStyle.SHORT, es).replace(".", "");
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

    static class ReservaVH extends RecyclerView.ViewHolder {
        TextView tvServicio, tvEstado, tvFechaHora, tvCodigo, tvPrecio;

        ReservaVH(@NonNull View itemView) {
            super(itemView);
            tvServicio = itemView.findViewById(R.id.tvItemReservaServicio);
            tvEstado = itemView.findViewById(R.id.tvItemReservaEstado);
            tvFechaHora = itemView.findViewById(R.id.tvItemReservaFechaHora);
            tvCodigo = itemView.findViewById(R.id.tvItemReservaCodigo);
            tvPrecio = itemView.findViewById(R.id.tvItemReservaPrecio);
        }
    }
}