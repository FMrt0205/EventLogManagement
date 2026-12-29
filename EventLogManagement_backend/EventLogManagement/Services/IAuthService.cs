namespace EventLogManagement.Services
{
    public interface IAuthService
    {
        Task<ServiceResult<string>> LoginAsync(string email, string password);

        Task ForgotPasswordAsync(string email);

        Task<ServiceResult> ResetPasswordAsync(string token, string newPassword);
    }
}
