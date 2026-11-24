namespace aparatura.business.Concrete.Manager;

public interface IMessageManager
{
    Task<PaginationDto<MessageDto>> GetAdminAllAsync(Pagination model);
    Task<MessageDto> GetEntityByIdAsync(string id);
    Task<bool> CreateAsync(CreateMessageDto model);
    
    Task<bool> DeleteAsync(string id);
}