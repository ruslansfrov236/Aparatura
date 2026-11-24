
namespace aparatura.business.Abstract.Manager;

public interface IServicesManager
{
    Task<PaginationDto<Services>> GetAdminAll(Pagination model);
    Task<List<Services>> GetClientAll();
    Task<Services> GetById(string id);
    Task<bool> Create(CreateServicesDto model);
    Task<bool> Update(UpdateServicesDto model);
    Task<bool> SoftDeleted(string id);
    Task<bool> RestoreDeleted(string id);
    Task<bool> Delete(string id);
}