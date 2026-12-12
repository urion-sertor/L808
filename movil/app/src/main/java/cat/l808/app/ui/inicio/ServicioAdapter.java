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

/**
 * Adaptador del RecyclerView de Inicio (M-03).
 * Convierte la lista de servicios en tarjetas visuales (item_servicio.xml).
 */
public class ServicioAdapter extends RecyclerView.Adapter<ServicioAdapter.ServicioViewHolder> {

    /** Interfaz para avisar a InicioFragment cuando el usuario toca un servicio. */
    public interface OnServicioClickListener {
        void onServicioClick(Servicio servicio);
    }

    private final List<Servicio> servicios;
    private final OnServicioClickListener listener;

    public ServicioAdapter(List<Servicio> servicios, OnServicioClickListener listener) {
        this.servicios = servicios;
        this.listener = listener;
    }

    /** Crea el contenedor visual de una tarjeta inflando item_servicio.xml. */
    @NonNull
    @Override
    public ServicioViewHolder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        View vista = LayoutInflater.from(parent.getContext())
                .inflate(R.layout.item_servicio, parent, false);
        return new ServicioViewHolder(vista);
    }

    /** Rellena los datos de cada servicio en su tarjeta correspondiente según la posición. */
    @Override
    public void onBindViewHolder(@NonNull ServicioViewHolder holder, int position) {
        Servicio servicio = servicios.get(position);
        holder.tvNombre.setText(servicio.nombre);
        String subtitulo = formatearDuracion(servicio.duracion_min) + " · " + servicio.descripcion;
        holder.tvSubtitulo.setText(subtitulo);
        holder.tvPrecio.setText(formatearPrecio(servicio.precio));

        // Al pulsar la tarjeta, notificamos al fragmento para abrir el detalle (M-04)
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

    /** Guarda las referencias de los TextView de cada tarjeta para no buscarlos cada vez. */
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