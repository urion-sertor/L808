using L808.Recepcion.Api;
using L808.Recepcion.Sesion;
using L808.Recepcion.Util;

namespace L808.Recepcion;

/// <summary>
/// E-01 · Acceso del personal (Enrique · T-E02)
/// CA1 Usuario + Contraseña, Entrar → POST /api/trabajadores/login
/// CA2 200 → se guarda el token y se abre la Agenda
/// CA3 401 → "Usuario o contraseña incorrectos." y se vacía la contraseña
/// CA4 "Mantener la sesión en este ordenador" → %AppData%\L808\sesion.json
/// CA5 Enter en la contraseña = Entrar
/// </summary>
public class FormLogin : Form
{
    private readonly TextBox txtUsuario = Tema.Campo();
    private readonly TextBox txtPassword = Tema.Campo();
    private readonly CheckBox chkMantener = new();
    private readonly Button btnEntrar = Tema.BotonPrincipal("Entrar");
    private readonly Label lblError = Tema.TextoError();

    private readonly bool _comprobarSesionGuardada;

    public FormLogin(string? aviso = null, bool comprobarSesionGuardada = false)
    {
        _comprobarSesionGuardada = comprobarSesionGuardada;

        Text = "L808 · Recepción";
        ClientSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Tema.Fondo;
        ForeColor = Tema.TextoClaro;
        Font = Tema.Texto();
        Tema.BarraTituloOscura(this);

        ConstruirPanelIzquierdo();
        ConstruirFormulario();

        AcceptButton = btnEntrar;           // CA5: Enter = Entrar
        btnEntrar.Click += async (_, _) => await EntrarAsync();
        lblError.Text = aviso ?? "";

        Shown += async (_, _) => await AlAbrirAsync();
    }

    // ------------------------------------------------------------------ diseño

    private void ConstruirPanelIzquierdo()
    {
        var panel = new Panel { Dock = DockStyle.Left, Width = 380, BackColor = Tema.Tarjeta };

        var logo = Tema.Logo(84);
        logo.Location = new Point(48, 56);

        var titulo = new Label
        {
            Text = "Recepción",
            Font = Tema.Titulo(26f),
            ForeColor = Tema.TextoClaro,
            AutoSize = true,
            Location = new Point(44, 170),
        };

        var subtitulo = new Label
        {
            Text = "Agenda de la cabina, reservas por teléfono\ny servicios del estudio.",
            Font = Tema.Texto(10.5f),
            ForeColor = Tema.TextoSecundario,
            AutoSize = true,
            Location = new Point(48, 225),
        };

        var horario = new Label
        {
            Text = "Lunes a sábado · 19:00 – 04:00",
            Font = Tema.Negrita(9.5f),
            ForeColor = Tema.Verde,
            AutoSize = true,
            Location = new Point(48, 500),
        };

        panel.Controls.AddRange(new Control[] { logo, titulo, subtitulo, horario });
        Controls.Add(panel);
    }

    private void ConstruirFormulario()
    {
        const int x = 440, ancho = 400;

        var titulo = new Label
        {
            Text = "Acceso del personal",
            Font = Tema.Titulo(18f),
            ForeColor = Tema.TextoClaro,
            AutoSize = true,
            Location = new Point(x, 110),
        };
        var subtitulo = new Label
        {
            Text = "Acceso solo para personal autorizado",
            Font = Tema.Texto(10f),
            ForeColor = Tema.TextoSecundario,
            AutoSize = true,
            Location = new Point(x, 150),
        };

        var lblUsuario = Tema.Etiqueta("Usuario");
        lblUsuario.Location = new Point(x, 200);
        txtUsuario.SetBounds(x, 222, ancho, 30);
        txtUsuario.PlaceholderText = "dani.recepcion";

        var lblPassword = Tema.Etiqueta("Contraseña");
        lblPassword.Location = new Point(x, 268);
        txtPassword.SetBounds(x, 290, ancho, 30);
        txtPassword.UseSystemPasswordChar = true;

        chkMantener.Text = "Mantener la sesión en este ordenador";
        chkMantener.Font = Tema.Texto(9.5f);
        Tema.AplicarCasilla(chkMantener);
        chkMantener.AutoSize = true;
        chkMantener.Location = new Point(x, 336);

        lblError.SetBounds(x, 368, ancho, 40);

        btnEntrar.SetBounds(x, 412, ancho, 44);

        Controls.AddRange(new Control[]
        {
            titulo, subtitulo, lblUsuario, txtUsuario, lblPassword, txtPassword,
            chkMantener, lblError, btnEntrar,
        });
    }

    // ------------------------------------------------------------------ lógica

    /// <summary>CA4: si hay una sesión guardada y sigue valiendo, se entra directo.</summary>
    private async Task AlAbrirAsync()
    {
        if (!_comprobarSesionGuardada || !SesionManager.CargarTokenGuardado())
        {
            txtUsuario.Focus();
            return;
        }

        Ocupado(true, "Comprobando la sesión guardada…");
        try
        {
            var trabajador = await ApiClient.Instancia.MeAsync();
            SesionManager.ActualizarTrabajador(trabajador);
            L808Context.Actual.MostrarPrincipal();
        }
        catch (ApiException ex) when (ex.EsSesionCaducada)   // 401: caducada o no válida → se pide login
        {
            SesionManager.Cerrar();
            Ocupado(false, "La sesión ha caducado. Vuelve a iniciar sesión.");
            txtUsuario.Focus();
        }
        catch (ApiException ex)            // 500 u otro error: la sesión no ha caducado, se enseña el detail
        {
            ApiClient.Instancia.Token = null;   // se queda el archivo para la próxima vez
            Ocupado(false, ex.Detail);
        }
        catch (SinConexionException)
        {
            ApiClient.Instancia.Token = null;   // se queda el archivo para la próxima vez
            Ocupado(false, "Sin conexión con el servidor. Comprueba que la API está encendida.");
        }
        catch (Exception ex)
        {
            ApiClient.Instancia.Token = null;
            Ocupado(false, "Error inesperado: " + ex.Message);
        }
    }

    private async Task EntrarAsync()
    {
        var usuario = txtUsuario.Text.Trim();
        var password = txtPassword.Text;

        if (usuario.Length == 0 || password.Length == 0)
        {
            lblError.Text = "Escribe el usuario y la contraseña.";
            (usuario.Length == 0 ? txtUsuario : txtPassword).Focus();
            return;
        }

        Ocupado(true, "");
        try
        {
            var sesion = await ApiClient.Instancia.LoginAsync(usuario, password);
            SesionManager.Iniciar(sesion, chkMantener.Checked);      // CA2 y CA4
            L808Context.Actual.MostrarPrincipal();
        }
        catch (ApiException ex)            // CA3: 401 "Usuario o contraseña incorrectos."
        {
            Ocupado(false, ex.Detail);
            txtPassword.Clear();
            txtPassword.Focus();
        }
        catch (SinConexionException)
        {
            Ocupado(false, "Sin conexión con el servidor. Comprueba que la API está encendida.");
        }
        catch (Exception ex)
        {
            Ocupado(false, "Error inesperado: " + ex.Message);
        }
    }

    /// <summary>Desactiva el formulario mientras se espera a la API (para no pulsar dos veces).</summary>
    private void Ocupado(bool ocupado, string mensaje)
    {
        txtUsuario.Enabled = txtPassword.Enabled = chkMantener.Enabled = btnEntrar.Enabled = !ocupado;
        btnEntrar.Text = ocupado ? "Entrando…" : "Entrar";
        lblError.ForeColor = ocupado ? Tema.TextoSecundario : Tema.Rojo;
        lblError.Text = mensaje;
        UseWaitCursor = ocupado;
    }
}
