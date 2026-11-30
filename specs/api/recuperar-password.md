# Spec · Recuperar la contraseña (ampliación de la API)

Un cliente que ha olvidado su contraseña pide un **código de 6 cifras** que le llega **por email** y, con él, pone una contraseña nueva desde el móvil. Es la única ampliación de la API del Sprint 2.

- **API y base de datos:** Enrique (en `api/app/routers/clientes.py`, que ya es suyo).
- **Pantallas del móvil (M-15 y M-16):** Pol.
- Solo para **clientes**. Las cuentas de los trabajadores las gestiona el negocio.

---

## 1. Flujo

1. M-01 → «¿Has olvidado la contraseña?» → **M-15**: el cliente escribe su email → `POST /api/clientes/password/olvidada`.
2. La API, si el email tiene cuenta, genera un código, guarda su hash y envía el correo. **Responde siempre lo mismo**, tenga cuenta o no.
3. **M-16**: el cliente escribe el código y la contraseña nueva → `POST /api/clientes/password/restablecer`.
4. Si todo es correcto, la contraseña cambia y el código queda gastado. La app vuelve a M-01 con el email ya escrito.

## 2. Base de datos (añadir a `database/l808.sql`)

```sql
CREATE TABLE codigos_recuperacion (
    id_codigo     INT UNSIGNED     NOT NULL AUTO_INCREMENT,
    id_cliente    INT UNSIGNED     NOT NULL,
    codigo_hash   VARCHAR(255)     NOT NULL,          -- bcrypt del código, nunca el código
    caduca_en     DATETIME         NOT NULL,          -- creado + 15 minutos
    intentos      TINYINT UNSIGNED NOT NULL DEFAULT 0,
    usado         BOOLEAN          NOT NULL DEFAULT FALSE,
    creado_en     TIMESTAMP        NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT pk_codigos_recuperacion PRIMARY KEY (id_codigo),
    CONSTRAINT fk_codigos_cliente FOREIGN KEY (id_cliente)
        REFERENCES clientes (id_cliente) ON UPDATE RESTRICT ON DELETE CASCADE,
    CONSTRAINT ck_codigos_intentos CHECK (intentos <= 5)
) ENGINE = InnoDB;

CREATE INDEX idx_codigos_cliente ON codigos_recuperacion (id_cliente, creado_en);
```

- Aquí sí se usa `ON DELETE CASCADE`: los códigos son datos temporales que no tienen sentido sin su cliente.
- El modelo `CodigoRecuperacion` se añade a `api/app/models.py`.

## 3. Endpoints

### POST /api/clientes/password/olvidada

**Body:** `{ "email": "djgroma@gmail.com" }`

**Respuesta 200** (siempre la misma, exista la cuenta o no, para no revelar qué emails están registrados):

```json
{ "detail": "Si el email tiene cuenta, te hemos enviado un código. Revisa tu correo." }
```

Qué hace por dentro, si el email existe:
1. Si ya pidió un código hace **menos de 60 segundos**, no genera otro (evita que se use para enviar correos sin parar). Responde lo mismo.
2. Marca como `usado` cualquier código anterior sin usar de ese cliente.
3. Genera un código de 6 cifras con `secrets.randbelow(1_000_000)` (con ceros a la izquierda: `004821`).
4. Guarda su hash bcrypt y `caduca_en = ahora + 15 minutos`.
5. Envía el correo **en segundo plano** (`BackgroundTasks` de FastAPI): la respuesta no espera a Gmail.

**Errores:** 400 si el email no tiene formato válido.

### POST /api/clientes/password/restablecer

**Body:**

```json
{ "email": "djgroma@gmail.com", "codigo": "004821", "password_nueva": "nuevaClave808" }
```

**Respuesta 200:** `{ "detail": "Contraseña cambiada. Ya puedes iniciar sesión." }`

Comprueba, en este orden:
1. Que exista el cliente y tenga un código sin usar y sin caducar. Si no → **400** «Código incorrecto o caducado.» (el mismo mensaje si el email no existe).
2. Que el código coincida con el hash. Si no, suma un intento y → **400** «Código incorrecto o caducado.».
3. Si llega a **5 intentos**, el código se marca como usado → **400** «Demasiados intentos. Pide un código nuevo.».
4. Si es correcto: guarda la contraseña nueva (bcrypt), marca el código como usado → **200**.

**Errores de validación (400):** `codigo` debe tener exactamente 6 cifras; `password_nueva`, mínimo 8 caracteres.

## 4. Envío del correo

- Librería: **`smtplib`** y **`email.message`**, que vienen con Python (no hay que instalar nada).
- Servidor: **Gmail** (`smtp.gmail.com`, puerto 587, STARTTLS) con una **cuenta del estudio** y una **contraseña de aplicación**.
- Nuevas variables en `.env` y `.env.example` (en `.env.example`, sin valores reales):

```
SMTP_HOST=smtp.gmail.com
SMTP_PORT=587
SMTP_USER=
SMTP_PASSWORD=
SMTP_REMITENTE=L808 Estudio <l808.estudio@gmail.com>
```

- **Modo pruebas:** si `SMTP_USER` o `SMTP_PASSWORD` están vacíos, no se envía nada y el código se escribe en la terminal de `uvicorn`:
  `[MODO PRUEBAS] Código de recuperación para djgroma@gmail.com: 004821`.
  Así cualquiera puede probarlo sin configurar Gmail.
- Si Gmail falla, el error se escribe en la terminal y **no** se informa al cliente (ya recibió su 200).

**El correo:**
- Asunto: `Tu código de L808: 004821`.
- Cuerpo en HTML con los colores de L808 (fondo `#0E0F11`, acento `#12D3A0`), el código bien grande, «Caduca en 15 minutos» y «Si no lo has pedido tú, ignora este correo». Incluye también una versión en texto plano.

### Cómo crear la contraseña de aplicación de Gmail (una vez, en el PC de la demo)
1. Crear la cuenta de Gmail del estudio.
2. Activar la **verificación en 2 pasos** (Cuenta de Google → Seguridad).
3. Ir a **Contraseñas de aplicaciones**, crear una llamada «L808 API» y copiar las 16 letras.
4. Ponerlas en `SMTP_PASSWORD` del `.env` (**nunca** en GitHub).

## 5. Pantallas del móvil (nuevas, con el estilo del Figma)

### M-15 · Recuperar contraseña
- **CA1.** Título «Recupera tu contraseña», texto «Te enviaremos un código de 6 cifras a tu email.», campo Email (con el email de M-01 si se había escrito) y botón **Enviar código**.
- **CA2.** Llama a `POST /api/clientes/password/olvidada`. Con 200, abre M-16 pasando el email.
- **CA3.** Con 400, muestra el error bajo el campo email.

### M-16 · Nueva contraseña
- **CA1.** Texto «Hemos enviado un código a djgroma@gmail.com»; campos Código (6 cifras, teclado numérico), Nueva contraseña y Repite la nueva contraseña; botón **Cambiar contraseña**.
- **CA2.** Si las contraseñas no coinciden → «Las contraseñas no coinciden», sin llamar a la API.
- **CA3.** Llama a `POST /api/clientes/password/restablecer`. Con 200, vuelve a M-01 con el email escrito y el aviso «Contraseña cambiada. Ya puedes iniciar sesión.».
- **CA4.** Con 400, muestra `detail` («Código incorrecto o caducado.», «Demasiados intentos…»).
- **CA5.** Enlace **Reenviar código**, desactivado durante 60 segundos con cuenta atrás, que vuelve a llamar a `olvidada`.

## 6. Pruebas (añadir a la colección de Postman, carpeta «1 Clientes»)

| Prueba | Esperado |
|---|---|
| Pedir código con email existente | 200 y el código en la terminal (modo pruebas) |
| Pedir código con email que no existe | 200 con el mismo mensaje |
| Pedir código con email mal escrito | 400 |
| Restablecer con código incorrecto | 400 «Código incorrecto o caducado.» |
| 5 códigos incorrectos seguidos | El 5.º da «Demasiados intentos…» |
| Restablecer con el código correcto | 200, y el login con la contraseña nueva da 200 |
| Usar el mismo código otra vez | 400 |
| Contraseña nueva de 5 caracteres | 400 |

En Postman el código real no se puede saber de antemano; para la prueba «con el código correcto» se copia de la terminal a mano. Las demás se automatizan.
