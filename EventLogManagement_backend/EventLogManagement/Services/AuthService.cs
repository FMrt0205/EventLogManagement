using EventLogManagement.Repositories;

namespace EventLogManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _hasher;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _config;
        private readonly TimeProvider _time;

        public AuthService(IUserRepository users,
                           IPasswordHasher hasher,
                           ITokenService tokenService,
                           IEmailService emailService,
                           IConfiguration config,
                           TimeProvider time)
        {
            _users = users;
            _hasher = hasher;
            _tokenService = tokenService;
            _emailService = emailService;
            _config = config;
            _time = time;
        }

        public async Task<ServiceResult<string>> LoginAsync(string email, string password)
        {
            var user = await _users.GetByEmailAsync(email);

            if (user == null || !_hasher.Verify(password, user.Password))
                return ServiceResult<string>.BadRequest("Hibás e-mail vagy jelszó.");

            return ServiceResult<string>.Ok(_tokenService.CreateToken(user));
        }

        public async Task ForgotPasswordAsync(string email)
        {
            var user = await _users.GetByEmailAsync(email);
            if (user == null) return;

            user.PasswordResetToken = Guid.NewGuid().ToString();
            user.ResetTokenExpires = _time.GetUtcNow().UtcDateTime.AddHours(1);
            await _users.SaveChangesAsync();

            var frontendBaseUrl = (_config["Frontend:BaseUrl"] ?? "http://127.0.0.1:5500").TrimEnd('/');
            var resetLink = $"{frontendBaseUrl}/reset-password.html?token={user.PasswordResetToken}";

            await _emailService.SendEmailAsync(
                user.Email,
                "Jelszó visszaállítás",
                $"Kattints ide a jelszavad megváltoztatásához: {resetLink}"
            );
        }

        public async Task<ServiceResult> ResetPasswordAsync(string token, string newPassword)
        {
            var user = await _users.GetByResetTokenAsync(token);
            if (user == null || user.ResetTokenExpires < _time.GetUtcNow().UtcDateTime)
                return ServiceResult.BadRequest("Lejárt vagy hibás token.");

            user.Password = _hasher.Hash(newPassword);
            user.PasswordResetToken = null;
            user.ResetTokenExpires = null;
            await _users.SaveChangesAsync();

            return ServiceResult.Ok();
        }
    }
}
