package cat.l808.app.ui.perfil;

import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;

import cat.l808.app.R;
import cat.l808.app.ui.comun.Navegacion;

/**
 * M-14 · Sobre el negocio. Solo textos fijos (no llama a la API, por eso no tiene ViewModel).
 */
public class SobreNegocioFragment extends Fragment {

    private static final String TELEFONO_ESTUDIO = "900000808";

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_sobre_negocio, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        view.findViewById(R.id.boton_atras).setOnClickListener(v -> Navegacion.volver(this));

        // CA2: abre el marcador del teléfono con el número escrito (no llama solo: lo decide el usuario)
        view.findViewById(R.id.boton_llamar).setOnClickListener(v -> {
            Intent marcar = new Intent(Intent.ACTION_DIAL, Uri.parse("tel:" + TELEFONO_ESTUDIO));
            startActivity(marcar);
        });
    }
}
