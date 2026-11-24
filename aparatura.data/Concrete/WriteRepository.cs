

using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace aparatura.data.Concrete
{
    public sealed class WriteRepository<T>(ApplicationDbContext context) : IWriteRepository<T> where T : BaseEntity
    {
        private DbSet<T> Table => context.Set<T>();
        public async Task<bool> AddAsync(T entity, CancellationToken cancellationToken = default)
        {
           EntityEntry<T> entityEntry = await Table.AddAsync(entity, cancellationToken);
            return entityEntry.State == EntityState.Added;
        }

        public async Task<bool> AddRangeAsync(List<T> entities, CancellationToken cancellationToken = default)
        {
          await Table.AddRangeAsync(entities, cancellationToken);
            return true;
        }

        public bool Delete(T entity)
        {
            EntityEntry<T> entityEntry = Table.Remove(entity);
            return entityEntry.State == EntityState.Deleted;
        }

        public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
        {
           var entity = await Table.FindAsync(Guid.Parse(id), cancellationToken);
           
            if(entity == null)
            {
                return false;
            }
            Delete(entity);
            return true;
        }

        public bool DeleteRange(List<T> entities)
        {
            DeleteRange(entities);
            return true;    
        }

        public bool RestoreDeleteAsync(T entities)
        {
            entities.IsDeleted = false;
            entities.DeletedAt = DateTime.MinValue;
            entities.UpdatedAt=DateTime.MinValue;

            Update(entities);
            return true;
        }

        public bool RestoreDeleteRangeAsync(List<T> entities)
        {
           var resilt = entities.Select(entity =>
            {
                entity.IsDeleted = false;
                entity.DeletedAt = DateTime.MinValue;
                entity.UpdatedAt = DateTime.MinValue;
                return entity;
            }).ToList();
            UpdateRange(resilt);
            return true;
        }

        public bool SoftDeleteAsync(T entities)
        {
            entities.IsDeleted = true;
            entities.DeletedAt = DateTime.UtcNow.ToLocalTime();
            entities.UpdatedAt = DateTime.MinValue;
            Update(entities);
            return true;    
        }

        public bool SoftDeleteRangeAsync(List<T> entities)
        {
            var resilt = entities.Select(entity =>
            {
                entity.IsDeleted = true;
                entity.DeletedAt = DateTime.UtcNow.ToLocalTime();
                entity.UpdatedAt = DateTime.MinValue;
                return entity;
            }).ToList(); UpdateRange(resilt);
            return true;
        }

        public bool Update(T entity)
        {
           EntityEntry<T> entityEntry = Table.Update(entity);
            return entityEntry.State == EntityState.Modified;
        }

        public bool UpdateRange(List<T> entities)
        {
            Table.UpdateRange(entities);
            return true;
        }
    }
}
