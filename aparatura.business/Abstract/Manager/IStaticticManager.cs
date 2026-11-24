using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Concrete.Manager
{
     public interface IStaticticManager
    {
        Task<PaginationDto<Statistic>> GetAdminAll(Pagination model);
        Task<List<Statistic>> GetClientAll();
        Task<Statistic> GetById(string id);
        Task<bool> Create(CreateStatisticDto model);
        Task<bool> Update(UpdateStatisticDto model);
        Task<bool> SoftDeleted(string id);
        Task<bool> RestoreDeleted(string id);
        Task<bool> Delete(string id);
    }
}
