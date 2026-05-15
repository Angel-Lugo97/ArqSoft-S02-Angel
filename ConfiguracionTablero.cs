namespace ViboritaArcade;

public sealed class ConfiguracionTablero
{
    public int Ancho { get; }
    public int Alto { get; }
    public int VelocidadMilisegundos { get; }
    public int PuntosPorFruta { get; }

    public ConfiguracionTablero(int ancho = 32, int alto = 16, int velocidadMilisegundos = 160, int puntosPorFruta = 10)
    {
        Ancho = ancho;
        Alto = alto;
        VelocidadMilisegundos = velocidadMilisegundos;
        PuntosPorFruta = puntosPorFruta;
    }
}
