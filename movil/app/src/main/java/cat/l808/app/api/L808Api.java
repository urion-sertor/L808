package cat.l808.app.api;

import java.util.List;
import java.util.Map;

import cat.l808.app.model.Cliente;
import cat.l808.app.model.Disponibilidad;
import cat.l808.app.model.EmailRequest;
import cat.l808.app.model.LoginRequest;
import cat.l808.app.model.Mensaje;
import cat.l808.app.model.PasswordRequest;
import cat.l808.app.model.RegistroRequest;
import cat.l808.app.model.Reserva;
import cat.l808.app.model.ReservaRequest;
import cat.l808.app.model.RestablecerRequest;
import cat.l808.app.model.Servicio;
import cat.l808.app.model.Sesion;
import okhttp3.MultipartBody;
import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.DELETE;
import retrofit2.http.GET;
import retrofit2.http.Multipart;
import retrofit2.http.PATCH;
import retrofit2.http.POST;
import retrofit2.http.PUT;
import retrofit2.http.Part;
import retrofit2.http.Path;
import retrofit2.http.Query;

/**
 * Lista de TODOS los endpoints de la API que usa el móvil.
 * Retrofit lee esta interfaz y crea solo el código que hace cada petición.
 * El token no se pone aquí: lo añade ApiClient a todas las peticiones.
 */
public interface L808Api {

    // ---------- Cuenta del cliente (Pol) ----------

    @POST("api/clientes/login")
    Call<Sesion> login(@Body LoginRequest datos);

    @POST("api/clientes/registro")
    Call<Sesion> registro(@Body RegistroRequest datos);

    @GET("api/clientes/me")
    Call<Cliente> perfil();

    /** Se envía un Map solo con los campos que han cambiado (por ejemplo {"telefono": "600..."}). */
    @PATCH("api/clientes/me")
    Call<Cliente> editarPerfil(@Body Map<String, Object> cambios);

    @Multipart
    @PUT("api/clientes/me/avatar")
    Call<Cliente> subirAvatar(@Part MultipartBody.Part foto);

    @DELETE("api/clientes/me/avatar")
    Call<Cliente> quitarAvatar();

    @PUT("api/clientes/me/password")
    Call<Mensaje> cambiarPassword(@Body PasswordRequest datos);

    @POST("api/clientes/password/olvidada")
    Call<Mensaje> olvidada(@Body EmailRequest datos);

    @POST("api/clientes/password/restablecer")
    Call<Mensaje> restablecer(@Body RestablecerRequest datos);

    // ---------- Catálogo y reservas (Adrián) ----------

    @GET("api/servicios")
    Call<List<Servicio>> servicios();

    @GET("api/servicios/{id}")
    Call<Servicio> servicio(@Path("id") int id);

    /** fecha en formato "2026-11-13". */
    @GET("api/reservas/disponibilidad")
    Call<Disponibilidad> disponibilidad(@Query("fecha") String fecha, @Query("id_servicio") int idServicio);

    @POST("api/reservas")
    Call<Reserva> reservar(@Body ReservaRequest datos);

    /** tipo: "proximas" o "historial". */
    @GET("api/reservas/mias")
    Call<List<Reserva>> misReservas(@Query("tipo") String tipo);

    @GET("api/reservas/{codigo}")
    Call<Reserva> reserva(@Path("codigo") String codigo);

    @PATCH("api/reservas/{codigo}/cancelar")
    Call<Reserva> cancelar(@Path("codigo") String codigo);

    // ---------- Sistema ----------

    /** Comprueba que la API y la base de datos responden (botón Reintentar de M-99). */
    @GET("api/salud")
    Call<Map<String, String>> salud();
}
