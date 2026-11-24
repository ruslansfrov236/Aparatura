namespace aparatura.business.Concrete.Manager;

public class MessageManager(IUnitOfWork unitOfWork):IMessageManager
{
    public async Task<PaginationDto<MessageDto>> GetAdminAllAsync(Pagination model)
    {
        var query = unitOfWork
            .GetReadRepository<Message>()
            .GetAll();
        var count = await query.CountAsync();

        var items = await query
            .Include(a => a.MessageViews)
            .Select(a=> new MessageDto(a.Id, a.FullName,a.Phone, a.Email, a.Value , a.MessageViews.FirstOrDefault(a=>a.MessageId==a.Id).IsRead,a.MessageViews.FirstOrDefault(a=>a.MessageId==a.Id).ReadAt, a.MessageViews.FirstOrDefault(a=>a.MessageId==a.Id).IsReplied, a.MessageViews.FirstOrDefault(a=>a.MessageId==a.Id).RepliedAt ))
            .Skip((model.page - 1) * model.size)
            .Take(model.size)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling((double)count / model.size);

        return new PaginationDto<MessageDto>
        {
            Items = items,
            CurrentPage = model.page,
            PageSize = model.size,
            TotalCount = count,
            TotalPages = totalPages
        };
    }

    public async Task<MessageDto> GetEntityByIdAsync(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

        var message = await unitOfWork.GetReadRepository<Message>().GetByIdAsync(id) ??
                      throw new NotFoundException(EntityName.Message);
        var view = await unitOfWork.GetReadRepository<MessageView>().GetSingleAsync(a=>a.MessageId==message.Id)
            ??  throw new NotFoundException(EntityName.MessageView);

        return new MessageDto(message.Id, message.FullName, message.Phone, message.Email, message.Value, view.IsRead,
            view.ReadAt, view.IsReplied, view.RepliedAt);
    }

    public async Task<bool> CreateAsync(CreateMessageDto model)
    {
        var message = new Message()
        {
            FullName = model.FullName,
            Email = model.Email,
            Phone = model.Phone,
            Value = model.Value
        };


        await unitOfWork.GetWriteRepository<Message>().AddAsync(message);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public Task<bool> DeleteAsync(string id)
    {
        throw new NotImplementedException();
    }
}