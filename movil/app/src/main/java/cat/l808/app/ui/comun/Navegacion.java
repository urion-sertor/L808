package cat.l808.app.ui.comun;

import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentTransaction;

import cat.l808.app.R;

/**
 * Ayuda para cambiar de pantalla. Las dos Activities (AuthActivity y MainActivity)
 * tienen un hueco con id "contenedor" donde se va poniendo el Fragment de cada pantalla.
 */
public class Navegacion {

    /**
     * Abre otra pantalla encima de la actual. Con el botón «atrás» se vuelve a la anterior.
     * Si la app está en segundo plano (por ejemplo, llega un timeout y se abre M-99),
     * commit() cerraría la app con IllegalStateException: en ese caso se usa
     * commitAllowingStateLoss() y la pantalla nueva se ve al volver a la app.
     */
    public static void abrir(Fragment desde, Fragment nueva) {
        if (!desde.isAdded()) {
            return;   // la pantalla ya no está: no hay desde dónde navegar
        }
        FragmentTransaction transaccion = desde.getParentFragmentManager()
                .beginTransaction()
                .replace(R.id.contenedor, nueva)
                .addToBackStack(null);
        if (desde.isStateSaved()) {
            transaccion.commitAllowingStateLoss();
        } else {
            transaccion.commit();
        }
    }

    /** Vuelve a la pantalla anterior (lo mismo que el botón «atrás»). */
    public static void volver(Fragment desde) {
        desde.getParentFragmentManager().popBackStack();
    }
}
