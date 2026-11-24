namespace aparatura.business.Abstract.Manager
{
    public interface IInfoManager
    {
        Task<PaginationDto<Info>> GetAdminAllAsync(Pagination model);
        Task<Info> GetClientAll(InfoType infoType);
        Task<Info> GetByIdAsync(string id);
        Task<bool> CreateAsync(CreateInfoDto model);

        Task<bool> UpdateAsync(UpdateInfoDto model);
        Task<bool> SoftDeleteAsync(string id);
        Task<bool> RestoreDeleteAsync(string id);
        Task<bool> DeleteAsync(string id);
    }
}
