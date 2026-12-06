using ec.edu.espe.trackfast.Services;

namespace ec.edu.espe.trackfast.Tests.Entregas;

public class EstadoEntregaValidatorTests
{
    [Theory]
    [InlineData("Asignada", "En progreso", true)]
    [InlineData("Asignada", "Cancelada", true)]
    [InlineData("Asignada", "Completada", false)]
    [InlineData("En progreso", "Retrasada", true)]
    [InlineData("En progreso", "Completada", true)]
    [InlineData("Retrasada", "En progreso", true)]
    [InlineData("Completada", "En progreso", false)]
    [InlineData("Cancelada", "Completada", false)]
    public void ValidaLasTransicionesPermitidas(string actual, string nuevo, bool esperado)
    {
        Assert.Equal(esperado, EstadoEntregaValidator.EsTransicionValida(actual, nuevo));
    }

    [Theory]
    [InlineData("asignada", "Asignada")]
    [InlineData("EN PROGRESO", "En progreso")]
    [InlineData("completada", "Completada")]
    [InlineData("  Retrasada  ", "Retrasada")]
    public void NormalizaElEstadoIgnorandoMayusculasYEspacios(string entrada, string esperado)
    {
        Assert.Equal(esperado, EstadoEntregaValidator.Normalizar(entrada));
    }

    [Fact]
    public void UnEstadoDesconocidoNoSeNormaliza()
    {
        Assert.Null(EstadoEntregaValidator.Normalizar("Perdida"));
    }

    [Theory]
    [InlineData("Asignada", "Pendiente")]
    [InlineData("En progreso", "En distribución")]
    [InlineData("Retrasada", "En distribución")]
    [InlineData("Completada", "Entregado")]
    [InlineData("Cancelada", "Almacenado")]
    public void MapeaElEstadoDeLaEntregaAlEstadoDelPaquete(string estadoEntrega, string esperado)
    {
        Assert.Equal(esperado, EstadoEntregaValidator.MapearEstadoPaquete(estadoEntrega));
    }
}
