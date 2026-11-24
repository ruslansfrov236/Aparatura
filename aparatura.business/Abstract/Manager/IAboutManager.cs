namespace aparatura.business.Abstract.Manager
{
    public interface IAboutManager
    {
        Task<PaginationDto<About>> GetAdminAllAsync(Pagination model);
        Task<About> GetClientAll();
        Task<List<About>> GetClientList();
        Task<About> GetByIdAsync(string id);
        Task<bool> CreateAsync(CreateAboutDto model);

        Task<bool> UpdateAsync(UpdateAboutDto model);
        Task<bool> SoftDeleteAsync(string id);
        Task<bool> RestoreDeleteAsync(string id);
        Task<bool> DeleteAsync(string id);
    }
}
