namespace aparatura.business.Abstract.Manager;

public interface IContactManager
{
    Task<PaginationDto<ContactDto>> GetAdminAll(Pagination model);
    Task<ContactDto> GetClientAll();
    Task<ContactDto> GetById(string id);
    Task<bool>  Create(CreateContactDto model);
    Task<bool> Update(UpdateContactDto model);
    Task<bool> SoftDeleted(string id);
    Task<bool> RestoreDeleted(string id);
    Task<bool> Delete(string id);
}