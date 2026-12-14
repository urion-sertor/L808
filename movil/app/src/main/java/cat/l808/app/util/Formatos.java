package cat.l808.app.util;

import java.text.DecimalFormat;
import java.text.DecimalFormatSymbols;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Locale;

/**
 * Convierte los datos de la API en el texto que se ve en pantalla, con el formato del Figma.
 * La API envía las fechas así: "2026-11-14T01:00:00" (hora de Barcelona, sin zona).
 */
public class Formatos {

    private static final String[] DIAS = {"Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo"};
    private static final String[] DIAS_CORTOS = {"Lun", "Mar", "Mié", "Jue", "Vie", "Sáb", "Dom"};
    private static final String[] MESES = {"enero", "febrero", "marzo", "abril", "mayo", "junio", "julio",
            "agosto", "septiembre", "octubre", "noviembre", "diciembre"};
    private static final String[] MESES_CORTOS = {"ENE", "FEB", "MAR", "ABR", "MAY", "JUN", "JUL",
            "AGO", "SEP", "OCT", "NOV", "DIC"};

    private static final DateTimeFormatter HORA = DateTimeFormatter.ofPattern("HH:mm");

    /** Pasa el texto de la API a fecha y hora de Java. */
    public static LocalDateTime leer(String iso) {
        return LocalDateTime.parse(iso);
    }

    /**
     * Día de la «noche» a la que pertenece una hora.
     * El estudio abre de 19:00 a 04:00: una sesión del sábado a la 01:00 es de la noche del VIERNES.
     * Por eso, si la hora es de madrugada (antes de las 12:00), se cuenta como el día anterior.
     */
    public static LocalDateTime diaDeLaNoche(String iso) {
        LocalDateTime fecha = leer(iso);
        if (fecha.getHour() < 12) {
            return fecha.minusDays(1);
        }
        return fecha;
    }

    /** "Viernes 13 de noviembre" */
    public static String fechaLarga(String iso) {
        LocalDateTime d = diaDeLaNoche(iso);
        return diaSemana(iso) + " " + d.getDayOfMonth() + " de " + MESES[d.getMonthValue() - 1];
    }

    /** "Viernes" */
    public static String diaSemana(String iso) {
        LocalDateTime d = diaDeLaNoche(iso);
        return DIAS[d.getDayOfWeek().getValue() - 1];
    }

    /** "Vie 13" */
    public static String fechaCorta(String iso) {
        LocalDateTime d = diaDeLaNoche(iso);
        return DIAS_CORTOS[d.getDayOfWeek().getValue() - 1] + " " + d.getDayOfMonth();
    }

    /** "13" (día del mes, con dos cifras) para las tarjetas de Mis sesiones */
    public static String diaDelMes(String iso) {
        return String.format(Locale.ROOT, "%02d", diaDeLaNoche(iso).getDayOfMonth());
    }

    /** "NOV" para las tarjetas de Mis sesiones */
    public static String mesCorto(String iso) {
        return MESES_CORTOS[diaDeLaNoche(iso).getMonthValue() - 1];
    }

    /** "01:00" */
    public static String hora(String iso) {
        return leer(iso).format(HORA);
    }

    /** "01:00 – 02:00" (con guion largo, como en el Figma) */
    public static String franja(String inicio, String fin) {
        return hora(inicio) + " – " + hora(fin);
    }

    /** "25 €" si no tiene decimales, "12,50 €" si los tiene */
    public static String precio(double euros) {
        boolean sinDecimales = euros == Math.floor(euros);
        String patron = sinDecimales ? "#,##0" : "#,##0.00";
        DecimalFormat formato = new DecimalFormat(patron, new DecimalFormatSymbols(Locale.forLanguageTag("es-ES")));
        return formato.format(euros) + " €";
    }

    /** "30 min", "1 h", "2 h", "5 h" (y "1 h 30" si no es una hora exacta) */
    public static String duracion(int minutos) {
        if (minutos < 60) {
            return minutos + " min";
        }
        int horas = minutos / 60;
        int resto = minutos % 60;
        if (resto == 0) {
            return horas + " h";
        }
        return horas + " h " + resto;
    }

    /** Estado de una reserva como etiqueta: "CONFIRMADA" -> "Confirmada", "CANCELADA" -> "Cancelada" */
    public static String estado(String estado) {
        if (estado == null || estado.isEmpty()) {
            return "";
        }
        String minusculas = estado.toLowerCase(Locale.forLanguageTag("es-ES"));
        return minusculas.substring(0, 1).toUpperCase(Locale.forLanguageTag("es-ES")) + minusculas.substring(1);
    }

    /** Iniciales para el avatar: "Dj Groma" -> "DG", "Iván M." -> "IM" */
    public static String iniciales(String nombre) {
        if (nombre == null || nombre.trim().isEmpty()) {
            return "?";
        }
        String[] partes = nombre.trim().split("\\s+");
        String resultado = partes[0].substring(0, 1);
        if (partes.length > 1) {
            resultado += partes[1].substring(0, 1);
        }
        return resultado.toUpperCase(Locale.ROOT);
    }
}
