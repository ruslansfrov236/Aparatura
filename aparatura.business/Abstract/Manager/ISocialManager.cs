using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Abstract.Manager
{
    public interface ISocialManager
    {
        Task<PaginationDto<Social>> GetAdminAll(Pagination model);
        Task<List<Social>> GetClientAll();
        Task<Social> GetById(string id);
        Task<bool> Create(CreateSocialDto model);
        Task<bool> Update(UpdateSocialDto model);
        Task<bool> SoftDeleted(string id);
        Task<bool> RestoreDeleted(string id);
        Task<bool> Delete(string id);
    }
}
