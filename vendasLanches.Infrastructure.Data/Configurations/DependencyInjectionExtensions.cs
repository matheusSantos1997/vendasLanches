using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using vendasLanches.Application.Interfaces;
using vendasLanches.Domain.Interfaces.Repositories;
using vendasLanches.Infrastructure.Data.Connection;
using vendasLanches.Infrastructure.Data.Context;
using vendasLanches.Infrastructure.Data.Interceptors;
using vendasLanches.Infrastructure.Data.Repositories;

namespace vendasLanches.Infrastructure.Data.Configurations
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddInfrastructureData(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddInterceptors();
            services.AddDbContext<AppDbContext>();
            services.RunMigrations(configuration);
            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
            services.AddRepositoriesFromAssemblies();
            services.AddQueriesFromAssemblies();

            return services;
        }

        private static IServiceCollection AddInterceptors(this IServiceCollection services)
        {
            services.AddScoped<BaseModelInterceptor>();
            services.AddScoped<SoftDeleteInterceptor>();
            return services;
        }

        private static IServiceCollection RunMigrations(this IServiceCollection services, IConfiguration configuration)
        {
            var runMigrations = configuration.GetValue<bool>("RunMigrations");
            using var serviceProvider = services.BuildServiceProvider();
            using var coreDbContext = serviceProvider.GetRequiredService<AppDbContext>();
            if (runMigrations)
            {
                coreDbContext.Database.Migrate();
            }
            return services;
        }

        private static IServiceCollection AddRepositoriesFromAssemblies(this IServiceCollection services)
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
            {
                var repositoryTypes = assembly
                                        .GetTypes()
                                        .Where(t => t.IsClass && !t.IsAbstract &&
                                        t.IsGenericType == false &&
                                        t.BaseType != null &&
                                        t.BaseType.IsGenericType &&
                                        t.BaseType.GetGenericTypeDefinition() == typeof(RepositoryBase<>))
                                        .ToList();
                foreach (var type in repositoryTypes)
                {
                    var repoAssignableType = typeof(IRepository<>).MakeGenericType(type!.BaseType!.GetGenericArguments()[0]);
                    var repoInterface = type
                                        .GetInterfaces()
                                        .First(i => !i.IsGenericType && i.IsAssignableTo(repoAssignableType));
                    services.AddScoped(repoInterface, type);
                }
            }
            return services;
        }

        private static IServiceCollection AddQueriesFromAssemblies(this IServiceCollection services)
        {
            //services.AddScoped<IGetUserQuery, GetUserQuery>();
            services.AddScoped<ConnectionFactory>();
            
            return services;
        }


        
    }
}