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
import cat.l808.app.model.Sesion;
import cat.l808.app.ui.comun.Campos;
import cat.l808.app.ui.comun.EstadoUi;
import cat.l808.app.ui.comun.Navegacion;
import cat.l808.app.ui.comun.SinConexionFragment;

/**
 * M-01 · Inicio de sesión. Solo pinta la pantalla y avisa al ViewModel; la llamada la hace LoginViewModel.
 */
public class LoginFragment extends Fragment {

    private static final String ARG_EMAIL = "email";
    private static final String ARG_AVISO = "aviso";

    private TextInputLayout cajaEmail, cajaPassword;
    private EditText campoEmail, campoPassword;
    private TextView textoError;
    private ProgressBar cargando;
    private Button botonEntrar;

    private LoginViewModel viewModel;

    /**
     * Login con el email ya escrito y un aviso verde arriba.
     * Se usa al volver de M-16 («Contraseña cambiada. Ya puedes iniciar sesión.»).
     */
    public static LoginFragment nuevo(String email, String aviso) {
        LoginFragment fragment = new LoginFragment();
        Bundle args = new Bundle();
        args.putString(ARG_EMAIL, email);
        args.putString(ARG_AVISO, aviso);
        fragment.setArguments(args);
        return fragment;
    }

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_login, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        // 1. Buscar las vistas del layout
        cajaEmail = view.findViewById(R.id.caja_email);
        cajaPassword = view.findViewById(R.id.caja_password);
        campoEmail = view.findViewById(R.id.campo_email);
        campoPassword = view.findViewById(R.id.campo_password);
        textoError = view.findViewById(R.id.texto_error);
        cargando = view.findViewById(R.id.cargando);
        botonEntrar = view.findViewById(R.id.boton_entrar);
        TextView textoAviso = view.findViewById(R.id.texto_aviso);

        // 2. Si venimos de M-16: email escrito y aviso verde (solo la primera vez que se crea la pantalla)
        if (getArguments() != null && savedInstanceState == null) {
            campoEmail.setText(getArguments().getString(ARG_EMAIL));
            textoAviso.setText(getArguments().getString(ARG_AVISO));
            textoAviso.setVisibility(View.VISIBLE);
        }

        // 3. Botones y enlaces
        botonEntrar.setOnClickListener(v -> entrar());
        view.findViewById(R.id.enlace_registro).setOnClickListener(v ->
                Navegacion.abrir(this, new RegistroFragment()));
        view.findViewById(R.id.enlace_olvidada).setOnClickListener(v ->
                Navegacion.abrir(this, RecuperarFragment.nuevo(Campos.texto(campoEmail))));

        // 4. Escuchar el estado del ViewModel y pintarlo
        viewModel = new ViewModelProvider(this).get(LoginViewModel.class);
        viewModel.getEstado().observe(getViewLifecycleOwner(), this::pintar);
    }

    /** Comprueba que no hay campos vacíos y pide el login al ViewModel. */
    private void entrar() {
        Campos.limpiarErrores(cajaEmail, cajaPassword);
        textoError.setVisibility(View.GONE);

        boolean emailOk = Campos.obligatorio(cajaEmail, campoEmail);
        boolean passwordOk = Campos.obligatorio(cajaPassword, campoPassword);
        if (!emailOk || !passwordOk) {
            return;   // CA4: con algún campo vacío no se llama a la API
        }

        viewModel.entrar(Campos.texto(campoEmail), campoPassword.getText().toString());
    }

    /** Pinta la pantalla según el estado: cargando, éxito o error. */
    private void pintar(EstadoUi<Sesion> estado) {
        boolean esperando = estado.tipo == EstadoUi.Tipo.CARGANDO;
        cargando.setVisibility(esperando ? View.VISIBLE : View.GONE);
        botonEntrar.setEnabled(!esperando);

        if (estado.tipo == EstadoUi.Tipo.EXITO) {
            // CA2: token guardado -> se abre la app en Inicio
            ((AuthActivity) requireActivity()).irALaApp();
        } else if (estado.tipo == EstadoUi.Tipo.ERROR) {
            mostrarError(estado.error);
        }
    }

    private void mostrarError(ApiError error) {
        if (SinConexionFragment.abrirSiHaceFalta(this, error)) {
            return;
        }
        if (error.tieneErroresDeCampo()) {
            // 400 con errores: cada mensaje bajo su campo (por ejemplo «Email no válido»)
            cajaEmail.setError(error.errorDe("email"));
            cajaPassword.setError(error.errorDe("password"));
        } else {
            // CA3: 401 «Email o contraseña incorrectos.» bajo el formulario. El email no se borra
            textoError.setText(error.detail);
            textoError.setVisibility(View.VISIBLE);
        }
    }
}
