package cat.l808.app.ui.perfil;

import android.os.Bundle;
import android.text.Editable;
import android.text.TextWatcher;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.EditText;
import android.widget.ProgressBar;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.ViewModelProvider;

import com.google.android.material.textfield.TextInputLayout;

import cat.l808.app.R;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.Mensaje;
import cat.l808.app.ui.comun.Campos;
import cat.l808.app.ui.comun.EstadoUi;
import cat.l808.app.ui.comun.Navegacion;
import cat.l808.app.ui.comun.SinConexionFragment;

/**
 * M-13 · Cambiar contraseña.
 */
public class CambiarPasswordFragment extends Fragment {

    private static final int MINIMO = 8;   // la API pide al menos 8 caracteres

    private TextInputLayout cajaActual, cajaNueva, cajaRepite;
    private EditText campoActual, campoNueva, campoRepite;
    private TextView textoError;
    private ProgressBar cargando;
    private Button botonGuardar;

    private CambiarPasswordViewModel viewModel;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_cambiar_password, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        cajaActual = view.findViewById(R.id.caja_actual);
        cajaNueva = view.findViewById(R.id.caja_nueva);
        cajaRepite = view.findViewById(R.id.caja_repite);
        campoActual = view.findViewById(R.id.campo_actual);
        campoNueva = view.findViewById(R.id.campo_nueva);
        campoRepite = view.findViewById(R.id.campo_repite);
        textoError = view.findViewById(R.id.texto_error);
        cargando = view.findViewById(R.id.cargando);
        botonGuardar = view.findViewById(R.id.boton_guardar);

        view.findViewById(R.id.boton_atras).setOnClickListener(v -> Navegacion.volver(this));
        botonGuardar.setOnClickListener(v -> guardar());

        // Mientras se escribe la nueva, sale «✓ Mínimo 8 caracteres» en verde al llegar a 8 (como en el Figma)
        campoNueva.addTextChangedListener(new TextWatcher() {
            @Override
            public void afterTextChanged(Editable texto) {
                cajaNueva.setHelperText(texto.length() >= MINIMO ? "✓ Mínimo 8 caracteres" : null);
            }

            @Override
            public void beforeTextChanged(CharSequence s, int start, int count, int after) { }

            @Override
            public void onTextChanged(CharSequence s, int start, int before, int count) { }
        });

        viewModel = new ViewModelProvider(this).get(CambiarPasswordViewModel.class);
        viewModel.getEstado().observe(getViewLifecycleOwner(), this::pintar);
    }

    private void guardar() {
        Campos.limpiarErrores(cajaActual, cajaNueva, cajaRepite);
        textoError.setVisibility(View.GONE);

        boolean actualOk = Campos.obligatorio(cajaActual, campoActual);
        boolean nuevaOk = Campos.obligatorio(cajaNueva, campoNueva);
        boolean repiteOk = Campos.obligatorio(cajaRepite, campoRepite);
        if (!actualOk || !nuevaOk || !repiteOk) {
            return;
        }

        // CA2: si no coinciden, se avisa sin llamar a la API
        String nueva = campoNueva.getText().toString();
        if (!nueva.equals(campoRepite.getText().toString())) {
            viewModel.errorLocal(ApiError.local("repite", "Las contraseñas no coinciden"));
            return;
        }

        // CA3: PUT /api/clientes/me/password
        viewModel.cambiar(campoActual.getText().toString(), nueva);
    }

    private void pintar(EstadoUi<Mensaje> estado) {
        boolean esperando = estado.tipo == EstadoUi.Tipo.CARGANDO;
        cargando.setVisibility(esperando ? View.VISIBLE : View.GONE);
        botonGuardar.setEnabled(!esperando);

        if (estado.tipo == EstadoUi.Tipo.EXITO) {
            // CA4: «Contraseña cambiada.» y vuelta al perfil
            Toast.makeText(requireContext(), estado.datos.detail, Toast.LENGTH_LONG).show();
            Navegacion.volver(this);
        } else if (estado.tipo == EstadoUi.Tipo.ERROR) {
            mostrarError(estado.error);
        }
    }

    private void mostrarError(ApiError error) {
        if (SinConexionFragment.abrirSiHaceFalta(this, error)) {
            return;
        }
        if (error.tieneErroresDeCampo()) {
            cajaActual.setError(error.errorDe("password_actual"));
            cajaNueva.setError(error.errorDe("password_nueva"));
            cajaRepite.setError(error.errorDe("repite"));
        } else {
            // CA4: 400 «La contraseña actual no es correcta.»
            textoError.setText(error.detail);
            textoError.setVisibility(View.VISIBLE);
        }
    }
}
