package cat.l808.app.api;

import java.util.concurrent.TimeUnit;

import cat.l808.app.sesion.SesionManager;
import okhttp3.OkHttpClient;
import okhttp3.Request;
import okhttp3.logging.HttpLoggingInterceptor;
import retrofit2.Retrofit;
import retrofit2.converter.gson.GsonConverterFactory;

/**
 * Crea Retrofit una sola vez (singleton) y lo reutiliza en toda la app.
 * Uso: ApiClient.api().login(...)
 */
public class ApiClient {

    private static L808Api api;

    public static L808Api api() {
        if (api == null) {
            api = crear();
        }
        return api;
    }

    private static L808Api crear() {
        OkHttpClient.Builder http = new OkHttpClient.Builder()
                .connectTimeout(ApiConfig.SEGUNDOS_ESPERA, TimeUnit.SECONDS)
                .readTimeout(ApiConfig.SEGUNDOS_ESPERA, TimeUnit.SECONDS)
                .writeTimeout(ApiConfig.SEGUNDOS_ESPERA, TimeUnit.SECONDS);

        // 1. Interceptor del token: a cada petición le añade «Authorization: Bearer <token>»
        http.addInterceptor(chain -> {
            Request peticion = chain.request();
            String token = SesionManager.getToken();
            if (token != null) {
                peticion = peticion.newBuilder()
                        .header("Authorization", "Bearer " + token)
                        .build();
            }
            return chain.proceed(peticion);
        });

        // 2. Mocks: si están activados, responde con los JSON de assets/mocks/ sin llamar a la API
        if (ApiConfig.USAR_MOCKS) {
            http.addInterceptor(new MockInterceptor());
        }

        // 3. Escribe en Logcat cada petición y su respuesta (filtrar por «okhttp»)
        HttpLoggingInterceptor log = new HttpLoggingInterceptor();
        log.setLevel(HttpLoggingInterceptor.Level.BODY);
        http.addInterceptor(log);

        Retrofit retrofit = new Retrofit.Builder()
                .baseUrl(ApiConfig.BASE_URL)
                .client(http.build())
                .addConverterFactory(GsonConverterFactory.create())   // JSON <-> objetos Java
                .build();

        return retrofit.create(L808Api.class);
    }
}
