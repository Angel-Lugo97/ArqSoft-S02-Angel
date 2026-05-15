namespace ViboritaArcade;

public sealed class JuegoViborita
{
    private readonly ConfiguracionTablero _configuracion;
    private readonly MotorSerpiente _motor;
    private readonly VistaViboritaNeon _vista = new();

    public JuegoViborita(ConfiguracionTablero configuracion)
    {
        _configuracion = configuracion;
        _motor = new MotorSerpiente(configuracion);
    }

    public void Ejecutar()
    {
        PrepararConsola();

        while (!_motor.Termino)
        {
            _vista.Dibujar(_motor);
            ConsoleKey tecla = _vista.LeerUltimaTecla();

            if (tecla == ConsoleKey.Q)
            {
                break;
            }

            _motor.CambiarRumbo(tecla);
            _motor.AvanzarUnTurno();
            Thread.Sleep(_configuracion.VelocidadMilisegundos);
        }

        _vista.Dibujar(_motor);
        RestaurarConsola();

        string mensaje = string.IsNullOrWhiteSpace(_motor.MensajeFinal)
            ? "Saliste de la partida."
            : _motor.MensajeFinal;

        _vista.MostrarMensajeFinal(mensaje);
    }

    private static void PrepararConsola()
    {
        Console.Clear();

        try
        {
            Console.CursorVisible = false;
        }
        catch (IOException)
        {
            // Algunas terminales integradas no permiten cambiar la visibilidad del cursor.
        }
    }

    private static void RestaurarConsola()
    {
        Console.ResetColor();

        try
        {
            Console.CursorVisible = true;
        }
        catch (IOException)
        {
            // Se ignora para mantener compatibilidad entre terminales.
        }
    }
}
