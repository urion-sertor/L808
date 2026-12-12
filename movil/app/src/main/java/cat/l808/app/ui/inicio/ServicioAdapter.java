package cat.l808.app.ui.inicio;

import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.recyclerview.widget.RecyclerView;

import java.util.List;
import java.util.Locale;

import cat.l808.app.R;
import cat.l808.app.model.Servicio;

public class ServicioAdapter extends RecyclerView.Adapter<ServicioAdapter.ServicioViewHolder> {

    public interface OnServicioClickListener {
        void onServicioClick(Servicio servicio);
    }

    private final List<Servicio> servicios;
    private final OnServicioClickListener listener;

    public ServicioAdapter(List<Servicio> servicios, OnServicioClickListener listener) {
        this.servicios = servicios;
        this.listener = listener;
    }

    @NonNull
    @Override
    public ServicioViewHolder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        View vista = LayoutInflater.from(parent.getContext())
                .inflate(R.layout.item_servicio, parent, false);
        return new ServicioViewHolder(vista);
    }

    @Override
    public void onBindViewHolder(@NonNull ServicioViewHolder holder, int position) {
        Servicio servicio = servicios.get(position);
        holder.tvNombre.setText(servicio.nombre);
        String subtitulo = formatearDuracion(servicio.duracion_min) + " · " + servicio.descripcion;
        holder.tvSubtitulo.setText(subtitulo);
        holder.tvPrecio.setText(formatearPrecio(servicio.precio));

        holder.itemView.setOnClickListener(v -> {
            if (listener != null) {
                listener.onServicioClick(servicio);
            }
        });
    }

    @Override
    public int getItemCount() {
        return servicios.size();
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

    static class ServicioViewHolder extends RecyclerView.ViewHolder {
        TextView tvNombre, tvSubtitulo, tvPrecio;

        ServicioViewHolder(@NonNull View itemView) {
            super(itemView);
            tvNombre = itemView.findViewById(R.id.tvNombreServicio);
            tvSubtitulo = itemView.findViewById(R.id.tvSubtituloServicio);
            tvPrecio = itemView.findViewById(R.id.tvPrecioServicio);
        }
    }
}