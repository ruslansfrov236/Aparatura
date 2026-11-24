namespace aparatura.business.Concrete.Manager;

public sealed class MessageValueManager(IUnitOfWork unitOfWork):IMessageValueManager
{
    public async Task<PaginationDto<MessageValue>> GetAdminAllAsync(Pagination model)
        => await unitOfWork.GetReadRepository<MessageValue>().GetPaginationAll(model);

    public async Task<MessageValue> GetClientAll()
        => await unitOfWork.GetReadRepository<MessageValue>().GetSingleAsync(a => !a.IsDeleted);

    public async Task<MessageValue> GetByIdAsync(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var values = await unitOfWork.GetReadRepository<MessageValue>().GetByIdAsync(id)
            ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.MessageValue));
        return values;
    }

    public async Task<bool> CreateAsync(CreateMessageValueDto model)
    {
        var value = new MessageValue()
        {
            FullNameTitle = model.FullNameTitle,
            PhoneTitle = model.PhoneTitle,
            EmailTitle = model.EmailTitle,
            MessageTitle = model.MessageTitle
        };
        await unitOfWork.GetWriteRepository<MessageValue>().AddAsync(value);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAsync(UpdateMessageValueDto model)
    {
        if (!Guid.TryParse(model.id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var values = await unitOfWork.GetReadRepository<MessageValue>().GetByIdAsync(model.id)
                     ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.MessageValue));

        values.FullNameTitle = model.FullNameTitle;
        values.PhoneTitle = model.PhoneTitle;
        values.EmailTitle = model.EmailTitle;
        values.MessageTitle = model.MessageTitle;
        
        unitOfWork.GetWriteRepository<MessageValue>().Update(values);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SoftDeleteAsync(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var values = await unitOfWork.GetReadRepository<MessageValue>().GetDeleteEntityAsync(id, false)
                     ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.MessageValue));

        unitOfWork.GetWriteRepository<MessageValue>().SoftDeleteAsync(values);
        await unitOfWork.SaveChangesAsync();
        return true;

    }

    public async Task<bool> RestoreDeleteAsync(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var values = await unitOfWork.GetReadRepository<MessageValue>().GetDeleteEntityAsync(id, true)
                     ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.MessageValue));

        unitOfWork.GetWriteRepository<MessageValue>().RestoreDeleteAsync(values);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var values = await unitOfWork.GetReadRepository<MessageValue>().GetDeleteEntityAsync(id, true)
                     ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.MessageValue));

        unitOfWork.GetWriteRepository<MessageValue>().Delete(values);
        await unitOfWork.SaveChangesAsync();
        return true;
    }
}