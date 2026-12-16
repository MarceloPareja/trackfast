namespace ec.edu.espe.trackfast.Mapa;

public sealed class MapaException(string mensaje, int estado = 400) : Exception(mensaje)
{
    public int Estado { get; } = estado;
}
