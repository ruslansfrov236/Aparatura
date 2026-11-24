using aparatura.entity.Dto.Generic;
using aparatura.entity.Entity.Consumer;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace aparatura.data.Abstract
{
    public interface IReadRepository<T> where T : BaseEntity
    {
        
        Task<T> GetDeleteEntityAsync(string id, bool isDeleted ,bool tracking = true, CancellationToken cancellationToken = default);
        IQueryable<T> GetAll(bool tracking = true );
        Task<PaginationDto<T>> GetPaginationAll(Pagination? model, bool tracking = true , CancellationToken cancellationToken = default);
        Task<T> GetByIdAsync(string id, bool tracking = true ,CancellationToken cancellationToken = default);
        Task<bool> AnyAsync(Expression<Func<T, bool>> method, CancellationToken cancellationToken = default);
        bool Any(Expression<Func<T, bool>> method);
        Task<T> GetSingleAsync(Expression<Func<T, bool>> method, bool tracking = true, CancellationToken cancellationToken = default);
        IQueryable<T> GetWhere(Expression<Func<T, bool>> method, bool tracking = true);
    }
}
