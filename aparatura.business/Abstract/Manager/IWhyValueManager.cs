namespace aparatura.business.Concrete.Manager;

public interface IWhyValueManager
{
    Task<PaginationDto<WhyValue>> GetAdminAll(Pagination model);
    Task<WhyValue> GetClientAll();
    Task<WhyValue> GetById(string id);
    Task<bool> Create(CreateWhyValueDto model);
    Task<bool> Update(UpdateWhyValueDto model);
    Task<bool> SoftDeleted(string id);
    Task<bool> RestoreDeleted(string id);
    Task<bool> Delete(string id);
}