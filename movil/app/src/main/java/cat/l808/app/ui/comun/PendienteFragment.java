package cat.l808.app.ui.comun;

import android.os.Bundle;
import android.view.Gravity;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;

import cat.l808.app.R;

/**
 * Pantalla provisional para las pestañas que todavía no están hechas
 * (Inicio y Mis sesiones, que las hace Adrián). Solo muestra un texto.
 * Cuando exista la pantalla de verdad, en MainActivity se cambia PendienteFragment por la nueva.
 */
public class PendienteFragment extends Fragment {

    private static final String ARG_TEXTO = "texto";

    /** Crea la pantalla con el texto que se quiere enseñar. */
    public static PendienteFragment nuevo(String texto) {
        PendienteFragment fragment = new PendienteFragment();
        Bundle args = new Bundle();
        args.putString(ARG_TEXTO, texto);
        fragment.setArguments(args);
        return fragment;
    }

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        TextView texto = new TextView(requireContext());
        texto.setText(requireArguments().getString(ARG_TEXTO) + "\n\nPantalla pendiente");
        texto.setGravity(Gravity.CENTER);
        texto.setTextSize(16);
        texto.setTextColor(ContextCompat.getColor(requireContext(), R.color.texto_suave));
        return texto;
    }
}
