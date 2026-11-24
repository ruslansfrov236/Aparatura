using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Abstract.Manager
{
    public  interface IProductManager
    {
        Task<ProductCountStatistik> NewProductAsync();
        Task<PaginationDto<Product>> GetAdminAll(Pagination model);
        Task<List<Product>> GetClientAll();
        Task<Product> GetById(string id);
        Task<bool> Create(CreateProductDto model);
        Task<bool> Update(UpdateProductDto model);
        Task<bool> SoftDeleted(string id);
        Task<bool> RestoreDeleted(string id);
        Task<bool> Delete(string id);
    }
}
