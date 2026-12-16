using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ec.edu.espe.trackfast.Configuration;
using ec.edu.espe.trackfast.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ec.edu.espe.trackfast.Utils.Security;

public interface ITokenJwtGenerator
{
    (string Token, DateTime Expira) Generar(Cuenta cuenta, IEnumerable<string> permisos);
}

public sealed class TokenJwtGenerator(IOptions<JwtOptions> options) : ITokenJwtGenerator
{
    private readonly JwtOptions _options = options.Value;

    public (string Token, DateTime Expira) Generar(Cuenta cuenta, IEnumerable<string> permisos)
    {
        if (string.IsNullOrWhiteSpace(_options.Key) || _options.Key.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key debe tener al menos 32 caracteres y configurarse por entorno.");
        }

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, cuenta.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, cuenta.Usuario),
            new(ClaimTypes.NameIdentifier, cuenta.Id.ToString()),
            new(ClaimTypes.Name, cuenta.Usuario),
            new(ClaimTypes.Role, cuenta.Rol?.Nombre ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };

        claims.AddRange(permisos.Select(permiso => new Claim("permiso", permiso)));
        if (!string.IsNullOrWhiteSpace(cuenta.CodigoEmpleadoRef))
            claims.Add(new Claim("codigoEmpleado", cuenta.CodigoEmpleadoRef));

        var credenciales = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key)),
            SecurityAlgorithms.HmacSha256);

        var expira = DateTime.UtcNow.AddMinutes(_options.AccessTokenMinutes);
        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expira,
            signingCredentials: credenciales);

        return (new JwtSecurityTokenHandler().WriteToken(token), expira);
    }
}
