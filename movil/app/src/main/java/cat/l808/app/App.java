package cat.l808.app;

import android.app.Application;
import android.content.Context;
import android.content.Intent;

import cat.l808.app.sesion.SesionManager;
import cat.l808.app.ui.auth.AuthActivity;

/**
 * Clase que Android crea una sola vez, al abrir la app (está en el AndroidManifest como android:name).
 * Sirve para preparar lo que usa toda la app y para tener el "Context" a mano desde cualquier sitio.
 */
public class App extends Application {

    private static App instancia;

    @Override
    public void onCreate() {
        super.onCreate();
        instancia = this;
        // Prepara el almacén cifrado donde se guarda el token
        SesionManager.iniciar(this);
    }

    /** Context de la app, para las clases que no son pantallas (por ejemplo, leer los mocks). */
    public static Context contexto() {
        return instancia;
    }

    /**
     * Cierra todas las pantallas y abre el login.
     * Se usa cuando la API responde 401 (token caducado) y al pulsar «Cerrar sesión».
     */
    public static void irAlLogin() {
        Intent intent = new Intent(instancia, AuthActivity.class);
        // NEW_TASK + CLEAR_TASK: borra el historial de pantallas para que «atrás» no vuelva a la app
        intent.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK | Intent.FLAG_ACTIVITY_CLEAR_TASK);
        instancia.startActivity(intent);
    }
}
