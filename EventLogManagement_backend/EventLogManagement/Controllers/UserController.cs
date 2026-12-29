using EventLogManagement.DataValidator;
using EventLogManagement.DTO;
using EventLogManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventLogManagement.Controllers
{
    [Route("api/Auth")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserController : ApiControllerBase
    {
        private readonly IUserService _userService;
        private readonly CreateUserValidator _createUserValidator;
        private readonly UpdateUserValidator _updateUserValidator;

        public UserController(IUserService userService,
                              CreateUserValidator createUserValidator,
                              UpdateUserValidator updateUserValidator)
        {
            _userService = userService;
            _createUserValidator = createUserValidator;
            _updateUserValidator = updateUserValidator;
        }

        [HttpPost("create-user")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            var validation = await _createUserValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));

            var result = await _userService.CreateAsync(dto);

            return result.IsSuccess
                ? Ok("Felhasználó létrehozva.")
                : ToActionResult(result);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            return Ok(await _userService.GetAllAsync());
        }

        [HttpPut("update-user/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            var validation = await _updateUserValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));

            var result = await _userService.UpdateAsync(id, dto, CurrentUserId);

            return result.IsSuccess
                ? Ok("Felhasználó adatai frissítve.")
                : ToActionResult(result);
        }

        [HttpDelete("delete-user/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteAsync(id, CurrentUserId);

            return result.IsSuccess
                ? Ok("Felhasználó törölve.")
                : ToActionResult(result);
        }
    }
}
