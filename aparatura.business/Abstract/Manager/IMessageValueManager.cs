namespace aparatura.business.Concrete.Manager;

public interface IMessageValueManager
{
    Task<PaginationDto<MessageValue>> GetAdminAllAsync(Pagination model);
    Task<MessageValue> GetClientAll();
    Task<MessageValue> GetByIdAsync(string id);
    Task<bool> CreateAsync(CreateMessageValueDto model);


    Task<bool> UpdateAsync(UpdateMessageValueDto model);
    Task<bool> SoftDeleteAsync(string id);
    Task<bool> RestoreDeleteAsync(string id);
    Task<bool> DeleteAsync(string id);
}