# L808 · Sprint 3 · SDD (Spec Driven Development)

En el Sprint 3 construimos las **dos aplicaciones reales** de L808 sobre la API del Sprint 2:

- **App móvil (Android)**: para los clientes (artistas).
- **App de escritorio (Windows)**: para los trabajadores de recepción.

Trabajamos con **SDD**: primero se escribe *qué* hay que construir y *cómo*, y después se programa siguiendo estos documentos. Si algo no está en las specs, no se programa sin hablarlo antes en el grupo.

## Archivos

| Archivo | Qué contiene | Quién lo lee |
|---|---|---|
| [`constitucion.md`](constitucion.md) | Reglas del proyecto: tecnologías, estilo, Git, cómo hablar con la API | Todos, antes de empezar |
| [`movil/spec.md`](movil/spec.md) | Qué hace cada pantalla del móvil: historias de usuario y criterios de aceptación | Pol y Adrián |
| [`escritorio/spec.md`](escritorio/spec.md) | Lo mismo para el escritorio | Enrique y Oriol |
| [`api/recuperar-password.md`](api/recuperar-password.md) | Ampliación de la API: recuperar la contraseña con un código por email | Enrique (y Pol para las pantallas) |
| [`api/mover-reserva-y-festivos.md`](api/mover-reserva-y-festivos.md) | Ampliación de la API: mover una reserva de hora y cerrar días | Enrique (y Oriol y Adrián para las pantallas) |
| [`api/openapi.json`](api/openapi.json) | El esquema de la API: la fuente de verdad para los DTOs y los mocks | Todos |
| [`entrega.md`](entrega.md) | Qué pide el enunciado, cómo se evalúa y qué hay que entregar | Todos |
| [`plan.md`](plan.md) | Cómo se construye: estructura de carpetas, clases, qué endpoint usa cada pantalla | Todos |
| [`tareas.md`](tareas.md) | Lista de tareas con responsable, dependencias y cuándo está hecha | Todos |

## Cómo usarlo con la IA

1. Pásale a tu IA **`constitucion.md`**, **`plan.md`**, la **spec de tu app** y **tus tareas** de `tareas.md`.
2. Pídele **una tarea cada vez** (por ejemplo: «haz la T-M04 siguiendo las specs»).
3. Antes de dar una tarea por hecha, comprueba **todos sus criterios de aceptación**.
4. Si la IA propone algo que contradice las specs (otra librería, otro endpoint, cambiar la API), **no lo aceptes** sin hablarlo en el grupo.

## Lo que ya existe y no se toca

- La **API** (`api/`) y la **base de datos** (`database/l808.sql`) del Sprint 2. Funcionan y están probadas (77 peticiones de Postman en verde). Las ampliaciones del Sprint 3 (recuperar la contraseña, mover reservas y días cerrados) las hace Enrique y están en `api/`.
- El **prototipo de Figma** del Sprint 1: es el diseño que hay que reproducir.
- La **memoria técnica** del Sprint 2: tiene el catálogo completo de endpoints con ejemplos de JSON.
