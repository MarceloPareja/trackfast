using System.IdentityModel.Tokens.Jwt;
using ec.edu.espe.trackfast.Configuration;
using ec.edu.espe.trackfast.Models;
using ec.edu.espe.trackfast.Utils.Security;
using Microsoft.Extensions.Options;

namespace ec.edu.espe.trackfast.Tests.Autenticacion;

public sealed class TokenJwtGeneratorTests
{
    [Fact]
    public void TokenVinculaRepartidorConSuCodigoDeEmpleadoSinExponerLaClave()
    {
        // Arrange
        var generator = new TokenJwtGenerator(Options.Create(new JwtOptions { Key = "clave-exclusiva-de-pruebas-para-token-32" }));
        var cuenta = new Cuenta { Id = Guid.NewGuid(), Usuario = "repartidor", CodigoEmpleadoRef = "EMP-001", HashClave = "hash-privado", Rol = new Rol { Nombre = "Repartidor" } };
        // Act
        var resultado = generator.Generar(cuenta, ["entregas.operar"]);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(resultado.Token);
        // Assert
        Assert.Contains(jwt.Claims, claim => claim.Type == "codigoEmpleado" && claim.Value == "EMP-001");
        Assert.DoesNotContain(jwt.Claims, claim => claim.Value == "hash-privado");
    }
}
