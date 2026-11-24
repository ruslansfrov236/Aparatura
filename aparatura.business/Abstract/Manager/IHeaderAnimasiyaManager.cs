namespace aparatura.business.Abstract.Manager;

public interface IHeaderAnimasiyaManager
{

    Task<PaginationDto<HeaderAnimasiya>> GetAdminAllAsync(Pagination model);
    Task<HeaderAnimasiya> GetClientAll();
    Task<HeaderAnimasiya> GetByIdAsync(string id);
    Task<bool> CreateAsync(CreateHeaderAnimasiyaDto model);

    Task<bool> UpdateAsync(UpdateHeaderAnimasiyaDto model);
    Task<bool> SoftDeleteAsync(string id);
    Task<bool> RestoreDeleteAsync(string id);
    Task<bool> DeleteAsync(string id);
}