namespace ViboritaArcade;

public readonly record struct Coordenada(int X, int Y)
{
    public Coordenada Mover(Direccion direccion)
    {
        return direccion switch
        {
            Direccion.Arriba => new Coordenada(X, Y - 1),
            Direccion.Abajo => new Coordenada(X, Y + 1),
            Direccion.Izquierda => new Coordenada(X - 1, Y),
            _ => new Coordenada(X + 1, Y)
        };
    }
}
