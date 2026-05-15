namespace AhorcadoApp;

public sealed class VistaConsola
{
    private readonly PartidaAhorcado _partida;

    public VistaConsola(PartidaAhorcado partida)
    {
        _partida = partida;
    }

    public void DibujarPantalla()
    {
        BorrarPantallaSiEsPosible();
        Console.WriteLine("=== JUEGO DEL AHORCADO ===\n");
        Console.WriteLine(ObtenerFigura());
        Console.WriteLine($"Oportunidades restantes: {_partida.ErroresDisponibles}");
        Console.WriteLine($"Letras intentadas: {FormatearIntentos()}");

        if (_partida.PistaActiva)
            Console.WriteLine($"Pista: la palabra inicia con '{_partida.Respuesta[0]}'");

        Console.WriteLine($"\nPalabra: {_partida.ObtenerProgreso()}");
    }

    public char SolicitarLetra()
    {
        while (true)
        {
            Console.Write("\nEscribe una letra: ");
            string? texto = Console.ReadLine()?.Trim();

            if (texto is { Length: > 0 } && char.IsLetter(texto[0]))
                return char.ToLowerInvariant(texto[0]);

            Console.WriteLine("Entrada no válida. Captura únicamente una letra.");
        }
    }

    public void Informar(string mensaje)
    {
        Console.WriteLine(mensaje);
    }

    public void Pausar()
    {
        Console.WriteLine("Presiona Enter para continuar...");
        Console.ReadLine();
    }

    public bool ConfirmarNuevaPartida()
    {
        Console.Write("\n¿Quieres jugar otra partida? (s/n): ");
        string? respuesta = Console.ReadLine();
        return respuesta?.Trim().Equals("s", StringComparison.OrdinalIgnoreCase) == true;
    }

    public static string ElegirCategoria()
    {
        Console.WriteLine("=== SELECCIÓN DE CATEGORÍA ===");
        Console.WriteLine("1) Arquitectura de software");
        Console.WriteLine("2) Programación orientada a objetos");
        Console.WriteLine("3) Ecosistema .NET");
        Console.Write("\nSelecciona una opción: ");

        return Console.ReadLine()?.Trim() switch
        {
            "1" => "arquitectura",
            "2" => "poo",
            "3" => "net",
            _ => "arquitectura"
        };
    }

    private string FormatearIntentos()
    {
        return _partida.Intentos.Count == 0
            ? "ninguna"
            : string.Join(", ", _partida.Intentos.OrderBy(letra => letra));
    }

    private string ObtenerFigura()
    {
        string[] dibujos =
        [
            " -----\n |   |\n     |\n     |\n     |\n     |\n=========",
            " -----\n |   |\n O   |\n     |\n     |\n     |\n=========",
            " -----\n |   |\n O   |\n |   |\n     |\n     |\n=========",
            " -----\n |   |\n O   |\n/|   |\n     |\n     |\n=========",
            " -----\n |   |\n O   |\n/|\\  |\n     |\n     |\n=========",
            " -----\n |   |\n O   |\n/|\\  |\n/    |\n     |\n=========",
            " -----\n |   |\n O   |\n/|\\  |\n/ \\  |\n     |\n========="
        ];

        int fallosRealizados = Math.Clamp(6 - _partida.ErroresDisponibles, 0, dibujos.Length - 1);
        return dibujos[fallosRealizados];
    }

    private static void BorrarPantallaSiEsPosible()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // Algunas terminales integradas de Linux/Rider no permiten limpiar la pantalla.
        }
    }
}
