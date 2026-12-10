package cat.l808.app.ui.comun;

import android.widget.EditText;

import com.google.android.material.textfield.TextInputLayout;

/**
 * Ayudas para los formularios, para no repetir lo mismo en cada pantalla.
 */
public class Campos {

    /** Texto escrito en un campo, sin espacios al principio ni al final. */
    public static String texto(EditText campo) {
        if (campo.getText() == null) {
            return "";
        }
        return campo.getText().toString().trim();
    }

    /** Quita el borde rojo y el mensaje de error de los campos que se le pasen. */
    public static void limpiarErrores(TextInputLayout... cajas) {
        for (TextInputLayout caja : cajas) {
            caja.setError(null);
        }
    }

    /**
     * Si el campo está vacío, lo marca en rojo con «Campo obligatorio» y devuelve false.
     * Sirve para no llamar a la API con datos que seguro que están mal.
     */
    public static boolean obligatorio(TextInputLayout caja, EditText campo) {
        if (texto(campo).isEmpty()) {
            caja.setError("Campo obligatorio");
            return false;
        }
        return true;
    }
}
