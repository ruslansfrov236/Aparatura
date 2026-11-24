namespace aparatura.business.Concrete.Manager
{
    public sealed class BrandManager(IUnitOfWork unitOfWork, IFileHandler fileHandler, IMemoryCache _cache) : IBrandManager
    {
        private const string cacheKey = EntityName.HomePage;
        private const string BrandAdminCacheKey = CacheKey.BrandAdminCacheKey;
        private const string BrandUICacheKey = CacheKey.BrandUICacheKey;
        public async Task<bool> CreateAsync(CreateBrandDto model)
        {
            var newImage = await fileHandler.UploadFileAsync(model.UploadFile);

            var brand = new Brands()
            {
                Name = model.Name,
                ImageUrl = newImage
            };

            try
            {
                await unitOfWork.GetWriteRepository<Brands>().AddAsync(brand);
                await unitOfWork.SaveChangesAsync();
             
            }
            catch
            {
                fileHandler.DeleteFile(brand.ImageUrl);
            }
           
            return true;

        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var brands = await unitOfWork.GetReadRepository<Brands>().GetDeleteEntityAsync(id, true) 
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Brand));
            unitOfWork.GetWriteRepository<Brands>().Delete(brands);
            await unitOfWork.SaveChangesAsync();
         
            return true;

        }

        public async Task<PaginationDto<Brands>> GetAdminAllAsync(Pagination model)
        {
            if (!_cache.TryGetValue(BrandAdminCacheKey, out PaginationDto<Brands> brand))
            {
                brand = await unitOfWork.GetReadRepository<Brands>().GetPaginationAll(model);
            }

            _cache.Set(
              BrandAdminCacheKey,
              brand,
              TimeSpan.FromMinutes(5)
            );
            return brand;
        }

        public async Task<Brands> GetByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var brands = await unitOfWork.GetReadRepository<Brands>().GetByIdAsync(id) ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Brand));
            return brands;
        }

        public async Task<List<Brands>> GetClientAll()
        {
            if (!_cache.TryGetValue(BrandUICacheKey, out List<Brands> brands))
            {
                brands= await unitOfWork.GetReadRepository<Brands>().GetWhere(a => !a.IsDeleted).Include(a=>a.ProductBrands).Select(a=> new Brands()
                {
                    Id=a.Id,
                    Name=a.Name,
                    ImageUrl=a.ImageUrl,
                    Count= a.ProductBrands.Where(ps=>ps.BrandId==a.Id && !a.IsDeleted ).Count(),
                }).ToListAsync();
            }

            _cache.Set(BrandUICacheKey, brands, TimeSpan.FromMinutes(5));
            return brands;
        }

        public async Task<bool> RestoreDeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var brands = await unitOfWork.GetReadRepository<Brands>().GetDeleteEntityAsync(id, true) ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Brand));
            unitOfWork.GetWriteRepository<Brands>().RestoreDeleteAsync(brands);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> SoftDeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var brands = await unitOfWork.GetReadRepository<Brands>().GetDeleteEntityAsync(id, false) ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Brand));
            unitOfWork.GetWriteRepository<Brands>().SoftDeleteAsync(brands);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> UpdateAsync(UpdateBrandDto model)
        {
            var brands = await unitOfWork.GetReadRepository<Brands>().GetByIdAsync(model.Id) 
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Brand));

            if (model.UploadFile is not null)
            {
                fileHandler.DeleteFile(brands.ImageUrl);
                var newImage = await fileHandler.UploadFileAsync(model.UploadFile);
            }

            brands.Name = model.Name;


            try
            {
                 unitOfWork.GetWriteRepository<Brands>().Update(brands);
                 await unitOfWork.SaveChangesAsync();
              
            }
            catch
            {
                fileHandler.DeleteFile(brands.ImageUrl);
            }

            return true;
        }
    }
}
