using EventLogManagement.Models;

namespace EventLogManagement.Services
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
