# Entregables

Aquí van los ejecutables de la entrega del Sprint 3:

- `L808.apk`: la app móvil (ver `movil/README.md`, apartado «Generar el APK»).
- `L808.Recepcion.exe`: la app de escritorio.

## Montar el zip de entrega

Desde la raíz del repo, en PowerShell (con todo ya subido a `main` y el enlace del vídeo en `docs/Pruebas_E2E.md`):

```
.\entregables\empaquetar.ps1 -Grupo G04
```

Genera el `.exe` y el APK si no están, y deja en el escritorio de Windows `2DAM-G04_Sprint03_Final.zip` con:
`1_Codigo_fuente` (el repo limpio + estos ejecutables), `2_Memoria_tecnica`, `3_Pruebas_E2E` y `4_Presentacion`.
