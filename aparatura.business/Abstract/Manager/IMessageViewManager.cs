namespace aparatura.business.Concrete.Manager;

public interface IMessageViewManager
{
    Task<PaginationDto<MessageView>> GetAdminAllAsync(Pagination model);
    Task<Message> GetByIdAsync(string id);
    Task<bool> AddRead(string messageId);
    Task<bool> AddReplied (string messageId);
    
    Task<bool> SoftDeleteAsync(string id);
    Task<bool> RestoreDeleteAsync(string id);
    Task<bool> DeleteAsync(string id);
}