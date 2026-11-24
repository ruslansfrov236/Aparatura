namespace aparatura.business.Concrete.Manager;

public sealed class ServicesManager(IUnitOfWork unitOfWork, IMemoryCache _cache):IServicesManager
{
    private const string cacheKey = EntityName.HomePage;
    public async Task<PaginationDto<Services>> GetAdminAll(Pagination model)
        => await unitOfWork.GetReadRepository<Services>().GetPaginationAll(model);

    public async  Task<List<Services>> GetClientAll()
        => await unitOfWork.GetReadRepository<Services>().GetWhere(a => !a.IsDeleted).ToListAsync();

    public async Task<Services> GetById(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var result = await unitOfWork.GetReadRepository<Services>().GetByIdAsync(id)
                     ?? throw new NotFoundException((ErrorMessages.NotFound(EntityName.Services)));
        return result;
    }

    public async Task<bool> Create(CreateServicesDto model)
    {
        var services = new Services()
        {
            IconUrl = model.iconUrl,
            Title = model.title,
            Description = model.description
        };
        await unitOfWork.GetWriteRepository<Services>().AddAsync(services);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }

    public async Task<bool> Update(UpdateServicesDto model)
    {
        var result = await unitOfWork.GetReadRepository<Services>().GetByIdAsync(model.id)
                     ?? throw new NotFoundException((ErrorMessages.NotFound(EntityName.Services)));

        result.IconUrl = model.iconUrl;
        result.Title = model.title;
        result.Description = model.description;
        unitOfWork.GetWriteRepository<Services>().Update(result);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }

    public async Task<bool> SoftDeleted(string id)
    {
        
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var result = await unitOfWork.GetReadRepository<Services>().GetDeleteEntityAsync(id, false)
                     ?? throw new NotFoundException((ErrorMessages.NotFound(EntityName.Services)));
        
        unitOfWork.GetWriteRepository<Services>().SoftDeleteAsync(result);
        await unitOfWork.SaveChangesAsync();
     
        return true;

    }

    public async Task<bool> RestoreDeleted(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var result = await unitOfWork.GetReadRepository<Services>().GetDeleteEntityAsync(id, true)
                     ?? throw new NotFoundException((ErrorMessages.NotFound(EntityName.Services)));
        
        unitOfWork.GetWriteRepository<Services>().RestoreDeleteAsync(result);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }

    public async Task<bool> Delete(string id)
    {
       
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var result = await unitOfWork.GetReadRepository<Services>().GetDeleteEntityAsync(id, true)
                     ?? throw new NotFoundException((ErrorMessages.NotFound(EntityName.Services)));
        
        unitOfWork.GetWriteRepository<Services>().Delete(result);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }
}