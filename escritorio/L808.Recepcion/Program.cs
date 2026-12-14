namespace L808.Recepcion;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Red de seguridad: si algún error se escapa en el hilo de la interfaz (por ejemplo, en un
        // evento async), se avisa con un mensaje y la app sigue abierta en lugar de cerrarse.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            MessageBox.Show(
                "Ha ocurrido un error inesperado: " + e.Exception.Message + "\n\nLa aplicación sigue abierta; puedes seguir trabajando.",
                "L808", MessageBoxButtons.OK, MessageBoxIcon.Error);

        Application.Run(new L808Context());
    }
}

/// <summary>
/// Controla qué ventana está abierta: el login (E-01) o la principal.
/// Al cerrar sesión se vuelve al login sin cerrar la aplicación.
/// La app termina cuando el usuario cierra la ventana que está abierta.
/// </summary>
public class L808Context : ApplicationContext
{
    public static L808Context Actual { get; private set; } = null!;

    public L808Context()
    {
        Actual = this;
        MostrarLogin(comprobarSesionGuardada: true);
    }

    /// <summary>Abre E-01. "aviso" es un mensaje para enseñar (por ejemplo, "La sesión ha caducado...").</summary>
    public void MostrarLogin(string? aviso = null, bool comprobarSesionGuardada = false) =>
        Cambiar(new FormLogin(aviso, comprobarSesionGuardada));

    /// <summary>Abre la ventana principal con la barra lateral.</summary>
    public void MostrarPrincipal() => Cambiar(new FormPrincipal());

    private void Cambiar(Form nueva)
    {
        var anterior = MainForm;
        MainForm = nueva;      // a partir de aquí, cerrar "nueva" es lo que cierra la app
        nueva.Show();
        anterior?.Close();
    }
}
