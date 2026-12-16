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
        // Arrange: estados definidos por la historia de usuario.
        var estadoActual = actual;
        // Act
        var resultado = EstadoEntregaValidator.EsTransicionValida(estadoActual, nuevo);
        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Theory]
    [InlineData("asignada", "Asignada")]
    [InlineData("EN PROGRESO", "En progreso")]
    [InlineData("completada", "Completada")]
    [InlineData("  Retrasada  ", "Retrasada")]
    public void NormalizaElEstadoIgnorandoMayusculasYEspacios(string entrada, string esperado)
    {
        // Arrange
        var estado = entrada;
        // Act
        var resultado = EstadoEntregaValidator.Normalizar(estado);
        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void UnEstadoDesconocidoNoSeNormaliza()
    {
        // Arrange
        const string estado = "Perdida";
        // Act
        var resultado = EstadoEntregaValidator.Normalizar(estado);
        // Assert
        Assert.Null(resultado);
    }

    [Theory]
    [InlineData("Asignada", "Pendiente")]
    [InlineData("En progreso", "En distribución")]
    [InlineData("Retrasada", "En distribución")]
    [InlineData("Completada", "Entregado")]
    [InlineData("Cancelada", "Almacenado")]
    public void MapeaElEstadoDeLaEntregaAlEstadoDelPaquete(string estadoEntrega, string esperado)
    {
        // Arrange
        var estado = estadoEntrega;
        // Act
        var resultado = EstadoEntregaValidator.MapearEstadoPaquete(estado);
        // Assert
        Assert.Equal(esperado, resultado);
    }
}
