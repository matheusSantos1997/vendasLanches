using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using vendasLanches.API.Middlewares;
using vendasLanches.Application.Configurations;
using vendasLanches.CrossCutting.Configurations;
using vendasLanches.Infrastructure.Data.Configurations;
using vendasLanches.Infrastructure.Data.Interfaces;

namespace vendasLanches.API.Configurations
{
    public static class DependencyInjectionExtensions
    {
        private static IConfiguration _configuration = null!;

        public static IServiceCollection AddAPI(this IServiceCollection services, IConfiguration configuration)
        {
            _configuration = configuration;
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddCrossCutting(_configuration);
            services.AddApplication(_configuration);
            services.AddInfrastructureData(_configuration);
            services.AddControllers().AddNewtonsoftJson();

            return services;
        }

        private static IMvcBuilder AddNewtonsoftJson(this IMvcBuilder builder)
        {
            builder.AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                options.SerializerSettings.Converters.Add(new StringEnumConverter());
            });

            return builder;
        }

        private static WebApplication UseAPIMiddlewares(this WebApplication app)
        {
            app.UseMiddleware<ExceptionMiddleware>();
            return app;
        }

        public static WebApplication UseAPI(this WebApplication app, IConfiguration configuration)
        {
            _configuration = configuration;

            app.UseAPIMiddlewares();
            app.UseHttpsRedirection();
            app.UseAuthorization();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            var wwwrootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            if (!Directory.Exists(wwwrootPath))
            {
                Directory.CreateDirectory(wwwrootPath);
            }

            app.UseStaticFiles();

            app.UseRouting();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.MapControllers();

            return app;
        }

    }
}