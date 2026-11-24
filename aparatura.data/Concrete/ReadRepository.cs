

using aparatura.data.Context;
using aparatura.entity.Dto.Generic;

namespace aparatura.data.Concrete
{
    public sealed class ReadRepository<T>(ApplicationDbContext context) : IReadRepository<T> where T : BaseEntity
    {

        private DbSet<T> Table => context.Set<T>();

        public Task<bool> AnyAsync(Expression<Func<T, bool>> method,CancellationToken cancellationToken = default)
        => Table.AnyAsync(method, cancellationToken);

        public bool Any(Expression<Func<T, bool>> method)
            => Table.Any(method);


        public IQueryable<T> GetAll(bool tracking = true)
        => tracking ? Table.AsNoTracking() : Table;

        public async Task<T> GetDeleteEntityAsync(string id, bool isDeleted, bool tracking = true, CancellationToken cancellationToken = default)
         => await GetAll(tracking).FirstOrDefaultAsync(data => data.Id == Guid.Parse(id) && data.IsDeleted == isDeleted ,cancellationToken);

        public async Task<T> GetByIdAsync(string id, bool tracking = true, CancellationToken cancellationToken = default)
        => await GetAll(tracking).FirstOrDefaultAsync(data => data.Id == Guid.Parse(id), cancellationToken);

        public async Task<PaginationDto<T>> GetPaginationAll(Pagination model, bool tracking = true, CancellationToken cancellationToken=default)
        {
            var query = GetAll(tracking);

            var count =await query.CountAsync();

            var items = await query
                .Skip((model.page - 1) * model.size)
                .Take(model.size)
                .ToListAsync(cancellationToken);

            var totalPages = (int)Math.Ceiling((double)count / model.size);

            return new PaginationDto<T>
            {
                Items = items,
                CurrentPage = model.page,
                PageSize = model.size,
                TotalCount = count,
                TotalPages = totalPages
            };
        }

        public async Task<T> GetSingleAsync(Expression<Func<T, bool>> method, bool tracking = true, CancellationToken cancellationToken=default)
        =>await GetAll(tracking).FirstOrDefaultAsync(method , cancellationToken);

        public IQueryable<T> GetWhere(Expression<Func<T, bool>> method, bool tracking = true)
        => GetAll(tracking).Where(method);  
    }
}
