package cat.l808.app.ui.perfil;

import android.graphics.Color;
import android.graphics.drawable.GradientDrawable;
import android.view.View;
import android.widget.ImageView;
import android.widget.TextView;

import com.bumptech.glide.Glide;
import com.bumptech.glide.load.engine.DiskCacheStrategy;

import cat.l808.app.api.ApiConfig;
import cat.l808.app.model.Cliente;
import cat.l808.app.util.Formatos;

/**
 * Pinta el avatar del cliente (M-11 y M-12):
 *  - si tiene foto (avatar_url), la descarga con Glide y la muestra redonda;
 *  - si no, un círculo de su color (avatar_color) con sus iniciales («DG»).
 */
public class Avatar {

    public static void pintar(ImageView foto, TextView iniciales, Cliente cliente) {
        if (cliente.avatar_url != null) {
            foto.setVisibility(View.VISIBLE);
            iniciales.setVisibility(View.INVISIBLE);
            // avatar_url viene como "/uploads/avatars/cliente_1.jpg": se le pone delante la dirección de la API
            String url = ApiConfig.BASE_URL + cliente.avatar_url.replaceFirst("^/", "");
            Glide.with(foto)
                    .load(url)
                    .circleCrop()
                    // Sin caché: la foto nueva se guarda con el mismo nombre y si no se vería la antigua
                    .skipMemoryCache(true)
                    .diskCacheStrategy(DiskCacheStrategy.NONE)
                    .into(foto);
        } else {
            foto.setVisibility(View.INVISIBLE);
            iniciales.setVisibility(View.VISIBLE);
            iniciales.setText(Formatos.iniciales(cliente.nombre_artistico));
            iniciales.setBackground(circulo(cliente.avatar_color));
        }
    }

    /** Un círculo relleno del color indicado ("#12D3A0"). */
    public static GradientDrawable circulo(String color) {
        GradientDrawable circulo = new GradientDrawable();
        circulo.setShape(GradientDrawable.OVAL);
        circulo.setColor(Color.parseColor(color));
        return circulo;
    }
}
