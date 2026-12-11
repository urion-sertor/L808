# Spec · App móvil (clientes)

La app móvil permite a un artista **registrarse, ver el catálogo, reservar una franja libre de la cabina, consultar y cancelar sus sesiones y gestionar su perfil**. Reproduce las 17 pantallas móviles del Figma, más 2 nuevas para recuperar la contraseña (M-15 y M-16), y usa los endpoints de clientes, servicios y reservas de la API.

**Equipo:** Pol (base, acceso, perfil, sin conexión y recuperar contraseña) y Adrián (catálogo, reservar y mis sesiones).

Cuenta de prueba: `djgroma@gmail.com` / `cabina808`. Para que los ejemplos cuadren, reimporta `database/l808.sql` antes de probar.

Cada historia lleva **criterios de aceptación** (CA). Una pantalla está terminada cuando se cumplen todos.

**Para todas las pantallas que piden datos:** se ven los 4 estados de la constitución (cargando, éxito, error y vacío). Cada pantalla tiene su `ViewModel`, que publica un `EstadoUi`; el Fragment solo lo pinta.

---

## Acceso

### M-01 · Inicio de sesión
**Historia:** como artista, quiero entrar con mi email y contraseña para reservar el estudio.

- **CA1.** Al pulsar **Entrar** se llama a `POST /api/clientes/login` con `email` y `password`.
- **CA2.** Con 200, se guardan el `access_token` y los datos de `cliente`, y se abre la app en **Inicio** (M-03).
- **CA3.** Con 401, se muestra «Email o contraseña incorrectos.» bajo el formulario y no se borra el email escrito.
- **CA4.** Si algún campo está vacío, no se llama a la API y se marca en rojo.
- **CA5.** «¿Primera vez? Crea tu cuenta» abre M-02.
- **CA6.** «¿Has olvidado la contraseña?» abre **M-15** (recuperar contraseña), pasando el email si ya estaba escrito.
- **CA7.** Si ya hay un token guardado al abrir la app, se entra directamente en Inicio. Si ese token da 401 en la primera petición, se vuelve a M-01.

### M-02 · Registro (y registro con errores)
**Historia:** como artista nuevo, quiero crear una cuenta para poder reservar.

- **CA1.** Campos: Nombre artístico, Email, Teléfono (opcional) y Contraseña. **Crear cuenta** llama a `POST /api/clientes/registro`.
- **CA2.** Con 201, se guarda el token que devuelve el registro y se entra en Inicio, sin pasar por el login.
- **CA3.** Con 400 y `errores`, cada mensaje aparece bajo su campo en rojo («Email no válido», «Mínimo 8 caracteres»…), como en el Figma.
- **CA4.** Con 409, el mensaje sale bajo el campo correspondiente: «Ese nombre artístico ya está cogido.» bajo el nombre y «Ya existe una cuenta con ese email.» bajo el email.
- **CA5.** «¿Ya tienes cuenta? Inicia sesión» vuelve a M-01.

---

## Reservar

### M-03 · Inicio y catálogo
**Historia:** como artista, quiero ver los servicios disponibles para elegir qué grabar.

- **CA1.** Saluda con el nombre artístico guardado: «Hola, Dj Groma».
- **CA2.** La lista sale de `GET /api/servicios`: nombre, `duración · descripción` y precio. Con los datos de prueba salen **4** («4 disponibles»): el videoclip está desactivado y no aparece.
- **CA3.** La duración se muestra como en el Figma: `30 min`, `1 h`, `2 h`, `5 h`.
- **CA4.** Tocar un servicio abre M-04.
- **CA5.** Barra inferior con Inicio, Mis sesiones y Perfil.

### M-04 · Detalle de servicio
- **CA1.** Muestra nombre, duración, «25 € orientativo» y la descripción, con los datos de `GET /api/servicios/{id}`.
- **CA2.** Si da 404 (el servicio se ha desactivado mientras tanto), se muestra el `detail` y se vuelve a Inicio.
- **CA3.** **Reservar este servicio** abre M-05 con ese servicio.
- **CA4.** El bloque «Incluye» y el texto sobre el pago son textos fijos del Figma (la API no los tiene).

### M-05 · Elegir día y hora
**Historia:** como artista, quiero ver qué horas están libres un día concreto y elegir una.

- **CA1.** Arriba, el servicio elegido: `Batalla grabada · 1 h · 25 €`.
- **CA2.** Selector de días con los **próximos 7 días de apertura** (lunes a sábado; los domingos no aparecen).
- **CA3.** Al elegir un día se llama a `GET /api/reservas/disponibilidad?fecha=AAAA-MM-DD&id_servicio=N` y se pintan las franjas: las libres se pueden tocar y las ocupadas salen **tachadas y desactivadas**.
- **CA4.** Al tocar una franja libre aparece «Tu sesión · Vie 13 · 01:00 – 02:00» y se activa **Confirmar reserva**.
- **CA5.** **Confirmar reserva** llama a `POST /api/reservas` con `id_servicio` e `inicio`. Con 201, se abre M-07 con la reserva devuelta.
- **CA6.** Si ese día el estudio está cerrado (`"cerrado": true` en la disponibilidad), en lugar de las franjas se muestra «El estudio está cerrado ese día: Nochebuena.».
- **CA7.** Mientras se cargan las franjas se ve un indicador de carga; si no queda ninguna libre, «No quedan horas libres este día. Prueba otro.».

### M-06 · Franja ocupada (estudio lleno)
**Historia:** como artista, si otra persona reserva mi franja justo antes que yo, quiero saberlo y elegir otra.

- **CA1.** Si `POST /api/reservas` devuelve **409**, se muestra el `detail` destacado («Estudio lleno. A las 01:00 la cabina ya está reservada. Elige otra hora.»).
- **CA2.** Se vuelve a pedir la disponibilidad de ese día y la franja aparece ya tachada.
- **CA3.** El mensaje **nunca** muestra el nombre de otro cliente (la API no lo envía al móvil).
- **CA4.** Otros errores (400 fuera de horario, fecha pasada) muestran su `detail` en el mismo sitio.

### M-07 · Reserva confirmada
- **CA1.** Muestra servicio, estado «Confirmada», día (`Viernes 13 de noviembre`), hora (`01:00 – 02:00`), precio (`25 € · en el local`) y **código** (`L808-A034`), todo de la respuesta del POST.
- **CA2.** **Ver mis sesiones** abre M-08; **Volver al inicio** abre M-03.
- **CA3.** Al volver atrás no se puede regresar a M-05 con la misma franja: la reserva ya está hecha.

---

## Mis sesiones

### M-08 · Mis sesiones (próximas) y M-08.2 (vacío)
- **CA1.** Dos pestañas: **Próximas** y **Historial**.
- **CA2.** Próximas sale de `GET /api/reservas/mias?tipo=proximas`. Cada tarjeta lleva el día y mes (`13 NOV`), servicio, `Viernes · 01:00 – 02:00` y el estado.
- **CA3.** Si la lista está vacía, se muestra M-08.2: «Aún no has soltado ninguna barra» con el botón **Reservar mi primera sesión**, que lleva a Inicio.
- **CA4.** Tocar una sesión abre M-10.
- **CA5.** La lista se recarga al volver a la pestaña y al deslizar hacia abajo (`SwipeRefreshLayout`): si recepción ha cambiado la hora o cancelado, se ve el estado nuevo.

### M-09 · Historial vacío y M-09.2 · Historial con ejemplos
- **CA1.** Sale de `GET /api/reservas/mias?tipo=historial`, de la más reciente a la más antigua.
- **CA2.** El estado se muestra como etiqueta: «Realizada» o «Cancelada».
- **CA3.** Vacío: mismo mensaje que M-08.2, con el texto «Aquí aparecerán las sesiones que ya hayas hecho en el estudio.».
- **CA4.** Con Dj Groma salen 4 sesiones: 05 NOV, 03 NOV, 02 NOV (cancelada) y 30 OCT.

### M-10 · Detalle y cancelar reserva
- **CA1.** Muestra los datos de `GET /api/reservas/{codigo}`: servicio, estado, día, hora, precio y código.
- **CA2.** **Cancelar reserva** solo aparece si la reserva está `CONFIRMADA`.
- **CA3.** Al pulsarlo sale el diálogo «¿Cancelar la reserva?» con el texto del Figma y los botones **Sí, cancelar** y **No, la mantengo**.
- **CA4.** **Sí, cancelar** llama a `PATCH /api/reservas/{codigo}/cancelar`. Con 200, el estado pasa a «Cancelada» y la reserva se mueve al historial. Con 400 o 409, se muestra `detail`.

---

## Perfil

### M-11 · Perfil
- **CA1.** Muestra avatar (foto si hay `avatar_url`; si no, círculo con el `avatar_color` y las iniciales, «DG»), nombre artístico, email y «N sesiones hechas» (`sesiones_hechas` de `GET /api/clientes/me`).
- **CA2.** Opciones: Datos y avatar (M-12), Cambiar contraseña (M-13), Próximas sesiones e historial (M-08), Sobre el negocio (M-14).
- **CA3.** **Cerrar sesión** borra el token y los datos guardados, y vuelve a M-01.

### M-12 · Datos y avatar
- **CA1.** Campos rellenos con los datos actuales: Nombre artístico, Nombre y apellidos, Email y Teléfono.
- **CA2.** Selector de colores de avatar y opción **Subir foto** desde la galería.
- **CA3.** **Guardar cambios** envía `PATCH /api/clientes/me` **solo con los campos que han cambiado**. Elegir un color también se guarda así (y la API quita la foto).
- **CA4.** Subir una foto llama a `PUT /api/clientes/me/avatar` (multipart, campo `foto`). Si pesa más de 2 MB o no es JPG/PNG/WEBP, se muestra el `detail` del 400.
- **CA5.** Con 409, el mensaje sale bajo el campo email o nombre artístico.
- **CA6.** Al guardar con éxito, se actualizan los datos guardados y el perfil (M-11).

### M-13 · Cambiar contraseña
- **CA1.** Tres campos: actual, nueva y repetir nueva.
- **CA2.** Si la nueva y la repetida no coinciden, la app muestra «Las contraseñas no coinciden» **sin llamar** a la API.
- **CA3.** Si coinciden, llama a `PUT /api/clientes/me/password` con `password_actual` y `password_nueva`.
- **CA4.** Con 200, muestra «Contraseña cambiada.» y vuelve al perfil. Con 400, muestra `detail` («La contraseña actual no es correcta.»…).

### M-14 · Sobre el negocio
- **CA1.** Pantalla de textos fijos del Figma: descripción, dirección, teléfono, email y horario.
- **CA2.** **Llamar al estudio** abre el marcador del teléfono con `900 000 808` (`Intent.ACTION_DIAL`).

---

## Recuperar la contraseña (pantallas nuevas)

### M-15 · Recuperar contraseña y M-16 · Nueva contraseña
No están en el Figma: se diseñan con el mismo estilo que M-01 y M-13. Sus criterios de aceptación completos están en [`../api/recuperar-password.md`](../api/recuperar-password.md), sección 5.

- **M-15:** email → «Enviar código» → `POST /api/clientes/password/olvidada` → M-16.
- **M-16:** código de 6 cifras + nueva contraseña (dos veces) → `POST /api/clientes/password/restablecer` → vuelve a M-01 con el aviso «Contraseña cambiada. Ya puedes iniciar sesión.».

---

## Errores de conexión

### M-99 · Sin conexión
- **CA1.** Se muestra si una petición falla por red (sin wifi, API apagada, timeout) o devuelve 503.
- **CA2.** Textos del Figma: «Se ha cortado el beat» y «No hay conexión… Tus reservas no se han perdido.».
- **CA3.** **Reintentar** llama a `GET /api/salud`. Con 200, vuelve a la pantalla anterior y repite la carga; si falla, se queda en M-99.

---

## Situaciones que hay que poder demostrar (las del Sprint 1)

| # | Situación | Cómo se demuestra |
|---|---|---|
| 1 | Una reserva del móvil aparece en recepción | Reservar en M-05 → aparece sola en la agenda del escritorio (E-02) en menos de 10 s |
| 2 | Una reserva telefónica bloquea un hueco del móvil | Crear en E-03 → la franja sale tachada en M-05 |
| 3 | Intento de reservar una franja ocupada | M-06 con el 409 «Estudio lleno» |
| 4 | Formulario con errores | M-02 con email mal y contraseña corta |
| 5 | Lista vacía | M-08.2 con una cuenta nueva |
| 6 | Error de conexión | Apagar la API → M-99 → encenderla → Reintentar |
