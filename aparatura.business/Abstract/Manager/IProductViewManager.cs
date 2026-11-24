namespace aparatura.business.Abstract.Manager;

public interface IProductViewManager
{
    Task<PaginationDto<ProductView>> GetAdminAsync(Pagination model);
    Task<List<ProductMonthStatisticDto>> GetProductMonthStatistika();
    Task<ProductView> GetById(string id);
    Task<List<ProductView>> GetProductView(string productId);
    Task<bool> AddProductView(string id);

}