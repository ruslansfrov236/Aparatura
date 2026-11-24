namespace aparatura.business.Abstract.Manager
{
    public interface ILegalDocumentManager
    {
        Task<PaginationDto<LegalDocument>> GetAdminAllAsync(Pagination model);
        Task<LegalDocument> GetClientAll(LegalDocumentType legalDocumentType);
        Task<LegalDocument> GetByIdAsync(string id);
        Task<bool> CreateAsync(CreateLegalDocumentDto model);

        Task<bool> UpdateAsync(UpdateLegalDocumentDto model);
        Task<bool> SoftDeleteAsync(string id);
        Task<bool> RestoreDeleteAsync(string id);
        Task<bool> DeleteAsync(string id);
    }
}
