using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using vendasLanches.Domain.Models.Generics;
using vendasLanches.Infrastructure.Data.Interfaces;

namespace vendasLanches.Infrastructure.Data.Interceptors
{
    public class BaseModelInterceptor(
        ICurrentUserService currentUser
    ) : SaveChangesInterceptor
    {
        private readonly ICurrentUserService _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, 
            InterceptionResult<int> result, 
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null)
            {
                return base.SavingChangesAsync(eventData, result, cancellationToken);
            }

            var baseModelEntries = eventData.Context.ChangeTracker.Entries<BaseModel>();

            foreach (var entry in baseModelEntries)
            {
                if (entry.State is EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.CreatedBy = string.IsNullOrWhiteSpace(_currentUser.Name) 
                                ? "Unknown" : _currentUser.Name;
                }

                if (entry.State is EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedBy = string.IsNullOrWhiteSpace(_currentUser.Name) 
                                ? "Unknown" : _currentUser.Name;
                }

                if (entry.State is EntityState.Deleted)
                {
                    entry.Entity.DeletedAt = DateTime.UtcNow;
                    entry.Entity.DeletedBy = string.IsNullOrWhiteSpace(_currentUser.Name) 
                                ? "Unknown" : _currentUser.Name;   
                }
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}