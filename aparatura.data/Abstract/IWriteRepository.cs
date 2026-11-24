using aparatura.entity.Entity.Consumer;
using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.Abstract
{
    public interface IWriteRepository<T> where T : BaseEntity
    {
        Task<bool> AddAsync(T entity, CancellationToken cancellationToken = default);
        Task<bool> AddRangeAsync(List<T> entities, CancellationToken cancellationToken = default);
        bool Update(T entity);
        bool UpdateRange(List<T> entities);
        bool Delete(T entity);  
        bool DeleteRange(List<T> entities);

        bool SoftDeleteAsync(T entities);
        bool SoftDeleteRangeAsync(List<T> entities);
        bool RestoreDeleteAsync(T entities);

        bool RestoreDeleteRangeAsync(List<T> entities);

        Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);

    }
}
