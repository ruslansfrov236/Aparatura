namespace aparatura.business.Abstract.Manager
{
    public  interface IHeaderButtonManager
    {
        Task<PaginationDto<HeaderButton>> GetAdminAllAsync(Pagination model);
        Task<List<HeaderButton>> GetClientAll();
        Task<HeaderButton> GetByIdAsync(string id);
        Task<bool> CreateAsync(CreateHeaderButtonDto model);

        Task<bool> UpdateAsync(UpdateHeaderButtonDto model);
        Task<bool> SoftDeleteAsync(string id);
        Task<bool> RestoreDeleteAsync(string id);
        Task<bool> DeleteAsync(string id);
    }
}
