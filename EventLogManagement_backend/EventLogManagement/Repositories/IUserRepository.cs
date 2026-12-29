using EventLogManagement.DTO;
using EventLogManagement.Models;

namespace EventLogManagement.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByIdWithRelationsAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByResetTokenAsync(string token);
        Task<bool> EmailExistsAsync(string email, int? exceptUserId = null);
        Task<int> CountByRoleAsync(int roleId);
        Task<List<UserListDto>> GetAllSummariesAsync();
        void Add(User user);
        void Remove(User user);
        Task SaveChangesAsync();
    }
}
