# Spec · App de escritorio (recepción)

La app de escritorio permite al personal de recepción **ver la agenda de cada noche, apuntar reservas por teléfono o presenciales, buscar reservas, marcar sesiones como realizadas o canceladas y gestionar el catálogo de servicios**. Reproduce las 10 pantallas de escritorio del Figma, más una nueva (E-07 Horario y festivos), y usa los endpoints de trabajadores, agenda, servicios y días cerrados de la API.

**Equipo:** Enrique (base, acceso, barra lateral, servicios, horario y festivos, sin conexión) y Oriol (agenda, cambiar hora, nueva reserva y búsqueda).

Cuenta de prueba: `dani.recepcion` / `recepcion808`. Para que los ejemplos cuadren, reimporta `database/l808.sql` antes de probar.

Cada historia lleva **criterios de aceptación** (CA). Una pantalla está terminada cuando se cumplen todos.

**Para todas las pantallas que piden datos:** se ven los 4 estados de la constitución (cargando, éxito, error y vacío), usando `MostrarCargando()`, `MostrarVacio()` y `ManejarError()` de `VistaBase`.

---

## Acceso

### E-01 · Acceso del personal
**Historia:** como trabajador, quiero entrar con mi usuario para gestionar la agenda.

- **CA1.** Campos Usuario y Contraseña. **Entrar** llama a `POST /api/trabajadores/login`.
- **CA2.** Con 200, se guarda el token y se abre `FormPrincipal` en la **Agenda** del día actual.
- **CA3.** Con 401, se muestra «Usuario o contraseña incorrectos.» y se vacía la contraseña.
- **CA4.** Si se marca «Mantener la sesión en este ordenador», el token se guarda en un archivo de la carpeta del usuario (`%AppData%\L808\sesion.json`). Al abrir la app con ese archivo, se llama a `GET /api/trabajadores/me`: con 200 se entra directo; con 401 se borra el archivo y se pide login. Como el token de la API caduca a los 120 minutos, pasado ese tiempo se vuelve a pedir el login.
- **CA5.** La tecla Enter en la contraseña equivale a pulsar Entrar.

### Barra lateral (común a E-02 … E-06b)
- **CA1.** Logo L808, «Recepción» y el trabajador: `Dani · encargado`, con `nombre` y `rol` de `GET /api/trabajadores/me` (el rol en minúsculas: «encargado» / «recepción»).
- **CA2.** Menú: **Agenda**, **Reservas**, **Servicios** y **Horario**. La sección activa se marca en verde.
- **CA3.** **Cerrar sesión** borra el token (y el archivo de sesión) y vuelve a E-01.

---

## Agenda

### E-02 · Agenda del día
**Historia:** como recepción, quiero ver todas las sesiones de una noche para organizar la cabina.

- **CA1.** Título con la fecha larga: «Viernes 13 de noviembre». Botones para ir al día anterior y siguiente, y un selector de fecha.
- **CA2.** Los datos salen de `GET /api/agenda?fecha=AAAA-MM-DD`: la noche completa, de 19:00 a 04:00.
- **CA3.** Se dibuja una **rejilla de horas de 19:00 a 04:00** con cada reserva como un bloque a su altura: `21:00 – 22:00 · Batalla grabada` y debajo el nombre del cliente. Con los datos de prueba del 13/11 salen Iván M. (21:00), Marta Ruiz (00:00) y Dj Groma (01:00).
- **CA4.** Al hacer clic en un bloque se abre el **panel de detalle** de la derecha: estado, teléfono, servicio, hora, código, precio y «Registrada por» (o «App» si `registrada_por` es `null`).
- **CA5.** En el panel, **Marcar como realizada** llama a `PATCH /api/agenda/reservas/{codigo}/realizada` y **Cancelar reserva** a `.../cancelar` (con confirmación). Tras un 200 se recarga la agenda; con 400 o 409 se muestra `detail`.
- **CA6.** Las reservas realizadas se ven atenuadas; las canceladas no salen (la API no las envía).
- **CA7.** **Refresco automático cada 10 segundos** (un `Timer`), sin parpadeo y sin perder la reserva seleccionada en el panel. También hay un botón **Actualizar**. Así una reserva hecha desde el móvil aparece sola (prueba E2E).
- **CA8.** Los domingos la API devuelve 400: se muestra «El estudio no abre los domingos» en lugar de la rejilla.
- **CA9.** **Nueva reserva** abre E-03 con la fecha que se está viendo.
- **CA10.** Si la noche está cerrada (`"cerrado": true`), en lugar de la rejilla se muestra «Estudio cerrado: Nochebuena».
- **CA11.** Sin reservas esa noche (estado vacío): la rejilla vacía con el texto «No hay sesiones esta noche».

### E-02b · Cambiar hora (nueva, sin Figma: mismo estilo que E-03)
**Historia:** como recepción, quiero mover una reserva a otra hora cuando el cliente llama para cambiarla.

- **CA1.** En el panel de detalle de una reserva **confirmada**, botón **Cambiar hora**.
- **CA2.** Abre un diálogo con la reserva («Batalla grabada · Dj Groma · 01:00 – 02:00»), la fecha (por defecto la misma) y las horas libres de `GET /api/reservas/disponibilidad` para su servicio.
- **CA3.** **Guardar** llama a `PATCH /api/agenda/reservas/{codigo}/mover` con el `inicio` nuevo. Con 200 se cierra y la agenda se recarga en el día nuevo con la reserva seleccionada.
- **CA4.** Con 409 o 400 se muestra el `detail` en rojo en el diálogo y se recargan las horas libres.

### E-03 · Nueva reserva (y estudio lleno)
**Historia:** como recepción, quiero apuntar una reserva cuando un cliente llama o viene al local.

- **CA1.** **Origen**: Teléfono o Presencial (uno seleccionado por defecto: Teléfono).
- **CA2.** **Cliente**: campo de texto donde se escribe el nombre o el teléfono. Mientras se escribe (a partir de 3 letras), se llama a `GET /api/agenda/clientes?q=` y se muestra una lista de coincidencias. Al elegir una, se guarda su `id_cliente` y se ven su nombre y teléfono.
- **CA3.** **Servicio**: los servicios activos de `GET /api/servicios`, con `30 min · 12 €`.
- **CA4.** **Fecha** y **hora de inicio**: las horas salen de `GET /api/reservas/disponibilidad?fecha=&id_servicio=`; las ocupadas aparecen desactivadas.
- **CA5.** Panel **«Ocupado ese día»** con las reservas de esa noche (de `GET /api/agenda?fecha=`): `21:00 – 22:00 · Presencial · Iván M.`.
- **CA6.** **Guardar reserva** llama a `POST /api/agenda/reservas` con `id_cliente` (si se eligió de la lista) o con `telefono` (si se escribió un número), además de `id_servicio`, `inicio` y `origen`.
- **CA7.** Con 201, se cierra y se vuelve a la agenda de ese día, con la reserva nueva seleccionada.
- **CA8.** Con **404** («Ese cliente no tiene cuenta. Pídele que se registre en la app.») el mensaje sale bajo el campo Cliente.
- **CA9.** Con **409** se muestra el `detail` destacado en rojo («Estudio lleno. A las 01:00 la cabina ya está reservada por Dj Groma. Elige otra hora.») y se recargan las horas libres.
- **CA10.** **Cancelar** cierra sin guardar.
- **CA11.** Si se escribe en Cliente sin elegir un resultado de la lista: con solo dígitos (9, sin contar espacios) se envía como `telefono` (y un 404 sale bajo Cliente); con otro texto no se llama a la API y sale bajo Cliente «Elige un cliente de la lista o escribe su teléfono.». Si se edita el texto después de elegir un cliente, se olvida el cliente elegido.

---

## Reservas

### E-04 · Buscar reservas y E-04b · Búsqueda sin resultados
**Historia:** como recepción, quiero buscar las reservas de un cliente o de unas fechas.

- **CA1.** Filtros: Cliente (texto), Desde, Hasta y Estado (Todas, Confirmada, Realizada, Cancelada). **Buscar** llama a `GET /api/agenda/buscar` solo con los filtros rellenos.
- **CA2.** Tabla con columnas Fecha (`Vie 13/11`), Hora, Cliente, Servicio, Código (`A034`) y Estado, y el contador «N resultados».
- **CA3.** Columna **Acciones**: **Cancelar** solo en las confirmadas (`PATCH .../cancelar`, con confirmación).
- **CA4.** Buscar «Kroma» del 01/11 al 30/11 da **4** resultados (A035, A006, A003 y A001).
- **CA5.** Sin resultados se muestra E-04b: «No hay reservas con esos datos», el texto con lo buscado y el botón **Crear una reserva** (abre E-03).
- **CA6.** Si «Desde» es posterior a «Hasta», la API da 400 y se muestra `detail`.

---

## Servicios

### E-05 · Servicios
- **CA1.** Tabla con todos los servicios, también los desactivados, de `GET /api/servicios/gestion`: Servicio (+ descripción), Duración, Precio, **Visible en la app** y **Editar**.
- **CA2.** El interruptor «Visible en la app» llama a `PATCH /api/servicios/{id}/visibilidad`. Si falla, vuelve a su posición anterior y se muestra `detail`.
- **CA3.** **Nuevo servicio** abre E-06; **Editar** abre E-06b.

### E-06 · Crear servicio
- **CA1.** Campos: Nombre, Descripción, Duración (**30 min, 1 h, 2 h, 5 h**), Precio orientativo (€) y «Visible en la app al guardar».
- **CA2.** **Guardar servicio** llama a `POST /api/servicios`. Con 201, vuelve a E-05 con el servicio nuevo en la lista.
- **CA3.** Con 400 y `errores`, cada campo marcado en rojo con su mensaje, y arriba «Revisa los N campos marcados en rojo.».
- **CA4.** Con 409 («Ya existe un servicio con ese nombre.»), el mensaje sale bajo Nombre.
- **CA5.** El Figma de E-06 ofrece «1 h 30», pero la API no la acepta: en la app la lista de duraciones es la de E-06b (decisión del Sprint 2).

### E-06b · Editar servicio
- **CA1.** Mismo formulario con los datos cargados; **Guardar cambios** llama a `PUT /api/servicios/{id}`.
- **CA2.** **Desactivar servicio** llama a `PATCH .../visibilidad` con `activo_app: false` (no hay borrar: los servicios no se borran).
- **CA3.** Mismos errores que E-06.

---

## Horario

### E-07 · Horario y festivos (nueva, sin Figma: mismo estilo que E-05)
**Historia:** como encargado, quiero cerrar el estudio un día concreto (festivo, vacaciones) para que nadie pueda reservar.

- **CA1.** Arriba, el horario fijo: «Lunes a sábado · 19:00 – 04:00. Domingos cerrado.».
- **CA2.** Tabla «Días cerrados» con los próximos de `GET /api/dias-cerrados`: Fecha (`Jue 24/12/2026`), Motivo, Cerrado por y un botón **Abrir** en cada fila.
- **CA3.** Formulario **Cerrar un día**: Fecha y Motivo. **Cerrar día** llama a `POST /api/dias-cerrados`. Con 201 se añade a la tabla.
- **CA4.** Errores: el motivo vacío se marca en rojo bajo el campo (400 con `errores`); el resto de 400 y los 409 («Esa noche hay 2 reservas confirmadas. Muévelas o cancélalas antes de cerrar el día.») salen en rojo encima del formulario.
- **CA5.** **Abrir** pide confirmación y llama a `DELETE /api/dias-cerrados/{fecha}`.
- **CA6.** Sin días cerrados (vacío): «No hay ningún día cerrado próximamente.».

---

## Errores de conexión

### E-99 · Sin conexión
- **CA1.** Si una petición falla por red o devuelve 503, se muestra en el área principal la franja roja «Sin conexión con el servidor.», «Se ha cortado el beat» y el aviso del Figma sobre no apuntar reservas en papel.
- **CA2.** **Reintentar** llama a `GET /api/salud`; con 200, recarga la sección en la que estaba.
- **CA3.** La barra lateral sigue visible, pero las acciones que llaman a la API se desactivan mientras no hay conexión.

---

## Situaciones que hay que poder demostrar (las del Sprint 1)

| # | Situación | Cómo se demuestra |
|---|---|---|
| 1 | Una reserva del móvil aparece en recepción | Reservar en el móvil → **Actualizar** en E-02 |
| 2 | Una reserva telefónica bloquea un hueco del móvil | Crear en E-03 → la franja sale tachada en M-05 |
| 3 | Intento de reservar una franja ocupada | E-03 con el 409 «Estudio lleno… por Dj Groma» |
| 4 | Formulario con errores | E-06 con nombre vacío y precio -5 |
| 5 | Lista vacía | E-04b buscando «Pedro Soler» |
| 6 | Error de conexión | Apagar la API → E-99 → encenderla → Reintentar |
| 7 | Reasignar una franja | E-02b: mover la reserva de Dj Groma a otra hora; en el móvil sale la hora nueva |
| 8 | Día cerrado | E-07: cerrar un día libre; en el móvil ese día sale cerrado |
