package cat.l808.app.ui.auth;

import android.content.Intent;
import android.os.Bundle;

import androidx.appcompat.app.AppCompatActivity;
import androidx.fragment.app.FragmentManager;

import cat.l808.app.R;
import cat.l808.app.sesion.SesionManager;
import cat.l808.app.ui.MainActivity;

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
                    .replace(R.id.contenedor, new LoginFragment())
                    .commit();
        }
    }

    /** Abre MainActivity (Inicio) y cierra esta, para que «atrás» no vuelva al login. */
    public void irALaApp() {
        startActivity(new Intent(this, MainActivity.class));
        finish();
    }

    /**
     * Cierra M-15 y M-16 y vuelve a M-01 con el email escrito y un aviso verde.
     * Se usa cuando se ha cambiado la contraseña con el código del email.
     */
    public void volverAlLogin(String email, String aviso) {
        FragmentManager fm = getSupportFragmentManager();
        fm.popBackStack(null, FragmentManager.POP_BACK_STACK_INCLUSIVE);
        fm.beginTransaction()
                .replace(R.id.contenedor, LoginFragment.nuevo(email, aviso))
                .commit();
    }
}
