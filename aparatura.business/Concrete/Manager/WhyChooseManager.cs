namespace aparatura.business.Concrete.Manager;

public sealed class WhyChooseManager(IUnitOfWork unitOfWork, IMemoryCache _cache) : IWhyChooseManager
{
    private const string cacheKey = EntityName.HomePage;

    public async Task<PaginationDto<WhyChoose>> GetAdminAll(Pagination model)
        => await unitOfWork.GetReadRepository<WhyChoose>().GetPaginationAll(model);

    public async Task<WhyChoose> GetClientAll()
        => await unitOfWork.GetReadRepository<WhyChoose>().GetSingleAsync(a => !a.IsDeleted);

    public async Task<WhyChoose> GetById(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var result = await unitOfWork.GetReadRepository<WhyChoose>().GetByIdAsync(id) ??
                     throw new NotFoundException(ErrorMessages.NotFound(EntityName.WhyChoose));

        return result;
    }

    public async Task<bool> Create(CreateWhyChooseDto model)
    {
        var wh = new WhyChoose()
        {
            Title = model.title,
            Content = model.content,
            Description = model.desc,
            Voice = model.voice
        };

        await unitOfWork.GetWriteRepository<WhyChoose>().AddAsync(wh);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }

    public async Task<bool> Update(UpdateWhyChooseDto model)
    {
        var result = await unitOfWork.GetReadRepository<WhyChoose>().GetByIdAsync(model.id) ??
                     throw new NotFoundException(ErrorMessages.NotFound(EntityName.WhyChoose));
        result.Title = model.title;
        result.Content = model.content;
        result.Description = model.desc;
        result.Voice = model.voice;
        unitOfWork.GetWriteRepository<WhyChoose>().Update(result);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }

    public async Task<bool> SoftDeleted(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var result = await unitOfWork.GetReadRepository<WhyChoose>().GetDeleteEntityAsync(id, false) ??
                     throw new NotFoundException(ErrorMessages.NotFound(EntityName.WhyChoose));
        unitOfWork.GetWriteRepository<WhyChoose>().SoftDeleteAsync(result);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }

    public async Task<bool> RestoreDeleted(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var result = await unitOfWork.GetReadRepository<WhyChoose>().GetDeleteEntityAsync(id, true) ??
                     throw new NotFoundException(ErrorMessages.NotFound(EntityName.WhyChoose));
        unitOfWork.GetWriteRepository<WhyChoose>().RestoreDeleteAsync(result);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }

    public async Task<bool> Delete(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var result = await unitOfWork.GetReadRepository<WhyChoose>().GetDeleteEntityAsync(id, true) ??
                     throw new NotFoundException(ErrorMessages.NotFound(EntityName.WhyChoose));
        unitOfWork.GetWriteRepository<WhyChoose>().Delete(result);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }
}