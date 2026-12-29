using EventLogManagement.DTO;
using EventLogManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EventLogManagement.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly NeondbContext _context;

        public UserRepository(NeondbContext context)
        {
            _context = context;
        }

        public Task<User?> GetByIdAsync(int id)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.Userid == id);
        }

        public Task<User?> GetByIdWithRelationsAsync(int id)
        {
            return _context.Users
                .Include(u => u.EventLogs)
                .Include(u => u.LoginHistories)
                .FirstOrDefaultAsync(u => u.Userid == id);
        }

        public Task<User?> GetByEmailAsync(string email)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public Task<User?> GetByResetTokenAsync(string token)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.PasswordResetToken == token);
        }

        public Task<bool> EmailExistsAsync(string email, int? exceptUserId = null)
        {
            return exceptUserId is null
                ? _context.Users.AnyAsync(u => u.Email == email)
                : _context.Users.AnyAsync(u => u.Email == email && u.Userid != exceptUserId);
        }

        public Task<int> CountByRoleAsync(int roleId)
        {
            return _context.Users.CountAsync(u => u.Roleid == roleId);
        }

        public Task<List<UserListDto>> GetAllSummariesAsync()
        {
            return _context.Users
                .Select(u => new UserListDto
                {
                    Userid = u.Userid,
                    Email = u.Email,
                    First_name = u.First_name,
                    Last_name = u.Last_name,
                    Phone_number = u.Phone_number,
                    Roleid = u.Roleid
                })
                .ToListAsync();
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }

        public void Remove(User user)
        {
            _context.Users.Remove(user);
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}
