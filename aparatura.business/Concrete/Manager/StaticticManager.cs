using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Concrete.Manager
{
    public sealed class StaticticManager(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext , IMemoryCache _cache) : IStaticticManager
    {
        private const string cacheKey = EntityName.HomePage;
        public async Task<bool> Create(CreateStatisticDto model)
        {
            var statictic = new Statistic()
            {
                Value = model.value,
                Title = model.title,
                AboutId = model.AboutId
            };

            await unitOfWork.GetWriteRepository<Statistic>().AddAsync(statictic);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> Delete(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var statictic = await unitOfWork.GetReadRepository<Statistic>().GetDeleteEntityAsync(id, true) ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Statistic));


            unitOfWork.GetWriteRepository<Statistic>().Delete(statictic);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<PaginationDto<Statistic>> GetAdminAll(Pagination model)
        => await unitOfWork.GetReadRepository<Statistic>().GetPaginationAll(model);

        public async Task<Statistic> GetById(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            Statistic? statistic = null;
            var endpoint = httpContext.HttpContext.GetEndpoint();

            var authorizeData = endpoint?.Metadata.GetMetadata<IAuthorizeData>() != null;
            if (authorizeData)
            {
                statistic = await unitOfWork.GetReadRepository<Statistic>().GetByIdAsync(id);
            }
            statistic = await unitOfWork.GetReadRepository<Statistic>().GetDeleteEntityAsync(id, false);

            return statistic ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Statistic));

        }

        public async Task<List<Statistic>> GetClientAll()
        => await unitOfWork.GetReadRepository<Statistic>().GetWhere(a=>!a.IsDeleted).Select(a=> new Statistic()
        {
            Id=a.Id,
            AboutId=a.AboutId,
            Title=a.Title,
            Value=a.Value,
            IsDeleted=a.IsDeleted,
        }).ToListAsync();

        public async Task<bool> RestoreDeleted(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var statistic= await unitOfWork.GetReadRepository<Statistic>().GetDeleteEntityAsync(id, true)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Statistic));


            unitOfWork.GetWriteRepository<Statistic>().RestoreDeleteAsync(statistic);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> SoftDeleted(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var statictic = await unitOfWork.GetReadRepository<Statistic>().GetDeleteEntityAsync(id, false)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Statistic));


            unitOfWork.GetWriteRepository<Statistic>().SoftDeleteAsync(statictic);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> Update(UpdateStatisticDto model)
        {
           var statistic = await unitOfWork.GetReadRepository<Statistic>().GetByIdAsync(model.id) ?? 
                throw new NotFoundException(ErrorMessages.NotFound(EntityName.Statistic));


            statistic.Title = model.title;
            statistic.Value= model.value;
            statistic.AboutId = model.AboutId;
            unitOfWork.GetWriteRepository<Statistic>().Update(statistic);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }
    }
}
