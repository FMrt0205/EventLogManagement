
using EventLogManagement.DataValidator;
using EventLogManagement.DTO;
using EventLogManagement.Models;
using EventLogManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;   
using System.Linq;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;


namespace EventLogManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly NeondbContext _context;
        private readonly IConfiguration _config;
        private readonly CreateUserValidator _createUserValidator;
        private readonly ResetPasswordValidator _resetPasswordValidator;
        private readonly ForgotPasswordValidator _forgotPasswordValidator;
        private readonly UpdateUserValidator _updateUserValidator;

        public AuthController(NeondbContext context, IConfiguration config, CreateUserValidator createUserValidator, ResetPasswordValidator resetPasswordValidator, ForgotPasswordValidator forgotPasswordValidator, UpdateUserValidator updateUserValidator)
        {
            _context = context;
            _config = config;
            _createUserValidator = createUserValidator;
            _resetPasswordValidator = resetPasswordValidator;
            _forgotPasswordValidator = forgotPasswordValidator;
            _updateUserValidator = updateUserValidator;
        }

        [HttpPost("create-user")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            var result = _createUserValidator.Validate(dto);
            if (!result.IsValid)
            {
                return BadRequest(result.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.email);
            if (existingUser != null)
                return BadRequest("Ez az e-mail cím már regisztrálva van.");

            var newUser = new User
            {
                Email = dto.email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.password),
                First_name = dto.first_name,
                Last_name = dto.last_name,
                Phone_number = dto.phone_number,
                Roleid = dto.roleid
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok("Felhasználó létrehozva.");
        }




        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest LoginDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == LoginDto.email);

            if (user == null || (!BCrypt.Net.BCrypt.Verify(LoginDto.password, user.Password)))
                return BadRequest("Hibás e-mail vagy jelszó.");

            var token = CreateToken(user);

            return Ok(new { Token = token });
        }
        private string CreateToken(User user)
        {
            string roleName = user.Roleid == 1 ? "Admin" : "User";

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
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto, [FromServices] EmailService emailService)
        {
            var validation = _forgotPasswordValidator.Validate(dto);
            if (!validation.IsValid)
            {
                return BadRequest(validation.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.email);
            const string genericResponse = "Ha ez az e-mail cím regisztrálva van, elküldtük a visszaállítási útmutatót.";
            if (user == null) return Ok(genericResponse);

            user.PasswordResetToken = Guid.NewGuid().ToString();
            user.ResetTokenExpires = DateTime.UtcNow.AddHours(1);

            await _context.SaveChangesAsync();

            var frontendBaseUrl = (_config["Frontend:BaseUrl"] ?? "http://127.0.0.1:5500").TrimEnd('/');
            var resetLink = $"{frontendBaseUrl}/reset-password.html?token={user.PasswordResetToken}";

            await emailService.SendEmailAsync(
                user.Email,
                "Jelszó visszaállítás",
                $"Kattints ide a jelszavad megváltoztatásához: {resetLink}"
            );

            return Ok(genericResponse);
        }
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var result = _resetPasswordValidator.Validate(dto);
            if (!result.IsValid)
            {
                return BadRequest(result.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.PasswordResetToken == dto.token);
            if (user == null || user.ResetTokenExpires < DateTime.UtcNow)
                return BadRequest("Lejárt vagy hibás token.");

            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.newPassword);
            user.PasswordResetToken = null;
            user.ResetTokenExpires = null;
            await _context.SaveChangesAsync();

            return Ok("Jelszó megváltoztatva.");
        }
        [HttpGet("users")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    userid = u.Userid,
                    email = u.Email,
                    first_name = u.First_name,
                    last_name = u.Last_name,
                    phone_number = u.Phone_number,
                    roleid = u.Roleid
                })
                .ToListAsync();
            return Ok(users);
        }
        [HttpDelete("delete-user/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.EventLogs)
                .Include(u => u.LoginHistories)
                .FirstOrDefaultAsync(u => u.Userid == id);
            if (user == null) return NotFound("Nincs ilyen felhasználó.");

            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId == id.ToString())
                return BadRequest("Saját magadat nem törölheted.");

            if (user.Roleid == 1 && await _context.Users.CountAsync(u => u.Roleid == 1) <= 1)
                return BadRequest("Az utolsó Admin nem törölhető.");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok("Felhasználó törölve.");
        }

        [HttpPut("update-user/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            var validation = _updateUserValidator.Validate(dto);
            if (!validation.IsValid)
            {
                return BadRequest(validation.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound("Nincs ilyen felhasználó.");

            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId == id.ToString() && dto.roleid != user.Roleid)
                return BadRequest("Saját szerepkörödet nem módosíthatod.");

            if (await _context.Users.AnyAsync(u => u.Email == dto.email && u.Userid != id))
                return BadRequest("Ez az e-mail cím már használatban van egy másik felhasználónál.");

            user.First_name = dto.first_name;
            user.Last_name = dto.last_name;
            user.Email = dto.email;
            user.Phone_number = dto.phone_number;
            user.Roleid = dto.roleid;

            if (!string.IsNullOrEmpty(dto.password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(dto.password);
            }

            await _context.SaveChangesAsync();
            return Ok("Felhasználó adatai frissítve.");
        }
    }
    
}
