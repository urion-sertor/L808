"""Configuración leída del archivo .env de la raíz del repo."""
import os
from pathlib import Path

from dotenv import load_dotenv

RAIZ_REPO = Path(__file__).resolve().parents[2]
load_dotenv(RAIZ_REPO / ".env")

DB_HOST = os.getenv("DB_HOST", "localhost")
DB_PORT = int(os.getenv("DB_PORT", "3306"))
DB_USER = os.getenv("DB_USER", "root")
DB_PASSWORD = os.getenv("DB_PASSWORD", "")
DB_NAME = os.getenv("DB_NAME", "l808")

JWT_SECRET = os.getenv("JWT_SECRET", "cambia_esto_por_una_frase_larga_y_secreta")
JWT_ALGORITHM = "HS256"
JWT_EXPIRE_MIN = int(os.getenv("JWT_EXPIRE_MIN", "120"))

# Correo para "¿Has olvidado la contraseña?" (Gmail con contraseña de aplicación).
# Si SMTP_USER o SMTP_PASSWORD están vacíos → modo pruebas: el código sale en la terminal.
SMTP_HOST = os.getenv("SMTP_HOST", "smtp.gmail.com")
SMTP_PORT = int(os.getenv("SMTP_PORT", "587"))
SMTP_USER = os.getenv("SMTP_USER", "")
SMTP_PASSWORD = os.getenv("SMTP_PASSWORD", "").replace(" ", "")
SMTP_REMITENTE = os.getenv("SMTP_REMITENTE", "") or f"L808 Estudio <{SMTP_USER}>"

CODIGO_CADUCA_MIN = 15       # minutos que vale un código
CODIGO_MAX_INTENTOS = 5      # intentos fallidos antes de anularlo
CODIGO_ESPERA_SEG = 60       # segundos mínimos entre un código y el siguiente

# Carpeta donde se guardan las fotos de avatar (se sirven en /uploads)
CARPETA_UPLOADS = Path(__file__).resolve().parents[1] / "uploads"

# Horario del estudio: abre a las 19:00 y cierra a las 04:00 del día
# siguiente, de lunes a sábado (lunes = 0 ... domingo = 6).
HORA_APERTURA = 19
HORA_CIERRE = 4
DIAS_ABIERTO = {0, 1, 2, 3, 4, 5}
