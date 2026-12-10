# Ampliación de la API · Mover reservas y días cerrados

**Responsable:** Enrique (API y pantalla E-07). Las pantallas que lo usan: Oriol («Cambiar hora» en E-02) y Adrián (día cerrado en M-05).

**Por qué:** el enunciado del Sprint 3 pide que recepción pueda **reasignar franjas** y **gestionar horarios y festivos**. La API del Sprint 2 no tenía ninguna de las dos cosas.

**Decisión sobre el horario:** el horario semanal es fijo (lunes a sábado, 19:00 – 04:00) y está en `reglas.py`. Lo que se gestiona desde el escritorio son los **días cerrados**: festivos, vacaciones o cualquier noche en la que el estudio no abra. Hacer el horario semanal editable queda fuera de alcance.

---

## 1. Mover una reserva a otra hora

```
PATCH /api/agenda/reservas/{codigo}/mover          (token de trabajador)
{ "inicio": "2026-12-05T23:00:00" }
```

- Mantiene el servicio, la duración, el cliente, el origen y el precio. Solo cambia `inicio` y `fin`.
- Aplica las **mismas reglas** que crear una reserva: horario, futuro, día cerrado y anti-solapes con `FOR UPDATE`. Al buscar solapes **no cuenta la propia reserva**, así que se puede mover media hora dentro de su propia franja.

| Respuesta | Cuándo | `detail` |
|---|---|---|
| 200 | Movida | La reserva con la hora nueva (mismo formato que la agenda) |
| 400 | No está confirmada | «Solo se pueden mover reservas confirmadas.» |
| 400 | Fuera de horario, en el pasado o día cerrado | Los mensajes de siempre de `reglas.py` / «Ese día el estudio está cerrado: {motivo}.» |
| 404 | No existe | «Reserva no encontrada.» |
| 409 | Ocupado | «Estudio lleno. A las 23:00 la cabina ya está reservada por Iván M. Elige otra hora.» |

## 2. Días cerrados

### Tabla

```sql
CREATE TABLE dias_cerrados (
    fecha          DATE          NOT NULL,
    motivo         VARCHAR(100)  NOT NULL,
    id_trabajador  INT UNSIGNED  NOT NULL,
    creado_en      TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_dias_cerrados PRIMARY KEY (fecha),
    CONSTRAINT fk_dias_cerrados_trabajador FOREIGN KEY (id_trabajador)
        REFERENCES trabajadores (id_trabajador) ON UPDATE RESTRICT ON DELETE RESTRICT
) ENGINE = InnoDB;
```

`fecha` es **la noche**: cerrar el 24/12 cierra de 19:00 del 24 a 04:00 del 25. Datos de prueba: `2026-12-24 · Nochebuena` y `2026-12-31 · Nochevieja`.

### Endpoints

| Método y ruta | Token | Qué hace |
|---|---|---|
| `GET /api/dias-cerrados?desde=AAAA-MM-DD` | Trabajador | Lista de días cerrados desde esa fecha (por defecto, hoy), ordenada |
| `POST /api/dias-cerrados` `{ "fecha", "motivo" }` | Trabajador | Cierra un día → 201 |
| `DELETE /api/dias-cerrados/{fecha}` | Trabajador | Vuelve a abrir el día → 200 «Día abierto de nuevo.» |

Respuesta de cada día: `{ "fecha": "2026-12-24", "motivo": "Nochebuena", "cerrado_por": { "id_trabajador": 1, "nombre": "Dani García" } }`.

| Error | Cuándo | `detail` / campo |
|---|---|---|
| 400 con `errores` | Motivo vacío o de más de 100 caracteres | `motivo`: «El motivo es obligatorio» |
| 400 | Fecha pasada | «No se puede cerrar un día que ya ha pasado.» |
| 400 | Domingo | «Los domingos el estudio ya está cerrado.» |
| 409 | Ya estaba cerrado | «Ese día ya está cerrado.» |
| 409 | Hay reservas confirmadas esa noche | «Esa noche hay 2 reservas confirmadas. Muévelas o cancélalas antes de cerrar el día.» |
| 404 (DELETE) | No estaba cerrado | «Ese día no está cerrado.» |

### Efecto en el resto de la API

- **Crear reserva** (móvil o escritorio) y **mover** a un día cerrado → 400 «Ese día el estudio está cerrado: Nochebuena.»
- **`GET /api/reservas/disponibilidad`** en un día cerrado → 200 con `"cerrado": true`, `"motivo": "Nochebuena"` y `"franjas": []`. En un día normal, `"cerrado": false` y `"motivo": null`.
- **`GET /api/agenda`** de un día cerrado → 200 con `"cerrado": true` y `"motivo"`.

---

## 3. Archivos que se tocan

| Archivo | Cambio |
|---|---|
| `database/l808.sql` | Tabla `dias_cerrados` + 2 días de prueba |
| `api/app/models.py` | Clase `DiaCerrado` |
| `api/app/reglas.py` | `validar_dia_abierto(db, fecha)`; se llama al crear y al mover. `buscar_solape` acepta una reserva que excluir |
| `api/app/schemas/agenda.py` | `MoverIn`, `DiaCerradoIn`, `DiaCerradoOut`; `cerrado` y `motivo` en la agenda |
| `api/app/schemas/reservas.py` | `cerrado` y `motivo` en la disponibilidad |
| `api/app/routers/agenda.py` | `PATCH …/mover` |
| `api/app/routers/dias_cerrados.py` (nuevo) | Los 3 endpoints de días cerrados |
| `postman/` | Carpeta «5 Mover y días cerrados (Enrique)»: 20 peticiones |

## 4. Pantallas

- **E-02 · Cambiar hora (Oriol):** botón en el panel de detalle (solo en confirmadas) → diálogo con fecha y horas libres (disponibilidad del servicio de esa reserva) → `PATCH …/mover`. Ver `escritorio/spec.md`.
- **E-07 · Horario y festivos (Enrique):** pantalla nueva del escritorio. Ver `escritorio/spec.md`.
- **M-05 en un día cerrado (Adrián):** en lugar de las franjas, «El estudio está cerrado ese día: Nochebuena.». Ver `movil/spec.md`.

## 5. Pruebas (Postman)

Están en la carpeta «5 Mover y días cerrados (Enrique)». Crean sus propias reservas el viernes 12/03/2027 para no depender de fechas que se quedan en el pasado.


1. Mover A036 a una hora libre → 200 con la hora nueva.
2. Mover a una hora ocupada → 409 con el nombre del cliente.
3. Mover una realizada → 400.
4. Cerrar el 24/12 → 409 «ya está cerrado» (está en los datos de prueba).
5. Cerrar un día con reservas → 409 con el número de reservas.
6. Cerrar un domingo → 400. Cerrar ayer → 400. Motivo vacío → 400 con `errores`.
7. Cerrar un día libre → 201; disponibilidad de ese día → `cerrado: true` y sin franjas; reservar ese día → 400; abrirlo de nuevo → 200.
