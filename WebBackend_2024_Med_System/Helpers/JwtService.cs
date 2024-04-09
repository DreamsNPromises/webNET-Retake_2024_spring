using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebBackend_2024_Med_System.Models.Doctor;

namespace WebBackend_2024_Med_System.Helpers
{
    public class JwtService
    {
/*        private readonly IOptions<AuthOptions> _authOptions;

        public JwtService(IOptions<AuthOptions> authOptions)
        {
            _authOptions = authOptions;
        }*/

        public string GenerateToken(LoginCredentialsModel UserLoginModel)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, UserLoginModel.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, UserLoginModel.Email)
            };

            var credentials = new SigningCredentials(AuthOptions.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: AuthOptions.ISSUER,
                audience: AuthOptions.AUDIENCE,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(AuthOptions.LIFETIME),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        
        
    }
}
