using EventLogManagement.DTO;

namespace EventLogManagement.Services
{
    public interface IUserService
    {
        Task<ServiceResult> CreateAsync(CreateUserDto dto);
        Task<List<UserListDto>> GetAllAsync();
        Task<ServiceResult> UpdateAsync(int id, UpdateUserDto dto, int currentUserId);
        Task<ServiceResult> DeleteAsync(int id, int currentUserId);
    }
}
