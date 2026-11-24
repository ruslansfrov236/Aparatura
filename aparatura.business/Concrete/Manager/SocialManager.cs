using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Concrete.Manager
{
    public sealed class SocialManager(IUnitOfWork unitOfWork, IMemoryCache _cache) : ISocialManager
    {
        private const string cacheKey = EntityName.HomePage;
        public async Task<bool> Create(CreateSocialDto model)
        {
            var social = new Social
            {
                IconUrl = model.iconUrl,
                Name = model.name,
                Link = model.link
            };
            await unitOfWork.GetWriteRepository<Social>().AddAsync(social);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> Delete(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var social =await unitOfWork.GetReadRepository<Social>().GetDeleteEntityAsync(id, true)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Social));
            unitOfWork.GetWriteRepository<Social>().Delete(social);
            await unitOfWork.SaveChangesAsync();
         
            return true;


        }

        public async Task<PaginationDto<Social>> GetAdminAll(Pagination model)
        =>await unitOfWork.GetReadRepository<Social>().GetPaginationAll(model);

        public async Task<Social> GetById(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var social = await unitOfWork.GetReadRepository<Social>().GetByIdAsync(id)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Social));
            return social;
        }

        public async Task<List<Social>> GetClientAll()
        => await unitOfWork.GetReadRepository<Social>().GetWhere(s => !s.IsDeleted).Select(s => new Social()
        {
            Id = s.Id,
            IconUrl = s.IconUrl,
            IsDeleted = s.IsDeleted,
            Name = s.Name,
            Link = s.Link
        }).ToListAsync();

        public async Task<bool> RestoreDeleted(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var social = await unitOfWork.GetReadRepository<Social>().GetDeleteEntityAsync(id, true)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Social));
            unitOfWork.GetWriteRepository<Social>().RestoreDeleteAsync(social);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> SoftDeleted(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var social = await unitOfWork.GetReadRepository<Social>().GetDeleteEntityAsync(id, false)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Social));
            unitOfWork.GetWriteRepository<Social>().SoftDeleteAsync(social);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> Update(UpdateSocialDto model)
        {
            var social = await unitOfWork.GetReadRepository<Social>().GetByIdAsync(model.id)
               ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Social));

            social.IconUrl = model.iconUrl;
            social.Name = model.name;
            social.Link = model.link;
            unitOfWork.GetWriteRepository<Social>().Update(social);
            await unitOfWork.SaveChangesAsync();
         
            return true;

        }
    }
}
