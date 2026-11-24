namespace aparatura.business.Concrete.Manager
{
    public sealed class CategoryManager(IUnitOfWork unitOfWork, IMemoryCache _cache) : ICategoryManager
    {
        private const string cacheKey = EntityName.HomePage;
        private const string CategoryAdminCacheKey = CacheKey.CategoryAdminCacheKey;
        private const string CategoryUICacheKey = CacheKey.CategoryUICacheKey;
        public async Task<bool> Create(CreateCategoryDto model)
        {
           var category = new Category
           {
               Name = model.name,
               İconUrl = model.iconUrl,
               Description = model.description
           };
           await unitOfWork.GetWriteRepository<Category>().AddAsync(category);
             await unitOfWork.SaveChangesAsync();
          
            return true;    
        }

        public async Task<bool> Delete(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var category =await unitOfWork.GetReadRepository<Category>().GetByIdAsync(id) ?? throw new BadRequestException(ErrorMessages.InvalidIdFormat);
             unitOfWork.GetWriteRepository<Category>().Delete(category);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<PaginationDto<Category>> GetAdminAll(Pagination model)
        {
            if (!_cache.TryGetValue(CategoryAdminCacheKey, out PaginationDto<Category> category))
            {
                category = await unitOfWork.GetReadRepository<Category>().GetPaginationAll(model);
            }

            _cache.Set(CategoryAdminCacheKey, category, TimeSpan.FromMinutes(5));
            return category;
        }
        public Task<Category> GetById(string id)
        {
            if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var category = unitOfWork.GetReadRepository<Category>().GetByIdAsync(id) 
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Category));
            return category;    
        }

        public async Task<List<Category>> GetClientAll()
        {
            if (!_cache.TryGetValue(CategoryUICacheKey, out List<Category> categories))
            {
                categories= await unitOfWork.GetReadRepository<Category>().GetWhere(x => !x.IsDeleted).Include(a=>a.Products).Select(a=> new Category()
                {
                    Id=a.Id,    
                    Name=a.Name,
                    İconUrl=a.İconUrl,
                    Description = a.Description,
                    Count= a.Products.Where(a=>a.CategoryId==a.Id && !a.IsDeleted).Count(),
            
                }).ToListAsync();
                
            }

            _cache.Set(CategoryUICacheKey, categories, TimeSpan.FromMinutes(5));
            return categories;
        }

        public async Task<bool> RestoreDeleted(string id)
        {
            if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var category =await unitOfWork.GetReadRepository<Category>().GetDeleteEntityAsync( id,  true)
                  ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Category));

            unitOfWork.GetWriteRepository<Category>().RestoreDeleteAsync(category);
            await unitOfWork.SaveChangesAsync();
         
            return true;    

        }

        public async Task<bool> SoftDeleted(string id)
        {
            if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var category = await unitOfWork.GetReadRepository<Category>().GetDeleteEntityAsync(id: id, isDeleted: false)
                 ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Category));

            unitOfWork.GetWriteRepository<Category>().SoftDeleteAsync(category);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> Update(UpdateCategoryDto model)
        {
            var category =await unitOfWork.GetReadRepository<Category>().GetByIdAsync(model.id)
                  ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Category));

            category.Name = model.name;
            category.İconUrl = model.iconUrl;
            category.Description = model.description;

            unitOfWork.GetWriteRepository<Category>().Update(category);
            await unitOfWork.SaveChangesAsync();
         
            return true;

        }
    }
}
