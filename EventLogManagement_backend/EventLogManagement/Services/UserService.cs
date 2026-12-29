using EventLogManagement.DTO;
using EventLogManagement.Enum;
using EventLogManagement.Models;
using EventLogManagement.Repositories;

namespace EventLogManagement.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _hasher;

        public UserService(IUserRepository users, IPasswordHasher hasher)
        {
            _users = users;
            _hasher = hasher;
        }

        public async Task<ServiceResult> CreateAsync(CreateUserDto dto)
        {
            if (await _users.EmailExistsAsync(dto.email))
                return ServiceResult.BadRequest("Ez az e-mail cím már regisztrálva van.");

            var newUser = new User
            {
                Email = dto.email,
                Password = _hasher.Hash(dto.password),
                First_name = dto.first_name,
                Last_name = dto.last_name,
                Phone_number = dto.phone_number,
                Roleid = dto.roleid
            };

            _users.Add(newUser);
            await _users.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        public Task<List<UserListDto>> GetAllAsync()
        {
            return _users.GetAllSummariesAsync();
        }

        public async Task<ServiceResult> UpdateAsync(int id, UpdateUserDto dto, int currentUserId)
        {
            var user = await _users.GetByIdAsync(id);
            if (user == null) return ServiceResult.NotFound("Nincs ilyen felhasználó.");

            if (currentUserId == id && dto.roleid != user.Roleid)
                return ServiceResult.BadRequest("Saját szerepkörödet nem módosíthatod.");

            if (await _users.EmailExistsAsync(dto.email, exceptUserId: id))
                return ServiceResult.BadRequest("Ez az e-mail cím már használatban van egy másik felhasználónál.");

            user.First_name = dto.first_name;
            user.Last_name = dto.last_name;
            user.Email = dto.email;
            user.Phone_number = dto.phone_number;
            user.Roleid = dto.roleid;

            if (!string.IsNullOrEmpty(dto.password))
                user.Password = _hasher.Hash(dto.password);

            await _users.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> DeleteAsync(int id, int currentUserId)
        {
            var user = await _users.GetByIdWithRelationsAsync(id);
            if (user == null) return ServiceResult.NotFound("Nincs ilyen felhasználó.");

            if (currentUserId == id)
                return ServiceResult.BadRequest("Saját magadat nem törölheted.");

            var adminId = (int)UserRole.Admin;
            if (user.Roleid == adminId && await _users.CountByRoleAsync(adminId) <= 1)
                return ServiceResult.BadRequest("Az utolsó Admin nem törölhető.");

            _users.Remove(user);
            await _users.SaveChangesAsync();
            return ServiceResult.Ok();
        }
    }
}
