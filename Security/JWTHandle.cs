
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ClinicaCitas.Models;
using Microsoft.IdentityModel.Tokens;

namespace ClinicaCitas.Security;

public class JWTHandle : IJWTHandle
{
    private readonly IConfiguration _configuration;

    public JWTHandle(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<string> CreateToken(LoginResult loginResult)
    {
        try
        {
             // 1 Datos que van dentro del token
            var calims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, loginResult.Nombres),
                new Claim(ClaimTypes.Role, loginResult.Rol)
            };

            // 2 obtener llave (key) en appsetings
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JWT:Key"])
            );

            // 3 firmar
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            // 4 crear token
            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: calims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: credentials
            );

            // 5 devolver token como string
            return new JwtSecurityTokenHandler().WriteToken(token);
            
        }catch(Exception ex)
        {
            throw new Exception("Error al crear token", ex);
        }
    }

}