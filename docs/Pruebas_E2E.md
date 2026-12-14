# L808 · Pruebas de extremo a extremo (Sprint 3)

**Vídeo (máx. 3 min):** PEGAR_AQUI_EL_ENLACE_DEL_VIDEO

**Preparación:** base de datos recién importada (`database/l808.sql`), API encendida (`uvicorn app.main:app --reload`), emulador con la app móvil y app de escritorio abiertas a la vez.

| # | Acción | Resultado esperado | Resultado obtenido |
|---|---|---|---|
| 1 | Escritorio: entrar como `dani.recepcion` / `recepcion808` y abrir la agenda de un día futuro | Se ve la rejilla de 19:00 a 04:00 |  |
| 2 | Móvil: entrar como `djgroma@gmail.com` / `cabina808` y reservar una franja libre de ese día | M-07 «Reserva confirmada» con su código L808-A### |  |
| 3 | Escritorio: sin tocar nada | La reserva aparece sola en la agenda en menos de 10 s (refresco automático) |  |
| 4 | Escritorio: «Nueva reserva» por teléfono a otra hora del mismo día | Aparece en la agenda |  |
| 5 | Móvil: volver a elegir hora ese día | La franja de la reserva telefónica sale tachada |  |
| 6 | Móvil: intentar reservar justo esa franja | Aviso «Estudio lleno…» (409) y las horas se recargan |  |
| 7 | Escritorio: «Cambiar hora» de la reserva hecha desde el móvil | En «Mis sesiones» del móvil sale la hora nueva |  |
| 8 | Escritorio: cerrar un día libre en «Horario» (E-07) | En el móvil, ese día sale «El estudio está cerrado ese día: {motivo}.» y sin horas |  |
| 9 | Apagar la API (Ctrl+C en uvicorn) y tocar cualquier pantalla | Las dos apps muestran «Se ha cortado el beat»; al encender la API, «Reintentar» vuelve a la pantalla |  |

Al hacer la prueba (y grabar el vídeo), marcar cada paso con ✔ o, si no da el resultado esperado, con ✘ y una nota de qué pasó.

## Pruebas automáticas de la API (Postman)

Colección `postman/L808.postman_collection.json` con el entorno `L808.postman_environment.json`, carpetas 0 a 5, con la base de datos recién importada: **104 peticiones y 163 comprobaciones, 0 fallos**.
