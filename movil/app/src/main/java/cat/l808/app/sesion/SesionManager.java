package cat.l808.app.sesion;

import android.content.Context;
import android.content.SharedPreferences;

import androidx.security.crypto.EncryptedSharedPreferences;
import androidx.security.crypto.MasterKey;

import com.google.gson.Gson;

import cat.l808.app.model.Cliente;

/**
 * Guarda el token y los datos del cliente que ha iniciado sesión.
 *
 * Se usa EncryptedSharedPreferences: funciona igual que SharedPreferences (clave -> valor),
 * pero todo se guarda CIFRADO en el móvil. Así, aunque alguien saque el archivo, no puede leer el token.
 */
public class SesionManager {

    private static final String ARCHIVO = "l808_sesion";
    private static final String CLAVE_TOKEN = "token";
    private static final String CLAVE_CLIENTE = "cliente";

    private static SharedPreferences prefs;

    /** Se llama una vez al abrir la app (desde App.onCreate). */
    public static void iniciar(Context context) {
        try {
            // Clave maestra guardada en el almacén seguro de Android (Keystore)
            MasterKey claveMaestra = new MasterKey.Builder(context)
                    .setKeyScheme(MasterKey.KeyScheme.AES256_GCM)
                    .build();

            prefs = EncryptedSharedPreferences.create(
                    context,
                    ARCHIVO,
                    claveMaestra,
                    EncryptedSharedPreferences.PrefKeyEncryptionScheme.AES256_SIV,
                    EncryptedSharedPreferences.PrefValueEncryptionScheme.AES256_GCM);
        } catch (Exception e) {
            throw new RuntimeException("No se ha podido abrir el almacén cifrado de la sesión", e);
        }
    }

    /** Guarda el token y el cliente después del login o del registro. */
    public static void guardarSesion(String token, Cliente cliente) {
        prefs.edit().putString(CLAVE_TOKEN, token).apply();
        guardarCliente(cliente);
    }

    /** Actualiza solo los datos del cliente (por ejemplo, después de editar el perfil). */
    public static void guardarCliente(Cliente cliente) {
        // El objeto se guarda como texto JSON
        prefs.edit().putString(CLAVE_CLIENTE, new Gson().toJson(cliente)).apply();
    }

    /** El token guardado, o null si no hay sesión. */
    public static String getToken() {
        return prefs.getString(CLAVE_TOKEN, null);
    }

    public static boolean hayToken() {
        return getToken() != null;
    }

    /** Los datos del cliente guardados, o null si no hay sesión. */
    public static Cliente getCliente() {
        String json = prefs.getString(CLAVE_CLIENTE, null);
        if (json == null) {
            return null;
        }
        return new Gson().fromJson(json, Cliente.class);
    }

    /** Borra el token y los datos del cliente (cerrar sesión o token caducado). */
    public static void cerrarSesion() {
        prefs.edit().clear().apply();
    }
}
