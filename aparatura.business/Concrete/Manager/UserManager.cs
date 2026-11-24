

namespace aparatura.business.Concrete.Manager;

public sealed class UserManager(UserManager<AppUser>  userManager ,IHttpContextAccessor contextAccessor ):IUserManager
{
    public async Task<string> GetUserRoleAsync(string userId)
    {
        AppUser? user = await userManager.FindByIdAsync(userId) ??   
                        throw new UnauthorizedException(ErrorMessages.UserNotFound(EntityName.User));

        var roles = await userManager.GetRolesAsync(user) ??
                    throw new NotFoundException(ErrorMessages.UserNotFound(EntityName.Role));
        ;
        return roles.ToString();
    }

    public async Task<AppUser> UserDashboard()
    {
        var username = contextAccessor?.HttpContext?.User?.Identity?.Name 
            ?? throw new UnauthorizedException(ErrorMessages.UnauthorizedAccess);
        AppUser user = await userManager.FindByNameAsync(username) ??
                       throw new UnauthorizedException(ErrorMessages.UserNotFound(username));

        return user;
    } 
        

    public async Task<bool> UpdateRefreshToken(UpdateRefreshTokenDto model)
    {
        model.user.RefreshToken = model.refreshToken;
        model.user.RefreshExpiredAt = DateTime.UtcNow.ToUniversalTime().AddDays(model.addOnAccessTokenDate);

        var result = await userManager.UpdateAsync(model.user);

        return result.Succeeded;
    }

    public async Task UpdateUserPassword(ChangePasswordDto model)
    {
        var username = contextAccessor?.HttpContext?.User?.Identity?.Name 
                       ?? throw new UnauthorizedException(ErrorMessages.UnauthorizedAccess);
        AppUser user = await userManager.FindByNameAsync(username) ??
                       throw new UnauthorizedException(ErrorMessages.UserNotFound(username));

        await userManager.ChangePasswordAsync(user, model.currentPassword, model.newPassword);
        
    }

    public async Task ChangeEmailAsync(ChangeEmailDto model)
    {
        var username = contextAccessor?.HttpContext?.User?.Identity?.Name 
                       ?? throw new UnauthorizedException(ErrorMessages.UnauthorizedAccess);
        AppUser user = await userManager.FindByNameAsync(username) ??
                       throw new UnauthorizedException(ErrorMessages.UserNotFound(username));

        var token = await userManager.GenerateChangeEmailTokenAsync(user, model.newEmail);
        await userManager.ChangeEmailAsync(user, model.newEmail , token);

    }

    public async Task<PaginationDto<UserDto>> GetAllUsersAsync(Pagination model)
    {

        var result = new List<UserDto>();

        var users = await userManager.Users.Skip((model.page - 1) * model.size)
            .Take(model.size)
            .ToListAsync();
        var totalPages = (int)Math.Ceiling((double)TotalUsersCount / model.size);
        foreach (var user in users)
        {
        var role = await userManager.GetRolesAsync(user);
            result.Add(new UserDto()
            {
                roles = role.ToString(),
                user = user
            });
        }
     
        return new PaginationDto<UserDto>
        {
            Items = result,
            CurrentPage = model.page,
            PageSize = model.size,
            TotalCount = TotalUsersCount,
            TotalPages = totalPages
        };
    }

    public int TotalUsersCount => userManager.Users.Count();
    public async Task AssignRoleToUserAsync(AssignRoleDto model)
    {
        AppUser? user = await userManager.FindByIdAsync(model.userId)   ?? throw new UnauthorizedAccessException(ErrorMessages.UserNotFound((EntityName.User)));

        var roles = await userManager.GetRolesAsync(user) ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Role));
        var result = await userManager.RemoveFromRolesAsync(user, roles);
        if (result.Succeeded)
            await userManager.AddToRolesAsync(user, model.Roles);

    }

    public async Task<string[]> GetRoleToUserAsync(string userIdOrName)
    {
        AppUser? user = await userManager.FindByIdAsync(userIdOrName) 
                        ?? throw new UnauthorizedAccessException(ErrorMessages.UserNotFound((userIdOrName)));

        var roles = await userManager.GetRolesAsync(user) ?? throw new NotFoundException("Role tapilmadi");

        return roles.ToArray();
    }

    public async Task<bool> AssignRoleDeleteUser(string userId)
    {
        AppUser? user = await userManager.FindByIdAsync(userId) 
                        ?? throw new UnauthorizedAccessException(ErrorMessages.UserNotFound((EntityName.User)));

        var roles = await userManager.GetRolesAsync(user) ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Role));
        var result = await userManager.RemoveFromRolesAsync(user, roles);

        return result.Succeeded;
    }

    public async Task<bool> DeleteUser(string userId)
    {
        AppUser? user = await userManager.FindByIdAsync(userId) 
                        ?? throw new UnauthorizedAccessException(ErrorMessages.UserNotFound((EntityName.User)));

     var result=   await userManager.DeleteAsync(user);
     return result.Succeeded;
    }
}