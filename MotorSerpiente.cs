namespace ViboritaArcade;

public sealed class MotorSerpiente : IEstadoViborita
{
    private readonly ConfiguracionTablero _configuracion;
    private readonly Random _azar = new();
    private readonly List<Coordenada> _segmentos = new();
    private Direccion _direccionActual = Direccion.Derecha;
    private bool _perdio;

    public int Ancho => _configuracion.Ancho;
    public int Alto => _configuracion.Alto;
    public int Puntos { get; private set; }
    public bool Termino => _perdio || Gano;
    public bool Gano => _segmentos.Count == Ancho * Alto;
    public string MensajeFinal => Gano ? "Ganaste: llenaste todo el tablero." : _perdio ? "Juego terminado: la viborita chocó." : string.Empty;
    public IReadOnlyList<Coordenada> Segmentos => _segmentos;
    public Coordenada Fruta { get; private set; }

    public MotorSerpiente(ConfiguracionTablero configuracion)
    {
        _configuracion = configuracion;
        ReiniciarCuerpo();
        ColocarNuevaFruta();
    }

    public void CambiarRumbo(ConsoleKey tecla)
    {
        Direccion propuesta = tecla switch
        {
            ConsoleKey.UpArrow or ConsoleKey.W => Direccion.Arriba,
            ConsoleKey.DownArrow or ConsoleKey.S => Direccion.Abajo,
            ConsoleKey.LeftArrow or ConsoleKey.A => Direccion.Izquierda,
            ConsoleKey.RightArrow or ConsoleKey.D => Direccion.Derecha,
            _ => _direccionActual
        };

        if (!SonContrarias(_direccionActual, propuesta))
        {
            _direccionActual = propuesta;
        }
    }

    public void AvanzarUnTurno()
    {
        if (Termino)
        {
            return;
        }

        Coordenada cabezaSiguiente = _segmentos[0].Mover(_direccionActual);
        bool encontroFruta = cabezaSiguiente == Fruta;
        int limiteChoqueConCuerpo = encontroFruta ? _segmentos.Count : _segmentos.Count - 1;

        if (EstaFueraDelMapa(cabezaSiguiente) || _segmentos.Take(limiteChoqueConCuerpo).Contains(cabezaSiguiente))
        {
            _perdio = true;
            return;
        }

        _segmentos.Insert(0, cabezaSiguiente);

        if (encontroFruta)
        {
            Puntos += _configuracion.PuntosPorFruta;
            ColocarNuevaFruta();
        }
        else
        {
            _segmentos.RemoveAt(_segmentos.Count - 1);
        }
    }

    private void ReiniciarCuerpo()
    {
        int centroX = Ancho / 2;
        int centroY = Alto / 2;

        _segmentos.Add(new Coordenada(centroX, centroY));
        _segmentos.Add(new Coordenada(centroX - 1, centroY));
        _segmentos.Add(new Coordenada(centroX - 2, centroY));
    }

    private void ColocarNuevaFruta()
    {
        Coordenada nuevaFruta;

        do
        {
            nuevaFruta = new Coordenada(_azar.Next(Ancho), _azar.Next(Alto));
        }
        while (_segmentos.Contains(nuevaFruta));

        Fruta = nuevaFruta;
    }

    private bool EstaFueraDelMapa(Coordenada punto)
    {
        return punto.X < 0 || punto.X >= Ancho || punto.Y < 0 || punto.Y >= Alto;
    }

    private static bool SonContrarias(Direccion actual, Direccion propuesta)
    {
        return actual == Direccion.Arriba && propuesta == Direccion.Abajo
            || actual == Direccion.Abajo && propuesta == Direccion.Arriba
            || actual == Direccion.Izquierda && propuesta == Direccion.Derecha
            || actual == Direccion.Derecha && propuesta == Direccion.Izquierda;
    }
}
