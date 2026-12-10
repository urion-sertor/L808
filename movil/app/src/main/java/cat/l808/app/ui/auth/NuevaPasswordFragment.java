package cat.l808.app.ui.auth;

import android.os.Bundle;
import android.os.CountDownTimer;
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
 * M-16 · Nueva contraseña. Se escribe el código del email y la contraseña nueva dos veces.
 */
public class NuevaPasswordFragment extends Fragment {

    private static final String ARG_EMAIL = "email";
    private static final int SEGUNDOS_REENVIO = 60;

    private String email;
    private TextInputLayout cajaCodigo, cajaNueva, cajaRepite;
    private EditText campoCodigo, campoNueva, campoRepite;
    private TextView textoError, enlaceReenviar;
    private ProgressBar cargando;
    private Button botonCambiar;
    private CountDownTimer cuentaAtras;

    private NuevaPasswordViewModel viewModel;
    private RecuperarViewModel reenvioViewModel;   // el mismo de M-15, para «Reenviar código»

    public static NuevaPasswordFragment nuevo(String email) {
        NuevaPasswordFragment fragment = new NuevaPasswordFragment();
        Bundle args = new Bundle();
        args.putString(ARG_EMAIL, email);
        fragment.setArguments(args);
        return fragment;
    }

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_nueva_password, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        email = requireArguments().getString(ARG_EMAIL);

        cajaCodigo = view.findViewById(R.id.caja_codigo);
        cajaNueva = view.findViewById(R.id.caja_nueva);
        cajaRepite = view.findViewById(R.id.caja_repite);
        campoCodigo = view.findViewById(R.id.campo_codigo);
        campoNueva = view.findViewById(R.id.campo_nueva);
        campoRepite = view.findViewById(R.id.campo_repite);
        textoError = view.findViewById(R.id.texto_error);
        enlaceReenviar = view.findViewById(R.id.enlace_reenviar);
        cargando = view.findViewById(R.id.cargando);
        botonCambiar = view.findViewById(R.id.boton_cambiar);

        // CA1: «Hemos enviado un código a djgroma@gmail.com»
        TextView explicacion = view.findViewById(R.id.texto_explicacion);
        explicacion.setText("Hemos enviado un código a " + email);

        view.findViewById(R.id.boton_atras).setOnClickListener(v -> Navegacion.volver(this));
        botonCambiar.setOnClickListener(v -> cambiar());
        enlaceReenviar.setOnClickListener(v -> reenvioViewModel.enviarCodigo(email));

        viewModel = new ViewModelProvider(this).get(NuevaPasswordViewModel.class);
        viewModel.getEstado().observe(getViewLifecycleOwner(), this::pintar);

        reenvioViewModel = new ViewModelProvider(this).get(RecuperarViewModel.class);
        reenvioViewModel.getEstado().observe(getViewLifecycleOwner(), this::pintarReenvio);

        // CA5: «Reenviar código» empieza desactivado 60 segundos (el código se acaba de enviar)
        empezarCuentaAtras();
    }

    private void cambiar() {
        Campos.limpiarErrores(cajaCodigo, cajaNueva, cajaRepite);
        textoError.setVisibility(View.GONE);

        boolean codigoOk = Campos.obligatorio(cajaCodigo, campoCodigo);
        boolean nuevaOk = Campos.obligatorio(cajaNueva, campoNueva);
        boolean repiteOk = Campos.obligatorio(cajaRepite, campoRepite);
        if (!codigoOk || !nuevaOk || !repiteOk) {
            return;
        }

        // CA2: si no coinciden se avisa SIN llamar a la API
        String nueva = campoNueva.getText().toString();
        if (!nueva.equals(campoRepite.getText().toString())) {
            viewModel.errorLocal(ApiError.local("repite", "Las contraseñas no coinciden"));
            return;
        }

        viewModel.cambiar(email, Campos.texto(campoCodigo), nueva);
    }

    private void pintar(EstadoUi<Mensaje> estado) {
        boolean esperando = estado.tipo == EstadoUi.Tipo.CARGANDO;
        cargando.setVisibility(esperando ? View.VISIBLE : View.GONE);
        botonCambiar.setEnabled(!esperando);

        if (estado.tipo == EstadoUi.Tipo.EXITO) {
            // CA3: vuelve a M-01 con el email escrito y el aviso «Contraseña cambiada. Ya puedes iniciar sesión.»
            ((AuthActivity) requireActivity()).volverAlLogin(email, estado.datos.detail);
        } else if (estado.tipo == EstadoUi.Tipo.ERROR) {
            mostrarError(estado.error);
        }
    }

    private void mostrarError(ApiError error) {
        if (SinConexionFragment.abrirSiHaceFalta(this, error)) {
            return;
        }
        if (error.tieneErroresDeCampo()) {
            // Errores por campo: de la API («El código tiene 6 cifras», «Mínimo 8 caracteres») o de la app
            cajaCodigo.setError(error.errorDe("codigo"));
            cajaNueva.setError(error.errorDe("password_nueva"));
            cajaRepite.setError(error.errorDe("repite"));
        } else {
            // CA4: «Código incorrecto o caducado.», «Demasiados intentos. Pide un código nuevo.»
            textoError.setText(error.detail);
            textoError.setVisibility(View.VISIBLE);
        }
    }

    /** Resultado de «Reenviar código». */
    private void pintarReenvio(EstadoUi<Mensaje> estado) {
        if (estado == null) {
            return;
        }
        if (estado.tipo == EstadoUi.Tipo.CARGANDO) {
            enlaceReenviar.setEnabled(false);
        } else if (estado.tipo == EstadoUi.Tipo.EXITO) {
            Toast.makeText(requireContext(), estado.datos.detail, Toast.LENGTH_LONG).show();
            reenvioViewModel.olvidarEstado();   // para no repetir el aviso al girar la pantalla
            empezarCuentaAtras();
        } else if (estado.tipo == EstadoUi.Tipo.ERROR) {
            enlaceReenviar.setEnabled(true);
            reenvioViewModel.olvidarEstado();
            mostrarError(estado.error);
        }
    }

    /** Desactiva «Reenviar código» y enseña los segundos que faltan: «Reenviar código (59 s)». */
    private void empezarCuentaAtras() {
        if (cuentaAtras != null) {
            cuentaAtras.cancel();
        }
        enlaceReenviar.setEnabled(false);
        enlaceReenviar.setAlpha(0.5f);

        cuentaAtras = new CountDownTimer(SEGUNDOS_REENVIO * 1000L, 1000) {
            @Override
            public void onTick(long msQueFaltan) {
                enlaceReenviar.setText("Reenviar código (" + (msQueFaltan / 1000 + 1) + " s)");
            }

            @Override
            public void onFinish() {
                enlaceReenviar.setText("Reenviar código");
                enlaceReenviar.setEnabled(true);
                enlaceReenviar.setAlpha(1f);
            }
        }.start();
    }

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        // Al salir de la pantalla se para la cuenta atrás (si no, seguiría tocando vistas que ya no existen)
        if (cuentaAtras != null) {
            cuentaAtras.cancel();
        }
    }
}
