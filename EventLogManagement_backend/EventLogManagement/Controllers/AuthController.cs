using EventLogManagement.DataValidator;
using EventLogManagement.DTO;
using EventLogManagement.Services;
using Microsoft.AspNetCore.Mvc;
using EventLogManagement.Models;

namespace EventLogManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ApiControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ResetPasswordValidator _resetPasswordValidator;
        private readonly ForgotPasswordValidator _forgotPasswordValidator;

        public AuthController(IAuthService authService,
                              ResetPasswordValidator resetPasswordValidator,
                              ForgotPasswordValidator forgotPasswordValidator)
        {
            _authService = authService;
            _resetPasswordValidator = resetPasswordValidator;
            _forgotPasswordValidator = forgotPasswordValidator;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest LoginDto)
        {
            var result = await _authService.LoginAsync(LoginDto.email, LoginDto.password);

            return result.IsSuccess
                ? Ok(new { Token = result.Data })
                : ToActionResult((ServiceResult)result);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var validation = await _forgotPasswordValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));

            await _authService.ForgotPasswordAsync(dto.email);

            return Ok("Ha ez az e-mail cím regisztrálva van, elküldtük a visszaállítási útmutatót.");
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var validation = await _resetPasswordValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));

            var result = await _authService.ResetPasswordAsync(dto.token, dto.newPassword);

            return result.IsSuccess
                ? Ok("Jelszó megváltoztatva.")
                : ToActionResult(result);
        }
    }
}
