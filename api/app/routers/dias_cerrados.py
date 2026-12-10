"""
Días cerrados (festivos, vacaciones) · Responsable: Enrique · Sprint 3

  GET    /api/dias-cerrados             Próximos días cerrados        200 · 401
  POST   /api/dias-cerrados             Cerrar una noche              201 · 400 · 401 · 409
  DELETE /api/dias-cerrados/{fecha}     Volver a abrirla              200 · 401 · 404

El horario semanal es fijo (lunes a sábado, 19:00 – 04:00). Aquí se gestionan
las noches concretas en las que el estudio no abre. Pantalla E-07 del escritorio.
"""
from datetime import date
from typing import Optional

from fastapi import APIRouter, Depends, HTTPException, Query, status
from sqlalchemy import func, select
from sqlalchemy.orm import Session, joinedload

from .. import config, reglas
from ..database import get_db
from ..models import DiaCerrado, Reserva, Trabajador
from ..schemas.agenda import DiaCerradoIn, DiaCerradoOut, MensajeOut, TrabajadorResumenOut
from ..security import get_trabajador_actual

router = APIRouter(prefix="/api/dias-cerrados", tags=["Escritorio (trabajadores)"])


def _a_salida(dia: DiaCerrado) -> DiaCerradoOut:
    return DiaCerradoOut(
        fecha=dia.fecha,
        motivo=dia.motivo,
        cerrado_por=TrabajadorResumenOut.model_validate(dia.trabajador),
    )


@router.get(
    "",
    response_model=list[DiaCerradoOut],
    summary="Próximos días cerrados (pantalla E-07)",
)
def listar_dias_cerrados(
    desde: Optional[date] = Query(default=None, description="Desde esta fecha (por defecto, hoy)", examples=["2026-12-01"]),
    trabajador: Trabajador = Depends(get_trabajador_actual),
    db: Session = Depends(get_db),
):
    desde = desde or date.today()
    dias = db.scalars(
        select(DiaCerrado)
        .options(joinedload(DiaCerrado.trabajador))
        .where(DiaCerrado.fecha >= desde)
        .order_by(DiaCerrado.fecha.asc())
    ).all()
    return [_a_salida(d) for d in dias]


@router.post(
    "",
    response_model=DiaCerradoOut,
    status_code=status.HTTP_201_CREATED,
    summary="Cerrar una noche (pantalla E-07)",
    responses={
        400: {"model": MensajeOut, "description": "Motivo vacío, fecha pasada o domingo"},
        409: {"model": MensajeOut, "description": "Ya estaba cerrado o hay reservas confirmadas esa noche"},
    },
)
def cerrar_dia(
    datos: DiaCerradoIn,
    trabajador: Trabajador = Depends(get_trabajador_actual),
    db: Session = Depends(get_db),
):
    if datos.fecha < date.today():
        raise HTTPException(status.HTTP_400_BAD_REQUEST, "No se puede cerrar un día que ya ha pasado.")
    if datos.fecha.weekday() not in config.DIAS_ABIERTO:
        raise HTTPException(status.HTTP_400_BAD_REQUEST, "Los domingos el estudio ya está cerrado.")
    if reglas.dia_cerrado(db, datos.fecha) is not None:
        raise HTTPException(status.HTTP_409_CONFLICT, "Ese día ya está cerrado.")

    # No se cierra una noche con reservas confirmadas: primero hay que moverlas o cancelarlas
    apertura, cierre = reglas.rango_jornada(datos.fecha)
    confirmadas = db.scalar(
        select(func.count()).select_from(Reserva).where(
            Reserva.estado == "CONFIRMADA",
            Reserva.inicio >= apertura,
            Reserva.inicio < cierre,
        )
    )
    if confirmadas:
        texto = "hay 1 reserva confirmada. Muévela o cancélala" if confirmadas == 1 else \
                f"hay {confirmadas} reservas confirmadas. Muévelas o cancélalas"
        raise HTTPException(status.HTTP_409_CONFLICT, f"Esa noche {texto} antes de cerrar el día.")

    dia = DiaCerrado(fecha=datos.fecha, motivo=datos.motivo, id_trabajador=trabajador.id_trabajador)
    db.add(dia)
    db.commit()
    db.refresh(dia)
    return _a_salida(dia)


@router.delete(
    "/{fecha}",
    response_model=MensajeOut,
    summary="Volver a abrir una noche cerrada (pantalla E-07)",
    responses={404: {"model": MensajeOut, "description": "Ese día no estaba cerrado"}},
)
def abrir_dia(
    fecha: date,
    trabajador: Trabajador = Depends(get_trabajador_actual),
    db: Session = Depends(get_db),
):
    dia = reglas.dia_cerrado(db, fecha)
    if dia is None:
        raise HTTPException(status.HTTP_404_NOT_FOUND, "Ese día no está cerrado.")
    db.delete(dia)
    db.commit()
    return MensajeOut(detail="Día abierto de nuevo.")
