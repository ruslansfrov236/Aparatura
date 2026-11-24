namespace aparatura.business.Concrete.Manager
{
    public sealed class InfoManager (IUnitOfWork unitOfWork, IMemoryCache _cache): IInfoManager
    {
        private const string cacheKey = EntityName.HomePage;
        public async Task<bool> CreateAsync(CreateInfoDto model)
        {
            var info = new Info()
            {
                Content = model.content,
                InfoType=model.InfoType,
                Title=model.title,
                Description=model.desc
            };
            await unitOfWork.GetWriteRepository<Info>().AddAsync(info);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var info = await unitOfWork.GetReadRepository<Info>().GetDeleteEntityAsync(id, true) 
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Info));

            unitOfWork.GetWriteRepository<Info>().Delete(info);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<PaginationDto<Info>> GetAdminAllAsync(Pagination model)
        => await unitOfWork.GetReadRepository<Info>().GetPaginationAll(model);

        public async Task<Info> GetByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var info = await unitOfWork.GetReadRepository<Info>().GetByIdAsync(id)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Info));
            return info;
        }

        public async Task<Info> GetClientAll(InfoType infoType)
        {
            if (!Enum.IsDefined(infoType)) throw new BadRequestException(ErrorMessages.InvalidEnumValue(EntityName.InfoType)) ;


           return await unitOfWork.GetReadRepository<Info>().GetAll().Select(a => new Info
           {
               Id = a.Id,
               Title = a.Title,
               Content = a.Content,
               Description = a.Description,
               IsDeleted = a.IsDeleted,
               InfoType = a.InfoType

           }).FirstOrDefaultAsync(a => !a.IsDeleted && a.InfoType == infoType)
            ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Info));
        }
        

        public async Task<bool> RestoreDeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var info = await unitOfWork.GetReadRepository<Info>().GetDeleteEntityAsync(id, true)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Info));

            unitOfWork.GetWriteRepository<Info>().RestoreDeleteAsync(info);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> SoftDeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var info = await unitOfWork.GetReadRepository<Info>().GetDeleteEntityAsync(id, false)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Info));

            unitOfWork.GetWriteRepository<Info>().SoftDeleteAsync(info);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> UpdateAsync(UpdateInfoDto model)
        {
            var info = await unitOfWork.GetReadRepository<Info>().GetByIdAsync(model.id)
              ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Info));

            info.InfoType = model.InfoType;
            info.Title = model.title;
            info.Description = model.desc;
            info.Content= model.content;
            unitOfWork.GetWriteRepository<Info>().Update(info);
            await unitOfWork.SaveChangesAsync();
         
            return true;

        }
    }
}
