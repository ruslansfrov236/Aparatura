namespace aparatura.business.Concrete.Manager
{
    public sealed class LegalDocumentManager(IUnitOfWork unitOfWork) : ILegalDocumentManager
    {
        public async Task<bool> CreateAsync(CreateLegalDocumentDto model)
        {
            var ld = new LegalDocument()
            {
                Title = model.title,
                Content = model.content,
                LegalDocumentType=model.LegalDocumentType
            };
            await unitOfWork.GetWriteRepository<LegalDocument>().AddAsync(ld);
            await unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var ld =await unitOfWork.GetReadRepository<LegalDocument>().GetDeleteEntityAsync(id, true)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.LegalDocument));

            unitOfWork.GetWriteRepository<LegalDocument>().Delete(ld);
            await unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<PaginationDto<LegalDocument>> GetAdminAllAsync(Pagination model)
        => await unitOfWork.GetReadRepository<LegalDocument>().GetPaginationAll(model);  

        public async Task<LegalDocument> GetByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var ld = await unitOfWork.GetReadRepository<LegalDocument>().GetByIdAsync(id)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.LegalDocument));
            return ld;
        }

        public async Task<LegalDocument> GetClientAll(LegalDocumentType legalDocumentType)
        => await unitOfWork.GetReadRepository<LegalDocument>().GetSingleAsync(a=>a.LegalDocumentType == legalDocumentType && !a.IsDeleted);

        public async Task<bool> RestoreDeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var ld = await unitOfWork.GetReadRepository<LegalDocument>().GetDeleteEntityAsync(id, true)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.LegalDocument));
            unitOfWork.GetWriteRepository<LegalDocument>().RestoreDeleteAsync(ld);
            await unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SoftDeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var ld = await unitOfWork.GetReadRepository<LegalDocument>().GetDeleteEntityAsync(id, false)
                ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.LegalDocument));
            unitOfWork.GetWriteRepository<LegalDocument>().SoftDeleteAsync(ld);
            await unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(UpdateLegalDocumentDto model)
        {
            var ld = await unitOfWork.GetReadRepository<LegalDocument>().GetByIdAsync(model.id)
              ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.LegalDocument));

            ld.Title = model.title;
            ld.Content = model.content;
            ld.LegalDocumentType=model.LegalDocumentType;
            unitOfWork.GetWriteRepository<LegalDocument>().Update(ld);
            await unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
