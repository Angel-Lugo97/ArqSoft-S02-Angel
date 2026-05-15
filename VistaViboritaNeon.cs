namespace ViboritaArcade;

public sealed class VistaViboritaNeon
{
    public void Dibujar(IEstadoViborita estado)
    {
        MoverCursorAlInicio();
        PintarEncabezado(estado.Puntos);
        PintarMarcoSuperior(estado.Ancho);

        for (int y = 0; y < estado.Alto; y++)
        {
            PintarBorde();

            for (int x = 0; x < estado.Ancho; x++)
            {
                Coordenada actual = new(x, y);
                PintarCelda(actual, estado);
            }

            PintarBorde();
            Console.WriteLine();
        }

        PintarMarcoSuperior(estado.Ancho);
        Console.ResetColor();
        Console.WriteLine("Controles: Flechas o WASD para moverte | Q para salir");
    }

    public ConsoleKey LeerUltimaTecla()
    {
        ConsoleKey tecla = ConsoleKey.NoName;

        while (Console.KeyAvailable)
        {
            tecla = Console.ReadKey(intercept: true).Key;
        }

        return tecla;
    }

    public void MostrarMensajeFinal(string mensaje)
    {
        Console.ResetColor();
        Console.WriteLine(mensaje);
        Console.WriteLine("Presiona cualquier tecla para cerrar.");
        Console.ReadKey(intercept: true);
    }

    private static void PintarEncabezado(int puntos)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("╔══ ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("VIBORITA NEÓN");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(" ══╗   ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Puntos: {puntos:0000}");
        Console.ResetColor();
    }

    private static void PintarMarcoSuperior(int ancho)
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("╠" + new string('═', ancho) + "╣");
        Console.ResetColor();
    }

    private static void PintarBorde()
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.Write("║");
        Console.ResetColor();
    }

    private static void PintarCelda(Coordenada posicion, IEstadoViborita estado)
    {
        if (estado.Segmentos[0] == posicion)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("●");
        }
        else if (estado.Segmentos.Contains(posicion))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("■");
        }
        else if (estado.Fruta == posicion)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("◆");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("·");
        }

        Console.ResetColor();
    }

    private static void MoverCursorAlInicio()
    {
        try
        {
            Console.SetCursorPosition(0, 0);
        }
        catch (IOException)
        {
            Console.Clear();
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.Clear();
        }
    }
}
