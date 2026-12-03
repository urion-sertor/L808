package cat.l808.app.ui.perfil;

import android.graphics.Color;
import android.graphics.drawable.GradientDrawable;
import android.net.Uri;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.EditText;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.ProgressBar;
import android.widget.TextView;

import androidx.activity.result.ActivityResultLauncher;
import androidx.activity.result.contract.ActivityResultContracts;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.ViewModelProvider;

import com.google.android.material.textfield.TextInputLayout;

import java.io.ByteArrayOutputStream;
import java.io.InputStream;
import java.util.HashMap;
import java.util.Map;

import cat.l808.app.R;
import cat.l808.app.api.ApiError;
import cat.l808.app.model.Cliente;
import cat.l808.app.sesion.SesionManager;
import cat.l808.app.ui.comun.Campos;
import cat.l808.app.ui.comun.EstadoUi;
import cat.l808.app.ui.comun.Navegacion;
import cat.l808.app.ui.comun.SinConexionFragment;
import cat.l808.app.util.Formatos;

/**
 * M-12 · Datos y avatar. Editar los datos del cliente, elegir un color o subir una foto.
 */
public class DatosAvatarFragment extends Fragment {

    private Cliente original;          // los datos tal y como estaban al abrir la pantalla
    private String colorElegido;       // color tocado por el usuario (null si no ha tocado ninguno)

    private ImageView avatarFoto;
    private TextView avatarIniciales, textoError;
    private LinearLayout filaColores;
    private TextInputLayout cajaNombre, cajaNombreCompleto, cajaEmail, cajaTelefono;
    private EditText campoNombre, campoNombreCompleto, campoEmail, campoTelefono;
    private ProgressBar cargando;
    private Button botonGuardar;

    private DatosAvatarViewModel viewModel;

    /**
     * Abre la galería para elegir una imagen. Se tiene que preparar al crear el Fragment
     * (Android lo exige así); cuando el usuario elige una, se llama a fotoElegida(uri).
     */
    private final ActivityResultLauncher<String> elegirFoto =
            registerForActivityResult(new ActivityResultContracts.GetContent(), this::fotoElegida);

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_datos_avatar, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        avatarFoto = view.findViewById(R.id.avatar_foto);
        avatarIniciales = view.findViewById(R.id.avatar_iniciales);
        filaColores = view.findViewById(R.id.fila_colores);
        cajaNombre = view.findViewById(R.id.caja_nombre);
        cajaNombreCompleto = view.findViewById(R.id.caja_nombre_completo);
        cajaEmail = view.findViewById(R.id.caja_email);
        cajaTelefono = view.findViewById(R.id.caja_telefono);
        campoNombre = view.findViewById(R.id.campo_nombre);
        campoNombreCompleto = view.findViewById(R.id.campo_nombre_completo);
        campoEmail = view.findViewById(R.id.campo_email);
        campoTelefono = view.findViewById(R.id.campo_telefono);
        textoError = view.findViewById(R.id.texto_error);
        cargando = view.findViewById(R.id.cargando);
        botonGuardar = view.findViewById(R.id.boton_guardar);

        // CA1: campos rellenos con los datos actuales (los guardados, que M-11 acaba de actualizar)
        original = SesionManager.getCliente();
        if (savedInstanceState == null) {
            campoNombre.setText(original.nombre_artistico);
            campoNombreCompleto.setText(original.nombre_completo);
            campoEmail.setText(original.email);
            campoTelefono.setText(original.telefono);
        }
        Avatar.pintar(avatarFoto, avatarIniciales, original);
        pintarColores();

        // CA2: tocar un color lo marca y cambia la vista previa (se guarda con «Guardar cambios»)
        for (int i = 0; i < filaColores.getChildCount(); i++) {
            View circulo = filaColores.getChildAt(i);
            circulo.setOnClickListener(v -> elegirColor((String) v.getTag()));
        }

        view.findViewById(R.id.boton_atras).setOnClickListener(v -> Navegacion.volver(this));
        view.findViewById(R.id.boton_foto).setOnClickListener(v -> elegirFoto.launch("image/*"));
        botonGuardar.setOnClickListener(v -> guardar());

        viewModel = new ViewModelProvider(this).get(DatosAvatarViewModel.class);
        viewModel.getEstadoGuardar().observe(getViewLifecycleOwner(), this::pintarGuardar);
        viewModel.getEstadoFoto().observe(getViewLifecycleOwner(), this::pintarFoto);
    }

    // ---------- Color del avatar ----------

    private void elegirColor(String color) {
        colorElegido = color;
        // Vista previa: círculo del color nuevo con las iniciales (sin la foto)
        avatarFoto.setVisibility(View.INVISIBLE);
        avatarIniciales.setVisibility(View.VISIBLE);
        avatarIniciales.setText(Formatos.iniciales(original.nombre_artistico));
        avatarIniciales.setBackground(Avatar.circulo(color));
        pintarColores();
    }

    /** Dibuja los 4 círculos de color. El elegido lleva un aro blanco alrededor. */
    private void pintarColores() {
        String marcado = colorElegido != null ? colorElegido : original.avatar_color;
        for (int i = 0; i < filaColores.getChildCount(); i++) {
            ImageView circulo = (ImageView) filaColores.getChildAt(i);
            String color = (String) circulo.getTag();

            GradientDrawable dibujo = Avatar.circulo(color);
            if (color.equalsIgnoreCase(marcado)) {
                dibujo.setStroke(6, Color.WHITE);
            }
            circulo.setImageDrawable(dibujo);
        }
    }

    // ---------- Guardar los datos ----------

    private void guardar() {
        Campos.limpiarErrores(cajaNombre, cajaNombreCompleto, cajaEmail, cajaTelefono);
        textoError.setVisibility(View.GONE);

        // CA3: solo los campos que han cambiado
        Map<String, Object> cambios = new HashMap<>();
        anadirSiCambia(cambios, "nombre_artistico", campoNombre, original.nombre_artistico);
        anadirSiCambia(cambios, "nombre_completo", campoNombreCompleto, original.nombre_completo);
        anadirSiCambia(cambios, "email", campoEmail, original.email);
        anadirSiCambia(cambios, "telefono", campoTelefono, original.telefono);
        // El color se envía si es distinto o si tenía foto (elegir un color quita la foto)
        if (colorElegido != null
                && (!colorElegido.equalsIgnoreCase(original.avatar_color) || original.avatar_url != null)) {
            cambios.put("avatar_color", colorElegido);
        }

        if (cambios.isEmpty()) {
            Navegacion.volver(this);   // no ha cambiado nada: no hace falta llamar a la API
            return;
        }
        viewModel.guardar(cambios);
    }

    /** Añade el campo a "cambios" si lo escrito es distinto de lo que había. */
    private void anadirSiCambia(Map<String, Object> cambios, String nombreCampo, EditText campo, String valorOriginal) {
        String nuevo = Campos.texto(campo);
        String antes = valorOriginal == null ? "" : valorOriginal;
        if (!nuevo.equals(antes)) {
            cambios.put(nombreCampo, nuevo);
        }
    }

    private void pintarGuardar(EstadoUi<Cliente> estado) {
        boolean esperando = estado.tipo == EstadoUi.Tipo.CARGANDO;
        cargando.setVisibility(esperando ? View.VISIBLE : View.GONE);
        botonGuardar.setEnabled(!esperando);

        if (estado.tipo == EstadoUi.Tipo.EXITO) {
            // CA6: guardado -> se vuelve al perfil, que se recarga con los datos nuevos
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
            cajaNombre.setError(error.errorDe("nombre_artistico"));
            cajaNombreCompleto.setError(error.errorDe("nombre_completo"));
            cajaEmail.setError(error.errorDe("email"));
            cajaTelefono.setError(error.errorDe("telefono"));
        } else if (error.codigo == 409 && error.detail.contains("nombre artístico")) {
            cajaNombre.setError(error.detail);   // CA5
        } else if (error.codigo == 409 && error.detail.contains("email")) {
            cajaEmail.setError(error.detail);    // CA5
        } else {
            textoError.setText(error.detail);
            textoError.setVisibility(View.VISIBLE);
        }
    }

    // ---------- Foto del avatar ----------

    /** Se llama al volver de la galería. uri es null si el usuario no ha elegido nada. */
    private void fotoElegida(Uri uri) {
        if (uri == null) {
            return;
        }
        try {
            String tipo = requireContext().getContentResolver().getType(uri);   // "image/jpeg"...
            byte[] bytes = leerBytes(uri);
            viewModel.subirFoto(bytes, tipo != null ? tipo : "image/jpeg");
        } catch (Exception e) {
            textoError.setText("No se ha podido leer la foto.");
            textoError.setVisibility(View.VISIBLE);
        }
    }

    /** Lee el archivo de la imagen entero y lo devuelve como bytes. */
    private byte[] leerBytes(Uri uri) throws Exception {
        try (InputStream entrada = requireContext().getContentResolver().openInputStream(uri)) {
            ByteArrayOutputStream salida = new ByteArrayOutputStream();
            byte[] trozo = new byte[8192];
            int leidos;
            while ((leidos = entrada.read(trozo)) != -1) {
                salida.write(trozo, 0, leidos);
            }
            return salida.toByteArray();
        }
    }

    private void pintarFoto(EstadoUi<Cliente> estado) {
        boolean esperando = estado.tipo == EstadoUi.Tipo.CARGANDO;
        cargando.setVisibility(esperando ? View.VISIBLE : View.GONE);
        botonGuardar.setEnabled(!esperando);
        textoError.setVisibility(View.GONE);

        if (estado.tipo == EstadoUi.Tipo.EXITO) {
            // La foto ya está subida: se enseña y se olvida el color que se hubiera tocado
            original = estado.datos;
            colorElegido = null;
            Avatar.pintar(avatarFoto, avatarIniciales, original);
            pintarColores();
        } else if (estado.tipo == EstadoUi.Tipo.ERROR) {
            // CA4: 400 «La foto no puede pesar más de 2 MB.» o «La foto tiene que ser JPG, PNG o WEBP.»
            mostrarError(estado.error);
        }
    }
}
