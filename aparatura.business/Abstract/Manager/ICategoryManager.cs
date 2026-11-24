namespace aparatura.business.Abstract.Manager
{
    public  interface ICategoryManager
    {
        Task<PaginationDto<Category>> GetAdminAll(Pagination model);
        Task<List<Category>> GetClientAll();
        Task<Category> GetById(string id);
        Task<bool>  Create(CreateCategoryDto model);
        Task<bool> Update(UpdateCategoryDto model);
        Task<bool> SoftDeleted(string id);
        Task<bool> RestoreDeleted(string id);
        Task<bool> Delete(string id);



    }
}
