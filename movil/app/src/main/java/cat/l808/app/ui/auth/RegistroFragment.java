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
 * M-02 · Registro. Los errores de la API salen en rojo debajo de cada campo, como en el Figma.
 */
public class RegistroFragment extends Fragment {

    private TextInputLayout cajaNombre, cajaEmail, cajaTelefono, cajaPassword;
    private EditText campoNombre, campoEmail, campoTelefono, campoPassword;
    private TextView textoError;
    private ProgressBar cargando;
    private Button botonCrear;

    private RegistroViewModel viewModel;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_registro, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        cajaNombre = view.findViewById(R.id.caja_nombre);
        cajaEmail = view.findViewById(R.id.caja_email);
        cajaTelefono = view.findViewById(R.id.caja_telefono);
        cajaPassword = view.findViewById(R.id.caja_password);
        campoNombre = view.findViewById(R.id.campo_nombre);
        campoEmail = view.findViewById(R.id.campo_email);
        campoTelefono = view.findViewById(R.id.campo_telefono);
        campoPassword = view.findViewById(R.id.campo_password);
        textoError = view.findViewById(R.id.texto_error);
        cargando = view.findViewById(R.id.cargando);
        botonCrear = view.findViewById(R.id.boton_crear);

        botonCrear.setOnClickListener(v -> crearCuenta());
        // CA5: «¿Ya tienes cuenta? Inicia sesión» vuelve a M-01
        view.findViewById(R.id.enlace_login).setOnClickListener(v -> Navegacion.volver(this));

        viewModel = new ViewModelProvider(this).get(RegistroViewModel.class);
        viewModel.getEstado().observe(getViewLifecycleOwner(), this::pintar);
    }

    private void crearCuenta() {
        Campos.limpiarErrores(cajaNombre, cajaEmail, cajaTelefono, cajaPassword);
        textoError.setVisibility(View.GONE);

        boolean nombreOk = Campos.obligatorio(cajaNombre, campoNombre);
        boolean emailOk = Campos.obligatorio(cajaEmail, campoEmail);
        boolean passwordOk = Campos.obligatorio(cajaPassword, campoPassword);
        if (!nombreOk || !emailOk || !passwordOk) {
            return;
        }

        // El teléfono es opcional: si está vacío se envía null
        String telefono = Campos.texto(campoTelefono);
        if (telefono.isEmpty()) {
            telefono = null;
        }

        viewModel.crearCuenta(Campos.texto(campoNombre), Campos.texto(campoEmail),
                telefono, campoPassword.getText().toString());
    }

    private void pintar(EstadoUi<Sesion> estado) {
        boolean esperando = estado.tipo == EstadoUi.Tipo.CARGANDO;
        cargando.setVisibility(esperando ? View.VISIBLE : View.GONE);
        botonCrear.setEnabled(!esperando);

        if (estado.tipo == EstadoUi.Tipo.EXITO) {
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
            // CA3: 400 con errores -> cada mensaje bajo su campo («Email no válido», «Mínimo 8 caracteres»)
            cajaNombre.setError(error.errorDe("nombre_artistico"));
            cajaEmail.setError(error.errorDe("email"));
            cajaTelefono.setError(error.errorDe("telefono"));
            cajaPassword.setError(error.errorDe("password"));
        } else if (error.codigo == 409 && error.detail.contains("nombre artístico")) {
            // CA4: «Ese nombre artístico ya está cogido.» bajo el nombre
            cajaNombre.setError(error.detail);
        } else if (error.codigo == 409 && error.detail.contains("email")) {
            // CA4: «Ya existe una cuenta con ese email.» bajo el email
            cajaEmail.setError(error.detail);
        } else {
            textoError.setText(error.detail);
            textoError.setVisibility(View.VISIBLE);
        }
    }
}
