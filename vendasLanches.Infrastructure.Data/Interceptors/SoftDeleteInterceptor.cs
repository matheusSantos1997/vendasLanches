using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using vendasLanches.Domain.Interfaces;

namespace vendasLanches.Infrastructure.Data.Interceptors
{
    public class SoftDeleteInterceptor : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null)
            {
                return base.SavingChangesAsync(eventData, result, cancellationToken);
            }

            var softDeleteEntries = eventData.Context.ChangeTracker
                                    .Entries<ISoftDelete>()
                                    .Where(e => e.State == EntityState.Deleted);
            foreach (var entry in softDeleteEntries)
            {
                entry.Property(nameof(ISoftDelete.IsDeleted)).CurrentValue = true;
                entry.State = EntityState.Modified;
            }
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}