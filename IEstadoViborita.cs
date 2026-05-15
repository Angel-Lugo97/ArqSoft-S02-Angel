namespace ViboritaArcade;

public interface IEstadoViborita
{
    int Ancho { get; }
    int Alto { get; }
    int Puntos { get; }
    bool Termino { get; }
    bool Gano { get; }
    string MensajeFinal { get; }
    IReadOnlyList<Coordenada> Segmentos { get; }
    Coordenada Fruta { get; }
}
