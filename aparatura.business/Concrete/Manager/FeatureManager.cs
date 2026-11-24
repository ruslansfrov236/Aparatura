namespace aparatura.business.Concrete.Manager
{
    public sealed class FeatureManager (IUnitOfWork unitOfWork, IMemoryCache _cache): IFeatureManager
    {
        private const string cacheKey = EntityName.HomePage;
        public async Task<bool> CreateAsync(CreateFeatureDto model)
        {
            var feature = new Feature()
            {
                IconUrl = model.iconUrl,
                HeaderId = model.HeaderId,
                Title = model.title
            };
            await unitOfWork.GetWriteRepository<Feature>().AddAsync(feature);
            await unitOfWork.SaveChangesAsync();
          
            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var feature = await unitOfWork.GetReadRepository<Feature>().GetDeleteEntityAsync(id, true)
                  ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Feature)); ;

            unitOfWork.GetWriteRepository<Feature>().Delete(feature);
            await unitOfWork.SaveChangesAsync();
           
            return true;
        }

        public async Task<PaginationDto<Feature>> GetAdminAllAsync(Pagination model)
        => await unitOfWork.GetReadRepository<Feature>().GetPaginationAll(model);

        public async Task<Feature> GetByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var feature = await unitOfWork.GetReadRepository<Feature>().GetByIdAsync(id)
                  ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Feature)); ;
            return feature;
        }

        public async Task<List<Feature>> GetClientAll()
        => await unitOfWork.GetReadRepository<Feature>().GetWhere(a=>!a.IsDeleted).ToListAsync();

        public async Task<bool> RestoreDeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var feature = await unitOfWork.GetReadRepository<Feature>().GetDeleteEntityAsync(id, true)
                  ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Feature)); ;
            unitOfWork.GetWriteRepository<Feature>().RestoreDeleteAsync(feature);
            await unitOfWork.SaveChangesAsync();
           
            return true;

        }

        public async Task<bool> SoftDeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var feature = await unitOfWork.GetReadRepository<Feature>().GetDeleteEntityAsync(id, false) 
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Feature)); 
            unitOfWork.GetWriteRepository<Feature>().SoftDeleteAsync(feature);
            await unitOfWork.SaveChangesAsync();
           
            return true;
        }

        public async Task<bool> UpdateAsync(UpdateFeatureDto model)
        {
            var feature = await unitOfWork.GetReadRepository<Feature>().GetByIdAsync(model.id)
                  ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Feature));
            feature.Title = model.title;
            feature.IconUrl = model.iconUrl;
            feature.HeaderId = model.HeaderId;
            unitOfWork.GetWriteRepository<Feature>().Update(feature);
            await unitOfWork.SaveChangesAsync();
           
            return true;

        }
    }
}
