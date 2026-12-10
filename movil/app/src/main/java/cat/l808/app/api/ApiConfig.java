package cat.l808.app.api;

/**
 * Configuración de la conexión con la API. Es el ÚNICO sitio donde está la dirección.
 */
public class ApiConfig {

    /**
     * Dirección de la API.
     * En el emulador, 127.0.0.1 es el propio móvil; 10.0.2.2 es el PC donde corre la API.
     * Con un móvil de verdad: poner la IP del PC (ipconfig) y arrancar la API con --host 0.0.0.0
     */
    public static final String BASE_URL = "http://10.0.2.2:8000/";

    /**
     * true = la app NO llama a la API: responde con los JSON de ejemplo de assets/mocks/.
     * Sirve para hacer pantallas sin tener la API encendida. Para la entrega tiene que estar en false.
     */
    public static final boolean USAR_MOCKS = false;

    /** Segundos que se espera a la API antes de dar la petición por perdida (pantalla M-99). */
    public static final int SEGUNDOS_ESPERA = 10;
}
