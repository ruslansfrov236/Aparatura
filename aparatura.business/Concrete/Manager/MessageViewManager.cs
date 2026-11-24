namespace aparatura.business.Concrete.Manager;

public class MessageViewManager: IMessageViewManager
{
    public Task<PaginationDto<MessageView>> GetAdminAllAsync(Pagination model)
    {
        throw new NotImplementedException();
    }

    public Task<Message> GetByIdAsync(string id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> AddRead(string messageId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> AddReplied(string messageId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> SoftDeleteAsync(string id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> RestoreDeleteAsync(string id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(string id)
    {
        throw new NotImplementedException();
    }
}