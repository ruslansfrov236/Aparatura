namespace aparatura.business.Abstract.Manager
{
    public  interface IHeaderManager
    {
        Task<PaginationDto<Header>> GetAdminAllAsync(Pagination model);
        Task<Header> GetClientAll();
        Task<List<Header>> GetListAll();
        Task<Header> GetEntityByIdAsync(string id);
        Task<List<Header>> GetAllAsync();
        Task<bool> CreateAsync(CreateHeaderDto model);


        Task<bool> UpdateAsync(UpdateHeaderDto model);
        Task<bool> SoftDeleteAsync(string id);
        Task<bool> RestoreDeleteAsync(string id);
        Task<bool> DeleteAsync(string id);
    }
}
