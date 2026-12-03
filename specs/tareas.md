# Tareas · Sprint 3

Plazo: **2 semanas**. Cada tarea indica responsable, de qué depende y cuándo está hecha. Una tarea está **hecha** cuando cumple los criterios de aceptación (CA) de su pantalla en la spec y está unida a `main` con *pull request*.

**Regla:** las tareas base (**T-E01** y **T-M01**) y los logins (**T-E02** y **T-M02**) van primero y bloquean al resto de su app. Tienen que estar en `main` en los dos primeros días.

## Reparto

| Persona | App | Qué hace |
|---|---|---|
| **Enrique** | Escritorio + API | Base del escritorio, E-01 acceso, barra lateral, E-05/E-06/E-06b servicios, E-99 sin conexión. Además, la ampliación de la API para recuperar la contraseña |
| **Oriol** | Escritorio | E-02 agenda, E-03 nueva reserva, E-04/E-04b búsqueda (las pantallas de sus propios endpoints) |
| **Pol** | Móvil | Base del móvil, M-01 login, M-02 registro, M-11 a M-14 perfil, M-99 sin conexión y M-15/M-16 recuperar contraseña |
| **Adrián** | Móvil | M-03 a M-10: catálogo, reservar y mis sesiones (las pantallas de sus propios endpoints) |

---

## App de escritorio

| ID | Tarea | Resp. | Depende de | Hecha cuando |
|---|---|---|---|---|
| **T-E01** | **Base del proyecto**: solución en `escritorio/`, `ApiConfig`, `ApiClient` (todos los métodos), `ApiException`, `SesionManager`, `Formatos`, `Tema`, `FormPrincipal` con la barra lateral y la carga de UserControls | Enrique | — | La app arranca y `SaludAsync()` devuelve `true` con la API encendida |
| **T-E02** | E-01 Acceso del personal + «Mantener la sesión» | Enrique | T-E01 | CA1–CA5 de E-01 |
| T-E03 | Barra lateral con el trabajador y cerrar sesión | Enrique | T-E02 | CA1–CA3 de la barra lateral |
| T-E04 | E-02 Agenda del día (rejilla + panel de detalle) | Oriol | T-E02 | CA1–CA9 de E-02 |
| T-E05 | E-03 Nueva reserva (y estudio lleno) | Oriol | T-E04 | CA1–CA10 de E-03 |
| T-E06 | E-04 / E-04b Buscar reservas | Oriol | T-E02 | CA1–CA6 de E-04 |
| T-E07 | E-05 Servicios | Enrique | T-E03 | CA1–CA3 de E-05 |
| T-E08 | E-06 / E-06b Crear y editar servicio | Enrique | T-E07 | CA de E-06 y E-06b |
| T-E09 | E-99 Sin conexión | Enrique | T-E01 | CA1–CA3 de E-99 |

Mientras Enrique termina T-E01 y T-E02, Oriol puede ir preparando el diseño de la rejilla de la agenda (E-02) con datos de prueba escritos a mano.

## App móvil

| ID | Tarea | Resp. | Depende de | Hecha cuando |
|---|---|---|---|---|
| **T-M01** | **Base del proyecto**: proyecto Android en `movil/`, dependencias, manifest, `ApiConfig`, `ApiClient`, `L808Api`, `ApiCallback`, `ApiError`, `SesionManager`, `Formatos`, tema y `MainActivity` con la barra inferior | Pol | — | La app arranca en el emulador y una llamada a `/api/salud` responde |
| **T-M02** | M-01 Inicio de sesión | Pol | T-M01 | CA1–CA7 de M-01 |
| T-M03 | M-02 Registro con errores | Pol | T-M02 | CA1–CA5 de M-02 |
| T-M04 | M-03 Inicio y catálogo | Adrián | T-M02 | CA1–CA5 de M-03 |
| T-M05 | M-04 Detalle de servicio | Adrián | T-M04 | CA1–CA4 de M-04 |
| T-M06 | M-05 / M-06 Elegir día y hora + franja ocupada | Adrián | T-M05 | CA de M-05 y M-06 |
| T-M07 | M-07 Reserva confirmada | Adrián | T-M06 | CA1–CA3 de M-07 |
| T-M08 | M-08 / M-08.2 / M-09 / M-09.2 Mis sesiones | Adrián | T-M02 | CA de M-08 y M-09 |
| T-M09 | M-10 Detalle y cancelar | Adrián | T-M08 | CA1–CA4 de M-10 |
| T-M10 | M-11 Perfil y cerrar sesión | Pol | T-M02 | CA1–CA3 de M-11 |
| T-M11 | M-12 Datos y avatar (color y foto) | Pol | T-M10 | CA1–CA6 de M-12 |
| T-M12 | M-13 Cambiar contraseña | Pol | T-M10 | CA1–CA4 de M-13 |
| T-M13 | M-14 Sobre el negocio | Pol | T-M10 | CA1–CA2 de M-14 |
| T-M14 | M-99 Sin conexión (conectado a `ApiCallback`) | Pol | T-M01 | CA1–CA3 de M-99 en cualquier pantalla |
| T-M15 | M-15 / M-16 Recuperar contraseña | Pol | T-M02 y T-A01 | CA de M-15 y M-16 (`api/recuperar-password.md`) |

Mientras Pol termina T-M01 y T-M02, Adrián puede ir maquetando M-03 a M-05 con datos de prueba escritos a mano.

## Ampliación de la API

| ID | Tarea | Resp. | Depende de | Hecha cuando |
|---|---|---|---|---|
| **T-A01** | Recuperar contraseña: tabla, modelo, `correo.py` con modo pruebas, 2 endpoints | Enrique | — | Las pruebas de la sección 6 de `api/recuperar-password.md` salen bien y la colección de Postman del Sprint 2 sigue en verde |
| T-A02 | Peticiones nuevas en Postman | Enrique | T-A01 | Están en la carpeta «1 Clientes» y pasan |
| T-A03 | Cuenta de Gmail del estudio + contraseña de aplicación en el `.env` del PC de la demo | Enrique | T-A01 | Llega un correo real con el código |

T-A01 se hace **pronto** (días 2–4), para que Pol pueda conectar M-15/M-16.

## Todos

| ID | Tarea | Resp. | Hecha cuando |
|---|---|---|---|
| T-X01 | Leer y aprobar este SDD | Todos | Los 4 lo han leído y no quedan dudas |
| T-X02 | Prueba conjunta: las 6 situaciones del Sprint 1 + recuperar contraseña | Todos | Todo se demuestra con el móvil y el escritorio a la vez |
| T-X03 | README del repo: cómo arrancar API, móvil y escritorio | Enrique | Alguien que no ha visto el proyecto lo pone en marcha siguiéndolo |
| T-X04 | Presentación y demo | Todos | Ensayada al menos una vez entera |

---

## Calendario orientativo

| Días | Objetivo |
|---|---|
| 1 | T-X01 (SDD aprobado). Todos con las herramientas instaladas y la API funcionando |
| 1–2 | T-E01 + T-E02 (Enrique) y T-M01 + T-M02 (Pol) en `main` |
| 2–4 | T-A01 recuperar contraseña en la API (Enrique) |
| 3–7 | Pantallas principales: agenda y nueva reserva (Oriol), catálogo y reserva (Adrián), servicios (Enrique), registro y perfil (Pol) |
| 8–10 | El resto de pantallas, errores (M-99, E-99) y recuperar contraseña en el móvil |
| 11–12 | T-X02 prueba conjunta, corrección de fallos y T-X03 README |
| 13–14 | T-X04 presentación y entrega |

## Seguimiento

| ID | Estado |
|---|---|
| T-E01 | ✅ Hecha |
| T-E02 | ✅ Hecha |
| T-E03 | ✅ Hecha |
| T-E07 | ✅ Hecha |
| T-E08 | ✅ Hecha |
| T-E09 | ✅ Hecha |
| T-A01 | ✅ Hecha |
| T-A02 | ✅ Hecha |
| T-M01 | ⬜ Pendiente |

(Cada uno actualiza esta tabla en su *pull request*: ⬜ Pendiente · 🟨 En curso · ✅ Hecha.)
