package cat.l808.app.ui.auth;

import android.content.Intent;
import android.os.Bundle;

import androidx.appcompat.app.AppCompatActivity;

import cat.l808.app.R;
import cat.l808.app.sesion.SesionManager;
import cat.l808.app.ui.MainActivity;
import cat.l808.app.ui.comun.PendienteFragment;

/**
 * Primera pantalla que se abre. Contiene el login, el registro y recuperar la contraseña.
 * Si ya hay un token guardado, entra directamente en la app (M-01, CA7).
 */
public class AuthActivity extends AppCompatActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        if (SesionManager.hayToken()) {
            irALaApp();
            return;
        }

        setContentView(R.layout.activity_auth);
        if (savedInstanceState == null) {
            getSupportFragmentManager()
                    .beginTransaction()
                    .replace(R.id.contenedor, PendienteFragment.nuevo("Inicio de sesión (M-01)"))
                    .commit();
        }
    }

    /** Abre MainActivity (Inicio) y cierra esta, para que «atrás» no vuelva al login. */
    public void irALaApp() {
        startActivity(new Intent(this, MainActivity.class));
        finish();
    }
}
