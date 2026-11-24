namespace aparatura.business.Abstract.Manager
{
    public interface ISubCategoryManager
    {
        Task<PaginationDto<SubCategory>> GetAdminAll(Pagination model);
        Task<List<SubCategory>> GetClientAll();
        Task<SubCategory> GetById(string id);
        Task<bool> Create(CreateSubCategoryDto model);
        Task<bool> Update(UpdateSubCategoryDto model);
        Task<bool> SoftDeleted(string id);
        Task<bool> RestoreDeleted(string id);
        Task<bool> Delete(string id);
    }
}
