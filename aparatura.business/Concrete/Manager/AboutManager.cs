

namespace aparatura.business.Concrete.Manager
{
    public class AboutManager(IUnitOfWork unitOfWork, IFileHandler fileHandler , IMemoryCache cache) : IAboutManager
    {

        private const string cacheKey = EntityName.HomePage;
        private const string AboutAdminCacheKey = CacheKey.AboutAdminCacheKey;
        private const string AboutUICacheKey = CacheKey.AboutUICacheKey;
        public async Task<bool> CreateAsync(CreateAboutDto model)
        {

            await unitOfWork.BeginTransactionAsync();
            
            var newImage = await fileHandler.UploadFileAsync(model.UploadFile);
            var about = new About()
            {
                
                Title = model.Title,
                Content = model.Content,    
                Description = model.Description,
                ImageUrl = newImage
            };

            try
            {
                
                await unitOfWork.GetWriteRepository<About>().AddAsync(about);
                await unitOfWork.SaveChangesAsync();
                await unitOfWork.CommitTransactionAsync();
               
            }
            catch
            {
                await  fileHandler.DeleteFile(about.ImageUrl);
                await unitOfWork.RollbackTransactionAsync();
            }
        

            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var about = await unitOfWork.GetReadRepository<About>().GetDeleteEntityAsync(id, true)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.About));

            await fileHandler.DeleteFile(about.ImageUrl);
            unitOfWork.GetWriteRepository<About>().Delete(about);
            await unitOfWork.SaveChangesAsync();
           
            return true;
        }

        public async Task<PaginationDto<About>> GetAdminAllAsync(Pagination model)
        {
            if (!cache.TryGetValue(AboutAdminCacheKey, out PaginationDto<About> about))
            {
                
                about= await unitOfWork.GetReadRepository<About>().GetPaginationAll(model);
            }
            cache.Set(
                AboutAdminCacheKey,
                about,
                TimeSpan.FromMinutes(5)
            );
            return about;
        }
        

        public async Task<List<About>> GetClientList()
            => await unitOfWork.GetReadRepository<About>().GetWhere(a => !a.IsDeleted).Select(a=> new About()
            {
                Id = a.Id,
                Title = a.Title,
                Content = a.Content,
                Description = a.Description,
                IsDeleted = a.IsDeleted,
                CreatedAt = a.CreatedAt
                
            }).ToListAsync();

        public async Task<About> GetByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var about = await unitOfWork.GetReadRepository<About>().GetByIdAsync(id);
            return about;

        }

        public async Task<About> GetClientAll()
        {
            if (!cache.TryGetValue(AboutUICacheKey, out About about))
            {
                about=await unitOfWork.GetReadRepository<About>().GetAll().Select(a=> new About()
                {
                    Id=a.Id,
                    Title= a.Title,
                    Content = a.Content,
                    Description= a.Description,
                    ImageUrl=a.ImageUrl,
                    IsDeleted = a.IsDeleted
                }).FirstOrDefaultAsync(a=>!a.IsDeleted) ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.About));

            }
            
            cache.Set(
                AboutUICacheKey,
                about,
                TimeSpan.FromMinutes(5)
            );
            return about;
        }
        public async Task<bool> RestoreDeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var about = await unitOfWork.GetReadRepository<About>().GetDeleteEntityAsync(id, true)
             ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.About));

            unitOfWork.GetWriteRepository<About>().RestoreDeleteAsync(about);
            await unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SoftDeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var about = await unitOfWork.GetReadRepository<About>().GetDeleteEntityAsync(id, false)
            ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.About));

            unitOfWork.GetWriteRepository<About>().SoftDeleteAsync(about);
            await unitOfWork.SaveChangesAsync();
           
            return true;
        }

        public async Task<bool> UpdateAsync(UpdateAboutDto model)
        {
            if (!Guid.TryParse(model.id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var about = await unitOfWork.GetReadRepository<About>().GetByIdAsync(model.id)
             ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.About));

            if (model.UploadFile is not null)
            {
                fileHandler.DeleteFile(about.ImageUrl);
                var newImage = await fileHandler.UploadFileAsync(model.UploadFile);
                about.ImageUrl = newImage;
            }
            about.Title = model.Title;
            about.Content = model.Content;
            about.Description= model.Description;

            try
            {
                unitOfWork.GetWriteRepository<About>().Update(about);
                await unitOfWork.SaveChangesAsync();
               
            }
            catch
            {
              await  fileHandler.DeleteFile(about.ImageUrl);
            }
            return true;
        }
    }
}
