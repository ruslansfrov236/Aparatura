namespace aparatura.business.Abstract.Manager
{
    public interface IFeatureManager
    {
        Task<PaginationDto<Feature>> GetAdminAllAsync(Pagination model);
        Task<List<Feature>> GetClientAll();
        Task<Feature> GetByIdAsync(string id);
        Task<bool> CreateAsync(CreateFeatureDto model);

        Task<bool> UpdateAsync(UpdateFeatureDto model);
        Task<bool> SoftDeleteAsync(string id);
        Task<bool> RestoreDeleteAsync(string id);
        Task<bool> DeleteAsync(string id);
    }
}
