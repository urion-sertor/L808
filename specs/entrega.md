# Entrega del Sprint 3

Resumen del enunciado (`DAM_Sprint03_Guia_Frontend_SDD.docx`) y cómo lo cubrimos.

## 1. Cómo se evalúa

| Bloque | Peso | Qué miran | Dónde lo cubrimos |
|---|---|---|---|
| App móvil | 35 % | Pantallas funcionando, fieles al Figma, navegación fluida, uso correcto de la API | `movil/spec.md` (M-01 a M-16, M-99) |
| App de escritorio | 35 % | Agenda del día, CRUD de servicios, integración con la API | `escritorio/spec.md` (E-01 a E-07, E-99) |
| SDD e integración API | 15 % | DTOs a partir del esquema, llamadas asíncronas, errores de red, estados cargando / error / vacío | `constitucion.md` (secciones 4 a 6), `api/openapi.json`, mocks |
| Memoria, pruebas y defensa | 15 % | Documentación del frontend, ejecutables, pruebas E2E, presentación | Este documento |

## 2. El paquete: `2DAM-GXX_Sprint03_Final.zip`

Debe contener exactamente estas 4 cosas (GXX = número de grupo):

| # | Elemento | Contenido | Responsable |
|---|---|---|---|
| 1 | **Código fuente** | El repositorio (sin `venv/`, `bin/`, `obj/`, `build/`, `.env`), con `movil/` y `escritorio/` separadas y un `README.md` en cada una + el general. Dentro de `entregables/`: el **APK** del móvil y el **ejecutable** del escritorio | Todos; README general Enrique |
| 2 | **Memoria técnica del frontend** (PDF) | Ver apartado 3 | Todos, cada uno su parte |
| 3 | **Pruebas E2E** | Vídeo de máximo 3 minutos (enlace) **y** el guion de pruebas ejecutadas (apartado 4) | Todos |
| 4 | **Presentación** (PDF o PPTX) | 5 minutos: retos técnicos del cliente y coordinación con la API (apartado 5) | Todos |

## 3. Memoria técnica del frontend (breve)

1. **Arquitectura de cada app:** patrón (MVVM en el móvil, capas Modelos / Api / Vistas en el escritorio) y **diagrama de componentes** (pantallas → ViewModel o Vista → cliente API → API).
2. **Mapa de navegación** de las dos apps (de qué pantalla se va a cuál).
3. **Patrones de estado:** los 4 estados (cargando, éxito, error, vacío), cómo se implementan y una captura de cada uno.
4. **Integración SDD:** `openapi.json` como fuente de verdad, DTOs, mocks, tabla de tratamiento de respuestas (200 … 500) y sesión con token.
5. **Ampliaciones de la API** del Sprint 3: recuperar la contraseña, mover reservas y días cerrados.
6. **Pruebas:** resumen de Postman y de la prueba E2E.
7. **Cómo compilar y ejecutar** (resumen de los README).

## 4. Guion de la prueba E2E (y del vídeo)

Con la base de datos recién importada, la API encendida, el emulador y el escritorio abiertos uno al lado del otro:

| # | Acción | Resultado esperado |
|---|---|---|
| 1 | Escritorio: entrar como `dani.recepcion` y abrir la agenda de un día futuro | Se ve la rejilla |
| 2 | Móvil: entrar como `djgroma@gmail.com`, reservar una franja libre de ese día | M-07 «Reserva confirmada» |
| 3 | Escritorio: **sin tocar nada** | La reserva aparece en la agenda en menos de 10 s (refresco automático) |
| 4 | Escritorio: crear una reserva telefónica a otra hora del mismo día | Aparece en la agenda |
| 5 | Móvil: volver a elegir hora ese día | Esa franja sale tachada |
| 6 | Móvil: intentar reservar justo esa franja (si da tiempo, desde dos móviles) | 409 «Estudio lleno…» |
| 7 | Escritorio: «Cambiar hora» de la reserva del móvil | En el móvil, en Mis sesiones, sale la hora nueva |
| 8 | Escritorio: cerrar un día en E-07 | En el móvil, ese día sale «El estudio está cerrado» |
| 9 | Apagar la API | Las dos apps muestran «Se ha cortado el beat»; al encenderla, Reintentar funciona |

## 5. Presentación (5 minutos)

1. Qué es L808 y qué hace cada app (30 s).
2. Arquitectura: API como fuente de verdad, dos clientes (1 min).
3. Retos técnicos y cómo se resolvieron (2 min): la noche que cruza la medianoche, reservas a la vez (409), sesión con token y 401, estados de carga y error, refresco de la agenda.
4. Demo corta o el vídeo (1 min).
5. Qué haríamos después (30 s).
