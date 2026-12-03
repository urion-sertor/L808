package cat.l808.app.ui;

import android.os.Bundle;

import androidx.appcompat.app.AppCompatActivity;
import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentManager;

import com.google.android.material.bottomnavigation.BottomNavigationView;

import cat.l808.app.R;
import cat.l808.app.ui.comun.PendienteFragment;
import cat.l808.app.ui.perfil.PerfilFragment;

/**
 * Pantalla principal de la app (cuando ya se ha iniciado sesión).
 * Tiene la barra inferior con 3 pestañas: Inicio, Mis sesiones y Perfil.
 * Cada pestaña es un Fragment que se pone en el hueco "contenedor".
 */
public class MainActivity extends AppCompatActivity {

    private BottomNavigationView barra;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_main);

        barra = findViewById(R.id.barra_inferior);

        // Al tocar una pestaña se muestra su pantalla
        barra.setOnItemSelectedListener(item -> {
            mostrarPestana(item.getItemId());
            return true;
        });

        // Al tocar la pestaña en la que ya estás, se vuelve a su primera pantalla
        barra.setOnItemReselectedListener(item -> mostrarPestana(item.getItemId()));

        // La primera vez se abre en Inicio (si se gira la pantalla, Android ya recuerda dónde estaba)
        if (savedInstanceState == null) {
            mostrarPestana(R.id.nav_inicio);
        }
    }

    /** Cambia de pestaña desde otra pantalla (por ejemplo, el perfil abre «Mis sesiones»). */
    public void irAPestana(int idPestana) {
        barra.setSelectedItemId(idPestana);
    }

    /** Borra las pantallas abiertas dentro de la pestaña anterior y pone la primera de la nueva. */
    private void mostrarPestana(int idPestana) {
        FragmentManager fm = getSupportFragmentManager();
        fm.popBackStack(null, FragmentManager.POP_BACK_STACK_INCLUSIVE);
        fm.beginTransaction()
                .replace(R.id.contenedor, crearPantalla(idPestana))
                .commit();
    }

    /** Qué pantalla va en cada pestaña. */
    private Fragment crearPantalla(int idPestana) {
        if (idPestana == R.id.nav_sesiones) {
            // TODO Adrián: cambiar por new SesionesFragment() (M-08)
            return PendienteFragment.nuevo("Mis sesiones (M-08)");
        }
        if (idPestana == R.id.nav_perfil) {
            return new PerfilFragment();
        }
        // TODO Adrián: cambiar por new InicioFragment() (M-03)
        return PendienteFragment.nuevo("Inicio y catálogo (M-03)");
    }
}
