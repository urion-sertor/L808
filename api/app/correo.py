"""
Envío del correo con el código para recuperar la contraseña · Responsable: Enrique

- Usa smtplib y email.message, que vienen con Python: no hay que instalar nada.
- Gmail: smtp.gmail.com, puerto 587 (STARTTLS), con una contraseña de aplicación.
- Modo pruebas: si en el .env no están SMTP_USER y SMTP_PASSWORD, no se envía nada
  y el código se escribe en la terminal de uvicorn.
- Se llama en segundo plano (BackgroundTasks), así que si Gmail falla el cliente
  ya tiene su respuesta: el error solo se ve en la terminal.
"""
import logging
import smtplib
from email.message import EmailMessage
from html import escape

from . import config

log = logging.getLogger("uvicorn.error")


def modo_pruebas() -> bool:
    return not (config.SMTP_USER and config.SMTP_PASSWORD)


def enviar_codigo(email: str, nombre: str, codigo: str) -> None:
    """Envía el código de 6 cifras a un cliente (o lo escribe en la terminal en modo pruebas)."""
    if modo_pruebas():
        log.warning("[MODO PRUEBAS] Código de recuperación para %s: %s", email, codigo)
        return

    mensaje = EmailMessage()
    mensaje["Subject"] = f"Tu código de L808: {codigo}"
    mensaje["From"] = config.SMTP_REMITENTE
    mensaje["To"] = email
    mensaje.set_content(_texto(nombre, codigo))
    mensaje.add_alternative(_html(nombre, codigo), subtype="html")

    try:
        with smtplib.SMTP(config.SMTP_HOST, config.SMTP_PORT, timeout=15) as servidor:
            servidor.starttls()
            servidor.login(config.SMTP_USER, config.SMTP_PASSWORD)
            servidor.send_message(mensaje)
        log.info("Código de recuperación enviado a %s", email)
    except Exception as e:  # noqa: BLE001 — cualquier fallo de Gmail se registra y ya
        log.error("No se pudo enviar el correo a %s: %s", email, e)


def _texto(nombre: str, codigo: str) -> str:
    return (
        f"Hola, {nombre}:\n\n"
        f"Tu código para cambiar la contraseña de L808 es: {codigo}\n\n"
        f"Caduca en {config.CODIGO_CADUCA_MIN} minutos.\n"
        "Si no lo has pedido tú, ignora este correo: tu contraseña no cambia.\n\n"
        "L808 · Estudio de freestyle"
    )


def _html(nombre: str, codigo: str) -> str:
    return f"""\
<!DOCTYPE html>
<html lang="es"><body style="margin:0;padding:0;background:#EEF1EF;">
<table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="background:#EEF1EF;padding:32px 0;">
<tr><td align="center">
  <table role="presentation" width="480" cellpadding="0" cellspacing="0"
         style="background:#0E0F11;border-radius:16px;font-family:Arial,Helvetica,sans-serif;color:#FFFFFF;">
    <tr><td style="padding:32px 36px 8px;">
      <div style="display:inline-block;background:#12D3A0;color:#FFFFFF;font-weight:bold;
                  font-size:18px;padding:12px 14px;letter-spacing:1px;">L808</div>
    </td></tr>
    <tr><td style="padding:16px 36px 0;font-size:16px;line-height:1.5;">
      Hola, {escape(nombre)}:<br>
      Este es tu código para cambiar la contraseña:
    </td></tr>
    <tr><td align="center" style="padding:24px 36px;">
      <div style="font-size:40px;font-weight:bold;letter-spacing:10px;color:#12D3A0;
                  border:2px solid #12D3A0;border-radius:12px;padding:16px 8px;">{codigo}</div>
    </td></tr>
    <tr><td style="padding:0 36px 32px;font-size:14px;line-height:1.6;color:#BFC7C4;">
      Caduca en {config.CODIGO_CADUCA_MIN} minutos.<br>
      Si no lo has pedido tú, ignora este correo: tu contraseña no cambia.
    </td></tr>
  </table>
  <div style="font-family:Arial,Helvetica,sans-serif;font-size:12px;color:#5A6360;padding-top:14px;">
    L808 · Estudio de freestyle · Lunes a sábado, 19:00 – 04:00
  </div>
</td></tr></table>
</body></html>"""
