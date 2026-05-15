using AhorcadoApp;

bool continuar;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Bienvenido al Ahorcado de Arquitectura de Software\n");

do
{
    string categoria = VistaConsola.ElegirCategoria();
    IProveedorPalabras proveedor = new BancoPalabrasTematico(categoria);
    var partida = new PartidaAhorcado(proveedor);
    var pantalla = new VistaConsola(partida);

    while (!partida.EstaCompletada() && !partida.SinOportunidades())
    {
        pantalla.DibujarPantalla();
        char letra = pantalla.SolicitarLetra();

        if (partida.YaFueIntentada(letra))
        {
            pantalla.Informar("Esa letra ya fue utilizada. Intenta con otra.");
            pantalla.Pausar();
            continue;
        }

        partida.ProbarLetra(letra);
    }

    pantalla.DibujarPantalla();

    string resultado = partida.EstaCompletada()
        ? $"\n¡Ganaste! La palabra correcta era: {partida.Respuesta}"
        : $"\nPerdiste. La palabra correcta era: {partida.Respuesta}";

    pantalla.Informar(resultado);
    continuar = pantalla.ConfirmarNuevaPartida();
    Console.WriteLine();
} while (continuar);

Console.WriteLine("Gracias por jugar.");
