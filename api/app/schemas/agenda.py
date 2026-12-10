"""Formatos JSON de entrada y salida de los endpoints de escritorio y agenda (Oriol)."""
from datetime import date, datetime
from typing import Optional

from pydantic import BaseModel, ConfigDict, Field, field_validator


# ---------------------------------------------------------------- entrada
class LoginTrabajadorIn(BaseModel):
    usuario: str = Field(min_length=1, examples=["dani.recepcion"])
    password: str = Field(min_length=1, examples=["recepcion808"])


class MoverIn(BaseModel):
    """Nueva hora de inicio de una reserva (E-02b · Cambiar hora)."""
    inicio: datetime = Field(examples=["2026-12-05T23:00:00"])


class DiaCerradoIn(BaseModel):
    """Cerrar una noche (E-07 · Horario y festivos)."""
    fecha: date = Field(examples=["2027-01-06"])
    motivo: str = Field(max_length=100, examples=["Reyes"])

    @field_validator("motivo")
    @classmethod
    def motivo_obligatorio(cls, v: str) -> str:
        v = " ".join(v.split())
        if not v:
            raise ValueError("El motivo es obligatorio")
        return v


class ReservaEscritorioCreateIn(BaseModel):
    id_servicio: int = Field(gt=0, examples=[1])
    inicio: datetime = Field(examples=["2026-12-05T19:00:00"])
    origen: str = Field(examples=["TELEFONO"])
    telefono: Optional[str] = Field(default=None, examples=["600 222 999"])
    id_cliente: Optional[int] = Field(default=None, examples=[4])


# ---------------------------------------------------------------- salida: perfil y login
class TrabajadorOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)

    id_trabajador: int
    nombre: str
    usuario: str
    rol: str


class SesionTrabajadorOut(BaseModel):
    access_token: str
    token_type: str = "bearer"
    trabajador: TrabajadorOut


# ---------------------------------------------------------------- salida: reservas y agenda
class ServicioAgendaOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)

    id_servicio: int
    nombre: str
    duracion_min: int


class ClienteAgendaOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)

    id_cliente: int
    nombre_artistico: str
    telefono: Optional[str] = None


class TrabajadorResumenOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)

    id_trabajador: int
    nombre: str


class AgendaReservaOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)

    codigo_reserva: str
    inicio: datetime
    fin: datetime
    estado: str
    origen: str
    precio: float
    servicio: ServicioAgendaOut
    cliente: ClienteAgendaOut
    registrada_por: Optional[TrabajadorResumenOut] = None


class AgendaDiaOut(BaseModel):
    fecha: date
    cerrado: bool = False                 # Sprint 3: noche cerrada (festivo)
    motivo: Optional[str] = None
    reservas: list[AgendaReservaOut]


class DiaCerradoOut(BaseModel):
    fecha: date
    motivo: str
    cerrado_por: TrabajadorResumenOut


class ClienteBusquedaItemOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)

    id_cliente: int
    nombre_artistico: str
    nombre_completo: Optional[str] = None
    telefono: Optional[str] = None
    email: str


class MensajeOut(BaseModel):
    detail: str
