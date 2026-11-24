namespace aparatura.business.Abstract.Manager;

public interface IWhyChooseManager
{
    Task<PaginationDto<WhyChoose>> GetAdminAll(Pagination model);
    Task<WhyChoose> GetClientAll();
    Task<WhyChoose> GetById(string id);
    Task<bool> Create(CreateWhyChooseDto model);
    Task<bool> Update(UpdateWhyChooseDto model);
    Task<bool> SoftDeleted(string id);
    Task<bool> RestoreDeleted(string id);
    Task<bool> Delete(string id);
}