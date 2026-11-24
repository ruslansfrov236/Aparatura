using System.Runtime.InteropServices;

namespace aparatura.business.Concrete.Manager;

public sealed class WhyValueManager(IUnitOfWork unitOfWork):IWhyValueManager
{
    public async Task<PaginationDto<WhyValue>> GetAdminAll(Pagination model)
        => await unitOfWork.GetReadRepository<WhyValue>().GetPaginationAll(model);

    public async Task<WhyValue> GetClientAll()
        => await unitOfWork.GetReadRepository<WhyValue>().GetSingleAsync(a => !a.IsDeleted);

    public async Task<WhyValue> GetById(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var value = await unitOfWork.GetReadRepository<WhyValue>().GetByIdAsync(id) 
                    ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.WhyValue));

        return value;
    }

    public async Task<bool> Create(CreateWhyValueDto model)
    {
        await unitOfWork.BeginTransactionAsync();
        try
        {

            var value = new WhyValue()
            {
                Name = model.name,
                Value = model.value
            
            };

            await unitOfWork.GetWriteRepository<WhyValue>().AddAsync(value);
            var brands = model.BrandId.Where(a=>!string.IsNullOrWhiteSpace(a.ToString())).Select(a => new WhyValueBrand()
            {
                Id=Guid.NewGuid(),
                WhyValueId = value.Id,
                BrandId = a
                
            }).ToList();

            await unitOfWork.GetWriteRepository<WhyValueBrand>().AddRangeAsync(brands);
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitTransactionAsync();
            return true;
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<bool> Update(UpdateWhyValueDto model)
    {
        if (!Guid.TryParse(model.id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        await unitOfWork.BeginTransactionAsync();
        try
        {
            var value = await unitOfWork.GetReadRepository<WhyValue>().GetByIdAsync(model.id) ??
                        throw new NotFoundException(ErrorMessages.NotFound(EntityName.WhyValue));
            value.Name = model.name;
            value.Value = model.value;

            unitOfWork.GetWriteRepository<WhyValue>().Update(value);
            if (!model.BrandId.Any())
            {
                var brandsValue = await unitOfWork.GetReadRepository<WhyValueBrand>()
                    .GetWhere(a => !a.IsDeleted && a.WhyValueId == value.Id).ToListAsync();
                unitOfWork.GetWriteRepository<WhyValueBrand>().DeleteRange(brandsValue);
                
                var brands = model.BrandId.Where(a=>!string.IsNullOrWhiteSpace(a.ToString())).Select(a => new WhyValueBrand()
                {
                    Id=Guid.NewGuid(),
                    WhyValueId = value.Id,
                    BrandId = a
                
                }).ToList();

                await unitOfWork.GetWriteRepository<WhyValueBrand>().AddRangeAsync(brands);
            }

            
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitTransactionAsync();
            return true;
        }
        
        catch
        {
            await unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<bool> SoftDeleted(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        await unitOfWork.BeginTransactionAsync();
        try
        {

       
        var value = await unitOfWork.GetReadRepository<WhyValue>().GetDeleteEntityAsync(id, false) 
                    ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.WhyValue));

        unitOfWork.GetWriteRepository<WhyValue>().SoftDeleteAsync(value);
        
        
        var valueBrand = await unitOfWork.GetReadRepository<WhyValueBrand>().GetWhere(a=>!a.IsDeleted &&a.WhyValueId==value.Id).ToListAsync()
                         ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.WhyValueBrand));

        unitOfWork.GetWriteRepository<WhyValueBrand>().SoftDeleteRangeAsync(valueBrand);
        await unitOfWork.SaveChangesAsync();
        await unitOfWork.CommitTransactionAsync();
        return true;
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync();
            throw;
        }

    }

    public async Task<bool> RestoreDeleted(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        await unitOfWork.BeginTransactionAsync();
        try
        {

       
            var value = await unitOfWork.GetReadRepository<WhyValue>().GetDeleteEntityAsync(id, true) 
                        ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.WhyValue));

            unitOfWork.GetWriteRepository<WhyValue>().RestoreDeleteAsync(value);
        
        
            var valueBrand = await unitOfWork.GetReadRepository<WhyValueBrand>().GetWhere(a=>a.IsDeleted &&a.WhyValueId==value.Id).ToListAsync()
                             ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.WhyValueBrand));

            unitOfWork.GetWriteRepository<WhyValueBrand>().RestoreDeleteRangeAsync(valueBrand);
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitTransactionAsync();
            return true;
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync();
            throw;
        }

    }

    public async Task<bool> Delete(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var value = await unitOfWork.GetReadRepository<WhyValue>().GetDeleteEntityAsync(id, true) 
                    ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.WhyValue));

        unitOfWork.GetWriteRepository<WhyValue>().Delete(value);
        await unitOfWork.SaveChangesAsync();
        return true;


    }
}