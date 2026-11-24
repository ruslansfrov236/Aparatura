namespace aparatura.business.Concrete.Manager;

public sealed class DisplayValueManager(IUnitOfWork unitOfWork,IMemoryCache _cache) : IDisplayValueManager
{
    private const string cacheKey = EntityName.HomePage;
    private const string DisplayValueAdminCacheKey = CacheKey.DisplayValueAdminCacheKey;
    private const string DisplayValueUICacheKey = CacheKey.DisplayValueUICacheKey;
    public async Task<PaginationDto<DisplayValue>> GetAdminAll(Pagination model)
        => await unitOfWork.GetReadRepository<DisplayValue>().GetPaginationAll(model);

    public async Task<List<DisplayValue>> GetClientAll(DisplayValueType valueType)
        => await unitOfWork.GetReadRepository<DisplayValue>().GetWhere(a => !a.IsDeleted && a.DisplayValueType==valueType).ToListAsync();

    public async Task<DisplayValue> GetValueType(DisplayValueType valueType)
        => await unitOfWork.GetReadRepository<DisplayValue>()
            .GetSingleAsync(a => !a.IsDeleted && a.DisplayValueType == valueType);

    public async Task<DisplayValue> GetById(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var value = await unitOfWork.GetReadRepository<DisplayValue>().GetByIdAsync(id) ??
                    throw new NotFoundException(ErrorMessages.NotFound(EntityName.DisplayValue));
        return value;
    }

    public async Task<bool> Create(CreateDisplayValueDto model)
    {
        var value = new DisplayValue()
        {
            Title = model.title,
            Value = model.value,
            DisplayValueType = model.ValueType
            
        };

        await unitOfWork.GetWriteRepository<DisplayValue>().AddAsync(value);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }

    public async Task<bool> Update(UpdateDisplayValueDto model)
    {
        var value = await unitOfWork.GetReadRepository<DisplayValue>().GetByIdAsync(model.id) ??
                    throw new NotFoundException(ErrorMessages.NotFound(EntityName.DisplayValue));

        value.Title = model.title;
        value.Value = model.value;
        value.DisplayValueType = model.ValueType;
        unitOfWork.GetWriteRepository<DisplayValue>().Update(value);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }

    public async Task<bool> SoftDeleted(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var value = await unitOfWork.GetReadRepository<DisplayValue>().GetDeleteEntityAsync(id, false) ??
                    throw new NotFoundException(ErrorMessages.NotFound(EntityName.DisplayValue));
        unitOfWork.GetWriteRepository<DisplayValue>().SoftDeleteAsync(value);
        await unitOfWork.SaveChangesAsync();
     
        return true;
        
    }

    public async Task<bool> RestoreDeleted(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var value = await unitOfWork.GetReadRepository<DisplayValue>().GetDeleteEntityAsync(id, true) ??
                    throw new NotFoundException(ErrorMessages.NotFound(EntityName.DisplayValue));
        unitOfWork.GetWriteRepository<DisplayValue>().RestoreDeleteAsync(value);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }

    public async Task<bool> Delete(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var value = await unitOfWork.GetReadRepository<DisplayValue>().GetDeleteEntityAsync(id, true) ??
                    throw new NotFoundException(ErrorMessages.NotFound(EntityName.DisplayValue));
        unitOfWork.GetWriteRepository<DisplayValue>().Delete(value);
        await unitOfWork.SaveChangesAsync();
     
        return true;
    }
}