using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace ec.edu.espe.trackfast.Tests;

public static class TestIdentity
{
    public const string Key = "clave-exclusiva-pruebas-trackfast-32-caracteres";

    public static void Autorizar(HttpClient client, string role = "Administrador")
    {
        var jwt = new JwtSecurityToken("trackfast", "trackfast-clients", [new Claim(ClaimTypes.Role, role)],
            expires: DateTime.UtcNow.AddMinutes(5), signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)), SecurityAlgorithms.HmacSha256));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(jwt));
    }
}
