package cat.l808.app.ui.auth;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.EditText;
import android.widget.ProgressBar;
import android.widget.TextView;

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
 * M-15 · Recuperar contraseña. Se escribe el email y se pide el código.
 */
public class RecuperarFragment extends Fragment {

    private static final String ARG_EMAIL = "email";

    private TextInputLayout cajaEmail;
    private EditText campoEmail;
    private TextView textoError;
    private ProgressBar cargando;
    private Button botonEnviar;

    private RecuperarViewModel viewModel;

    /** CA1: se abre con el email que ya estuviera escrito en M-01. */
    public static RecuperarFragment nuevo(String email) {
        RecuperarFragment fragment = new RecuperarFragment();
        Bundle args = new Bundle();
        args.putString(ARG_EMAIL, email);
        fragment.setArguments(args);
        return fragment;
    }

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_recuperar, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        cajaEmail = view.findViewById(R.id.caja_email);
        campoEmail = view.findViewById(R.id.campo_email);
        textoError = view.findViewById(R.id.texto_error);
        cargando = view.findViewById(R.id.cargando);
        botonEnviar = view.findViewById(R.id.boton_enviar);

        if (savedInstanceState == null && getArguments() != null && Campos.texto(campoEmail).isEmpty()) {
            campoEmail.setText(getArguments().getString(ARG_EMAIL));
        }

        view.findViewById(R.id.boton_atras).setOnClickListener(v -> Navegacion.volver(this));
        botonEnviar.setOnClickListener(v -> enviar());

        viewModel = new ViewModelProvider(this).get(RecuperarViewModel.class);
        viewModel.getEstado().observe(getViewLifecycleOwner(), this::pintar);
    }

    private void enviar() {
        Campos.limpiarErrores(cajaEmail);
        textoError.setVisibility(View.GONE);
        if (!Campos.obligatorio(cajaEmail, campoEmail)) {
            return;
        }
        viewModel.enviarCodigo(Campos.texto(campoEmail));
    }

    private void pintar(EstadoUi<Mensaje> estado) {
        if (estado == null) {
            return;   // estado ya usado (ver olvidarEstado)
        }
        boolean esperando = estado.tipo == EstadoUi.Tipo.CARGANDO;
        cargando.setVisibility(esperando ? View.VISIBLE : View.GONE);
        botonEnviar.setEnabled(!esperando);

        if (estado.tipo == EstadoUi.Tipo.EXITO) {
            // CA2: con 200 se abre M-16 pasando el email
            viewModel.olvidarEstado();
            Navegacion.abrir(this, NuevaPasswordFragment.nuevo(Campos.texto(campoEmail)));
        } else if (estado.tipo == EstadoUi.Tipo.ERROR) {
            mostrarError(estado.error);
        }
    }

    private void mostrarError(ApiError error) {
        if (SinConexionFragment.abrirSiHaceFalta(this, error)) {
            return;
        }
        if (error.errorDe("email") != null) {
            // CA3: con 400 el error sale bajo el campo email
            cajaEmail.setError(error.errorDe("email"));
        } else {
            textoError.setText(error.detail);
            textoError.setVisibility(View.VISIBLE);
        }
    }
}
