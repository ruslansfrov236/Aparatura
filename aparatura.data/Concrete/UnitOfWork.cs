using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.Concrete
{
    public sealed class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
    {
        public async ValueTask DisposeAsync()
            => await context.DisposeAsync();
 
        public IReadRepository<T> GetReadRepository<T>() where T : BaseEntity
            => new ReadRepository<T>(context);

        
        public IWriteRepository<T> GetWriteRepository<T>() where T : BaseEntity
            => new WriteRepository<T>(context);

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => await context.SaveChangesAsync(cancellationToken);

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
            => await context.Database.BeginTransactionAsync(cancellationToken);

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
            => await context.Database.CommitTransactionAsync(cancellationToken);

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (context.Database.CurrentTransaction != null)
            {
                await context.Database.CurrentTransaction.RollbackAsync(cancellationToken);
            }
        }
    }
}