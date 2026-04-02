using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using vendasLanches.Application.Interfaces;
using vendasLanches.Domain.Models;
using vendasLanches.Infrastructure.Data.Interceptors;

namespace vendasLanches.Infrastructure.Data.Context
{
    public sealed class AppDbContext(
        DbContextOptions<AppDbContext> options,
        IConfiguration configuration,
        BaseModelInterceptor baseModelInterceptor,
        SoftDeleteInterceptor softDeleteInterceptor
    ) : DbContext(options), IUnitOfWork
    {
        private readonly IConfiguration _configuration = configuration 
                         ?? throw new ArgumentNullException(nameof(configuration));

        private readonly BaseModelInterceptor _baseModelInterceptor = baseModelInterceptor 
                         ?? throw new ArgumentNullException(nameof(baseModelInterceptor));

        private readonly SoftDeleteInterceptor _softDeleteInterceptor = softDeleteInterceptor 
                         ?? throw new ArgumentNullException(nameof(softDeleteInterceptor));
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().Where(e => !e.IsOwned()).SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            

            base.OnModelCreating(modelBuilder);
        }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"), o => o.CommandTimeout(180)).EnableSensitiveDataLogging();
            
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            optionsBuilder.AddInterceptors(
                _baseModelInterceptor,
                _softDeleteInterceptor
            );
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<PurchaseCartItem> PurchaseCartItems { get; set; } = null!;

        public async Task<bool> CommitAsync(CancellationToken cancellationToken = default)
        {
            return await SaveChangesAsync(cancellationToken) > 0;
        }

        public Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            return Database.BeginTransactionAsync(cancellationToken);
        }

        public Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            return Database.CommitTransactionAsync(cancellationToken);
        }

        public Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            return Database.RollbackTransactionAsync(cancellationToken);
        }
    }
}