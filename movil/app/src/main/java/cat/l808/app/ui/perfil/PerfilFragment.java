package cat.l808.app.ui.perfil;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.ProgressBar;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.ViewModelProvider;

import cat.l808.app.App;
import cat.l808.app.R;
import cat.l808.app.model.Cliente;
import cat.l808.app.sesion.SesionManager;
import cat.l808.app.ui.MainActivity;
import cat.l808.app.ui.comun.EstadoUi;
import cat.l808.app.ui.comun.Navegacion;
import cat.l808.app.ui.comun.SinConexionFragment;

/**
 * M-11 · Perfil. Muestra el avatar, el nombre, el email, las sesiones hechas y las opciones.
 */
public class PerfilFragment extends Fragment {

    private ImageView avatarFoto;
    private TextView avatarIniciales, textoNombre, textoEmail, textoSesiones, textoError;
    private ProgressBar cargando;

    private PerfilViewModel viewModel;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_perfil, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        avatarFoto = view.findViewById(R.id.avatar_foto);
        avatarIniciales = view.findViewById(R.id.avatar_iniciales);
        textoNombre = view.findViewById(R.id.texto_nombre);
        textoEmail = view.findViewById(R.id.texto_email);
        textoSesiones = view.findViewById(R.id.texto_sesiones);
        textoError = view.findViewById(R.id.texto_error);
        cargando = view.findViewById(R.id.cargando);

        // CA2: opciones del perfil
        view.findViewById(R.id.opcion_datos).setOnClickListener(v ->
                Navegacion.abrir(this, new DatosAvatarFragment()));
        view.findViewById(R.id.opcion_password).setOnClickListener(v ->
                Navegacion.abrir(this, new CambiarPasswordFragment()));
        view.findViewById(R.id.opcion_sesiones).setOnClickListener(v ->
                ((MainActivity) requireActivity()).irAPestana(R.id.nav_sesiones));
        view.findViewById(R.id.opcion_negocio).setOnClickListener(v ->
                Navegacion.abrir(this, new SobreNegocioFragment()));

        // CA3: cerrar sesión -> se borra el token y se vuelve a M-01
        view.findViewById(R.id.boton_cerrar_sesion).setOnClickListener(v -> {
            viewModel.cerrarSesion();
            App.irAlLogin();
        });

        // Mientras llega la respuesta, se enseñan los datos guardados en el login (si los hay)
        Cliente guardado = SesionManager.getCliente();
        if (guardado != null) {
            pintarCliente(guardado);
        }

        viewModel = new ViewModelProvider(this).get(PerfilViewModel.class);
        viewModel.getEstado().observe(getViewLifecycleOwner(), this::pintar);

        // Se pide el perfil cada vez que se abre la pantalla (así se ven los cambios hechos en M-12)
        viewModel.cargar();
    }

    private void pintar(EstadoUi<Cliente> estado) {
        cargando.setVisibility(estado.tipo == EstadoUi.Tipo.CARGANDO ? View.VISIBLE : View.GONE);
        textoError.setVisibility(View.GONE);

        if (estado.tipo == EstadoUi.Tipo.EXITO) {
            pintarCliente(estado.datos);
        } else if (estado.tipo == EstadoUi.Tipo.ERROR
                && !SinConexionFragment.abrirSiHaceFalta(this, estado.error)) {
            textoError.setText(estado.error.detail);
            textoError.setVisibility(View.VISIBLE);
        }
    }

    /** CA1: avatar, nombre artístico, email y «3 sesiones hechas». */
    private void pintarCliente(Cliente cliente) {
        Avatar.pintar(avatarFoto, avatarIniciales, cliente);
        textoNombre.setText(cliente.nombre_artistico);
        textoEmail.setText(cliente.email);
        if (cliente.sesiones_hechas == 1) {
            textoSesiones.setText("1 sesión hecha");
        } else {
            textoSesiones.setText(cliente.sesiones_hechas + " sesiones hechas");
        }
    }
}
