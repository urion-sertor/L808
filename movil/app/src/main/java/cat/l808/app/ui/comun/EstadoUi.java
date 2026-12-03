package cat.l808.app.ui.comun;

import cat.l808.app.api.ApiError;

/**
 * Estado de una pantalla que pide datos a la API. Siempre es uno de estos 4:
 *
 *   CARGANDO -> se está esperando a la API (se ve el ProgressBar y los botones se desactivan)
 *   EXITO    -> la API ha respondido bien; los datos están en "datos"
 *   ERROR    -> ha fallado; el motivo está en "error" (el detail de la API, o sin conexión)
 *   VACIO    -> la API ha respondido bien pero la lista no tiene nada
 *
 * El ViewModel publica un EstadoUi y el Fragment lo pinta (patrón MVVM).
 * La <T> es el tipo de los datos: EstadoUi<Cliente>, EstadoUi<List<Reserva>>...
 */
public class EstadoUi<T> {

    public enum Tipo { CARGANDO, EXITO, ERROR, VACIO }

    public final Tipo tipo;
    public final T datos;
    public final ApiError error;

    private EstadoUi(Tipo tipo, T datos, ApiError error) {
        this.tipo = tipo;
        this.datos = datos;
        this.error = error;
    }

    public static <T> EstadoUi<T> cargando() {
        return new EstadoUi<>(Tipo.CARGANDO, null, null);
    }

    public static <T> EstadoUi<T> exito(T datos) {
        return new EstadoUi<>(Tipo.EXITO, datos, null);
    }

    public static <T> EstadoUi<T> error(ApiError error) {
        return new EstadoUi<>(Tipo.ERROR, null, error);
    }

    public static <T> EstadoUi<T> vacio() {
        return new EstadoUi<>(Tipo.VACIO, null, null);
    }
}
