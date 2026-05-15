using ViboritaArcade;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var configuracion = new ConfiguracionTablero(
    ancho: 32,
    alto: 16,
    velocidadMilisegundos: 160,
    puntosPorFruta: 10);

var juego = new JuegoViborita(configuracion);
juego.Ejecutar();
