namespace AhorcadoApp;

public sealed class BancoPalabrasTematico : IProveedorPalabras
{
    private static readonly Random Generador = new();

    private readonly IReadOnlyDictionary<string, string[]> _catalogo = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
    {
        ["arquitectura"] =
        [
            "arquitectura",
            "componente",
            "descomposicion",
            "dependencia",
            "acoplamiento"
        ],
        ["poo"] =
        [
            "polimorfismo",
            "encapsulamiento",
            "herencia",
            "abstraccion",
            "clase"
        ],
        ["net"] =
        [
            "ensamblado",
            "namespace",
            "interfaz",
            "delegado",
            "middleware"
        ]
    };

    private readonly string _categoriaSolicitada;

    public BancoPalabrasTematico(string? categoriaSolicitada)
    {
        _categoriaSolicitada = string.IsNullOrWhiteSpace(categoriaSolicitada)
            ? "arquitectura"
            : categoriaSolicitada.Trim();
    }

    public string SeleccionarPalabra()
    {
        string categoria = _catalogo.ContainsKey(_categoriaSolicitada)
            ? _categoriaSolicitada
            : "arquitectura";

        string[] opciones = _catalogo[categoria];
        return opciones[Generador.Next(opciones.Length)];
    }
}
