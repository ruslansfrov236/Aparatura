namespace aparatura.business.Concrete.Manager;

public sealed class HeaderAnimasiyaManager(IUnitOfWork unitOfWork, IMemoryCache _cache):IHeaderAnimasiyaManager
{
    private const string cacheKey = EntityName.HomePage;
    public async Task<PaginationDto<HeaderAnimasiya>> GetAdminAllAsync(Pagination model)
        => await unitOfWork.GetReadRepository<HeaderAnimasiya>().GetPaginationAll(model);

    public async Task<HeaderAnimasiya> GetClientAll()
        => await unitOfWork.GetReadRepository<HeaderAnimasiya>().GetSingleAsync(a => !a.IsDeleted);

    public async Task<HeaderAnimasiya> GetByIdAsync(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

        var result = await unitOfWork.GetReadRepository<HeaderAnimasiya>().GetByIdAsync(id)
                     ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.HeaderAnimasiya));
        return result;
    }

    public async Task<bool> CreateAsync(CreateHeaderAnimasiyaDto model)
    {
        var hm = new HeaderAnimasiya()
        {
            Title = model.title,
            Content = model.content
        };

       await unitOfWork.GetWriteRepository<HeaderAnimasiya>().AddAsync(hm);
       await unitOfWork.SaveChangesAsync();
    
       return true;

    }

    public async Task<bool> UpdateAsync(UpdateHeaderAnimasiyaDto model)
    {
        
     
        var result = await unitOfWork.GetReadRepository<HeaderAnimasiya>().GetByIdAsync(model.id)
                     ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.HeaderAnimasiya));

        result.Title = model.title;
        result.Content = model.content;
        unitOfWork.GetWriteRepository<HeaderAnimasiya>().Update(result);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }

    public async Task<bool> SoftDeleteAsync(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

        var result = await unitOfWork.GetReadRepository<HeaderAnimasiya>().GetDeleteEntityAsync(id, false)
                     ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.HeaderAnimasiya));
        unitOfWork.GetWriteRepository<HeaderAnimasiya>().SoftDeleteAsync(result);
        await unitOfWork.SaveChangesAsync();
     
        return true;

    }

    public async Task<bool> RestoreDeleteAsync(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

        var result = await unitOfWork.GetReadRepository<HeaderAnimasiya>().GetDeleteEntityAsync(id, true)
                     ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.HeaderAnimasiya));
        unitOfWork.GetWriteRepository<HeaderAnimasiya>().RestoreDeleteAsync(result);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

        var result = await unitOfWork.GetReadRepository<HeaderAnimasiya>().GetDeleteEntityAsync(id, true)
                     ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.HeaderAnimasiya));
        unitOfWork.GetWriteRepository<HeaderAnimasiya>().Delete(result);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }
}