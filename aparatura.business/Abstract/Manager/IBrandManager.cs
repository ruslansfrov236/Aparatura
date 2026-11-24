namespace aparatura.business.Abstract.Manager
{
    public interface IBrandManager
    {
        Task<PaginationDto<Brands>> GetAdminAllAsync(Pagination model );
        Task<List<Brands>> GetClientAll();
        Task<Brands> GetByIdAsync(string id);
        Task<bool> CreateAsync(CreateBrandDto model);

        Task<bool> UpdateAsync(UpdateBrandDto model);
        Task<bool> SoftDeleteAsync(string id);
        Task<bool> RestoreDeleteAsync(string id);
        Task<bool> DeleteAsync(string id);
    }
}
