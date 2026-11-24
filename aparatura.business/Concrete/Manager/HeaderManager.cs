namespace aparatura.business.Concrete.Manager
{
    public sealed class HeaderManager(IUnitOfWork unitOfWork, IFileHandler fileHandler, IMemoryCache _cache) : IHeaderManager
    {
        private const string cacheKey = EntityName.HomePage;
        public async Task<bool> CreateAsync(CreateHeaderDto model)
        {
            var newBackgroundImage = await fileHandler.UploadFileAsync(model.UploadBackgroundImage);
            var newImage = await fileHandler.UploadFileAsync(model.UploadFile);

            var header = new Header()
            {
                Title = model.Title,
                Description=model.Description,
                Content=model.Content,
                BackgroundImageUrl= newBackgroundImage,
                ImageUrl=newImage,
              
            };
            try
            {
            
              
                await unitOfWork.GetWriteRepository<Header>().AddAsync(header);
                await unitOfWork.SaveChangesAsync();
             

            }
            catch
            {

                await fileHandler.DeleteFile(header.ImageUrl);
                await fileHandler.DeleteFile(header.BackgroundImageUrl);
            }
            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var header = await unitOfWork.GetReadRepository<Header>().GetByIdAsync(id, true) 
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Header));
            unitOfWork.GetWriteRepository<Header>().Delete(header);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<PaginationDto<Header>> GetAdminAllAsync(Pagination model)
        => await unitOfWork.GetReadRepository<Header>().GetPaginationAll(model);

        public async Task<List<Header>> GetAllAsync()
           => await unitOfWork.GetReadRepository<Header>().GetWhere(a => !a.IsDeleted).ToListAsync();

        public async Task<List<Header>> GetListAll()
            => await unitOfWork.GetReadRepository<Header>().GetWhere(a => !a.IsDeleted).ToListAsync();

        public async Task<Header> GetEntityByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

          
            var header = await unitOfWork.GetReadRepository<Header>().GetByIdAsync(id)
                    ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Header)); ;

            return header;
        }

        public async Task<Header> GetClientAll()
        => await unitOfWork.GetReadRepository<Header>().GetSingleAsync(a => !a.IsDeleted);

        public async Task<bool> RestoreDeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var header = await unitOfWork.GetReadRepository<Header>().GetDeleteEntityAsync(id, true)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Header));
            unitOfWork.GetWriteRepository<Header>().RestoreDeleteAsync(header);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> SoftDeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var header = await unitOfWork.GetReadRepository<Header>().GetDeleteEntityAsync(id, false)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Header));
            unitOfWork.GetWriteRepository<Header>().SoftDeleteAsync(header);
          await unitOfWork.SaveChangesAsync();
            
            return true;
        }

        public async Task<bool> UpdateAsync(UpdateHeaderDto model)
        {
            
            
            var header = await unitOfWork.GetReadRepository<Header>().GetByIdAsync(model.Id)
                  ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Header)); 

            if(model.UploadBackgroundImage is not null)
            {
                if(!string.IsNullOrEmpty(header.BackgroundImageUrl))
                fileHandler.DeleteFile(header.BackgroundImageUrl);
                var newBackgroundImage = await fileHandler.UploadFileAsync(model.UploadBackgroundImage);
                header.BackgroundImageUrl = newBackgroundImage;
            } 
            if(model.UploadFile is not null)
            {
                if(!string.IsNullOrEmpty(header.ImageUrl))
                fileHandler.DeleteFile(header.ImageUrl);

                var newImage = await fileHandler.UploadFileAsync(model.UploadFile);
                header.ImageUrl = newImage; 

            }

            
            
            header.Title = model.Title;
            header.Content = model.Content;
            header.Description = model.Description;



            try
            {
                unitOfWork.GetWriteRepository<Header>().Update(header);
                await unitOfWork.SaveChangesAsync();
             
            }
            catch
            {
                fileHandler.DeleteFile(header.ImageUrl);
            }

              
           
            return true;


        }
    }
}
