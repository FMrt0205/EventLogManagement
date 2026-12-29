using EventLogManagement.Enum;
using EventLogManagement.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EventLogManagement.Services
{
    public class JwtTokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly TimeProvider _time;

        public JwtTokenService(IConfiguration config, TimeProvider time)
        {
            _config = config;
            _time = time;
        }

        public string CreateToken(User user)
        {
            string roleName = user.Roleid == (int)UserRole.Admin ? "Admin" : "User";

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Userid.ToString()),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Role, roleName),
                new Claim(ClaimTypes.GivenName, user.First_name),
                new Claim(ClaimTypes.Surname, user.Last_name)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: _time.GetUtcNow().AddDays(1).UtcDateTime,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
