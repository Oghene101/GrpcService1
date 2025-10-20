using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace Auth;

public class JwtHelper
{
    public static readonly JwtSecurityTokenHandler JwtHandler = new();
    
    public static readonly SymmetricSecurityKey SecurityKey =
        new(Convert.FromBase64String("fck3SHmg2ajepycuWbauHaHIAwe+C/5HLqAS9bXautw="));

    public static string GenerateJwtToken(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException("Name is not specified.");
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, name),
            new(ClaimTypes.Role, "Admin")
        };

        var credentials =
            new SigningCredentials(SecurityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken("MyCoolServer", "MyCoolClients", claims, expires: DateTime.Now.AddMinutes(1),
            signingCredentials: credentials);

        return JwtHandler.WriteToken(token);
    }
}