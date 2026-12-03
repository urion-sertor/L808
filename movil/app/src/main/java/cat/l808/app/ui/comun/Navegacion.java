package cat.l808.app.ui.comun;

import androidx.fragment.app.Fragment;

import cat.l808.app.R;

/**
 * Ayuda para cambiar de pantalla. Las dos Activities (AuthActivity y MainActivity)
 * tienen un hueco con id "contenedor" donde se va poniendo el Fragment de cada pantalla.
 */
public class Navegacion {

    /** Abre otra pantalla encima de la actual. Con el botón «atrás» se vuelve a la anterior. */
    public static void abrir(Fragment desde, Fragment nueva) {
        desde.getParentFragmentManager()
                .beginTransaction()
                .replace(R.id.contenedor, nueva)
                .addToBackStack(null)
                .commit();
    }

    /** Vuelve a la pantalla anterior (lo mismo que el botón «atrás»). */
    public static void volver(Fragment desde) {
        desde.getParentFragmentManager().popBackStack();
    }
}
