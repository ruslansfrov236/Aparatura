namespace aparatura.business.Concrete.Manager
{
    public sealed class HeaderButtonManager(IUnitOfWork unitOfWork, IMemoryCache _cache) : IHeaderButtonManager
    {
        private const string cacheKey = EntityName.HomePage;
        public async Task<bool> CreateAsync(CreateHeaderButtonDto model)
        {
            var hb = new HeaderButton()
            {
                Title = model.title,
                Url = model.url,
                HeaderId = model.HeaderId,
                IconUrl = model.iconUrl
            };

            await unitOfWork.GetWriteRepository<HeaderButton>().AddAsync(hb);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var hb = await unitOfWork.GetReadRepository<HeaderButton>().GetDeleteEntityAsync(id, true)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.HeaderButton));

            unitOfWork.GetWriteRepository<HeaderButton>().Delete(hb);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<PaginationDto<HeaderButton>> GetAdminAllAsync(Pagination model)
        {
            var query = unitOfWork
                .GetReadRepository<HeaderButton>()
                .GetAll();

            var count = await query.CountAsync();

            var items = await query
                .Include(a => a.Header)
                .Skip((model.page - 1) * model.size)
                .Take(model.size)
                .ToListAsync();

            var totalPages = (int)Math.Ceiling((double)count / model.size);

            return new PaginationDto<HeaderButton>
            {
                Items = items,
                CurrentPage = model.page,
                PageSize = model.size,
                TotalCount = count,
                TotalPages = totalPages
            };
        }

        public async Task<HeaderButton> GetByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var hb = await unitOfWork.GetReadRepository<HeaderButton>().GetByIdAsync(id)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.HeaderButton));
            return hb;
        }

        public async Task<List<HeaderButton>> GetClientAll()
        => await unitOfWork.GetReadRepository<HeaderButton>().GetWhere(a => !a.IsDeleted).ToListAsync();

        public async Task<bool> RestoreDeleteAsync(string id)
        {
            var hb = await unitOfWork.GetReadRepository<HeaderButton>().GetDeleteEntityAsync(id, true)
                    ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.HeaderButton));

            unitOfWork.GetWriteRepository<HeaderButton>().RestoreDeleteAsync(hb);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> SoftDeleteAsync(string id)
        {
            var hb = await unitOfWork.GetReadRepository<HeaderButton>().GetDeleteEntityAsync(id, false)
                    ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.HeaderButton));

            unitOfWork.GetWriteRepository<HeaderButton>().SoftDeleteAsync(hb);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> UpdateAsync(UpdateHeaderButtonDto model)
        {
            var hb = await unitOfWork.GetReadRepository<HeaderButton>().GetByIdAsync(model.id)
    ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.HeaderButton));

            hb.Title = model.title;
            hb.Url= model.url;  
            hb.HeaderId=model.HeaderId;
            hb.IconUrl = model.iconUrl;
            unitOfWork.GetWriteRepository<HeaderButton>().Update(hb);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }
    }
}
