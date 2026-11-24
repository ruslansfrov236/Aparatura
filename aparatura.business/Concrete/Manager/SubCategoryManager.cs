namespace aparatura.business.Concrete.Manager
{
    public sealed class SubCategoryManager(IUnitOfWork unitOfWork, IMemoryCache _cache) : ISubCategoryManager
    {
        private const string cacheKey = EntityName.HomePage;
        public async Task<bool> Create(CreateSubCategoryDto model)
        {
            var sub = new SubCategory()
            {
                CategoryId = model.categoryId,
                Name = model.name,
            };
            await unitOfWork.GetWriteRepository<SubCategory>().AddAsync(sub);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> Delete(string id)
        {
            if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat); var sub = await unitOfWork.GetReadRepository<SubCategory>().GetByIdAsync(id, true)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.SubCategory));

            unitOfWork.GetWriteRepository<SubCategory>().Delete(sub);
            await unitOfWork.SaveChangesAsync();
         
            return true;

        }

        public async Task<PaginationDto<SubCategory>> GetAdminAll(Pagination model)
        => await unitOfWork.GetReadRepository<SubCategory>().GetPaginationAll(model);

        public async Task<SubCategory> GetById(string id)
        {
            if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat); var sub = await unitOfWork.GetReadRepository<SubCategory>().GetByIdAsync(id, true)
                          ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.SubCategory));
            return sub;
        }

        public async Task<List<SubCategory>> GetClientAll()
        => await unitOfWork.GetReadRepository<SubCategory>().GetWhere(a => !a.IsDeleted).ToListAsync();

        public async Task<bool> RestoreDeleted(string id)
        {
            if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat); var sub = await unitOfWork.GetReadRepository<SubCategory>().GetByIdAsync(id, true)
                         ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.SubCategory));
                
            unitOfWork.GetWriteRepository<SubCategory>().RestoreDeleteAsync(sub);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> SoftDeleted(string id)
        {
            if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat); var sub = await unitOfWork.GetReadRepository<SubCategory>().GetByIdAsync(id, false)
                   ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.SubCategory));
            unitOfWork.GetWriteRepository<SubCategory>().SoftDeleteAsync(sub);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> Update(UpdateSubCategoryDto model)
        {
            if (!Guid.TryParse(model.id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var sub = await unitOfWork.GetReadRepository<SubCategory>().GetByIdAsync(model.id, false)
                         ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.SubCategory));

            unitOfWork.GetWriteRepository<SubCategory>().Update(sub);
            await unitOfWork.SaveChangesAsync();
         
            return true;

        }
    }
}
