using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AssignmentManagment.DTO;
using Microsoft.IdentityModel.Tokens;

namespace AssignmentManagment.Services;

public class TokenService
{
    private readonly string _secret;
    private readonly int _expiryMinutes;

    public TokenService(IConfiguration configuration)
    {
        _secret = configuration["JWT_SECRET"] ?? Environment.GetEnvironmentVariable("JWT_SECRET") ?? "change_this_secret";
        _expiryMinutes = int.TryParse(configuration["JWT_EXP_MINUTES"], out var m) ? m : 60;
    }

    public string GenerateToken(UserDTO user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        // Ensure we have a 256-bit key for HMAC-SHA256. Derive via SHA-256 to guarantee length.
        var secretBytes = Encoding.UTF8.GetBytes(_secret ?? string.Empty);
        byte[] keyBytes;
        using (var sha = System.Security.Cryptography.SHA256.Create())
        {
            keyBytes = sha.ComputeHash(secretBytes);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email)
        };

        if (!string.IsNullOrEmpty(user.UserTypeName))
            claims.Add(new Claim(ClaimTypes.Role, user.UserTypeName));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_expiryMinutes),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
