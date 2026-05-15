namespace AhorcadoApp;

public sealed class PartidaAhorcado
{
    private const int MaximoErrores = 6;
    private readonly string _respuesta;
    private readonly HashSet<char> _intentos = new();

    public PartidaAhorcado(IProveedorPalabras proveedorPalabras)
    {
        _respuesta = proveedorPalabras.SeleccionarPalabra().ToLowerInvariant();
        ErroresDisponibles = MaximoErrores;
    }

    public string Respuesta => _respuesta;
    public int ErroresDisponibles { get; private set; }
    public bool PistaActiva => ErroresDisponibles <= 3;
    public IReadOnlyCollection<char> Intentos => _intentos;

    public bool YaFueIntentada(char letra)
    {
        return _intentos.Contains(Normalizar(letra));
    }

    public void ProbarLetra(char letra)
    {
        char intento = Normalizar(letra);

        if (!_intentos.Add(intento))
            return;

        if (!_respuesta.Contains(intento))
            ErroresDisponibles--;
    }

    public string ObtenerProgreso()
    {
        return string.Join(' ', _respuesta.Select(letra => _intentos.Contains(letra) ? letra : '_'));
    }

    public bool EstaCompletada()
    {
        return _respuesta.All(_intentos.Contains);
    }

    public bool SinOportunidades()
    {
        return ErroresDisponibles <= 0;
    }

    private static char Normalizar(char letra)
    {
        return char.ToLowerInvariant(letra);
    }
}
