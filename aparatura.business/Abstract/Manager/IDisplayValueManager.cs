namespace aparatura.business.Abstract.Manager;

public interface IDisplayValueManager
{
    Task<PaginationDto<DisplayValue>> GetAdminAll(Pagination model);
    Task<List<DisplayValue>> GetClientAll(DisplayValueType valueType);
    Task<DisplayValue> GetValueType(DisplayValueType valueType);
    Task<DisplayValue> GetById(string id);
    Task<bool>  Create(CreateDisplayValueDto model);
    Task<bool> Update(UpdateDisplayValueDto model);
    Task<bool> SoftDeleted(string id);
    Task<bool> RestoreDeleted(string id);
    Task<bool> Delete(string id);
}