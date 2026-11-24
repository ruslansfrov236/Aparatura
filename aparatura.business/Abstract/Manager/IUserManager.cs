using aparatura.entity.Dto.User;

namespace aparatura.business.Abstract.Manager;

public interface IUserManager
{
    Task<string> GetUserRoleAsync(string userId);
    Task<AppUser> UserDashboard();
    Task<bool> UpdateRefreshToken(UpdateRefreshTokenDto model);
    Task UpdateUserPassword(ChangePasswordDto model);
    Task ChangeEmailAsync(ChangeEmailDto model);
    Task<PaginationDto<UserDto>> GetAllUsersAsync(Pagination model);
    int TotalUsersCount { get; }
    Task AssignRoleToUserAsync(AssignRoleDto model);
    Task<string[]> GetRoleToUserAsync(string userIdOrName);
    Task<bool> AssignRoleDeleteUser(string userId);
    Task<bool> DeleteUser(string userId);
}