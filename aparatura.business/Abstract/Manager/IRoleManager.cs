namespace aparatura.business.Abstract.Manager;

public interface IRoleManager
{
   
    Task<PaginationDto<AppRole>> GetAllAsync(Pagination model);
    Task<AppRole> GetByIdAsync(string id);
    Task<bool> Create(CreateRoleDto model);
    Task<bool> Update(UpdateRoleDto model);
    Task<bool> Delete(string id);
}