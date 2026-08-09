using GhajariFinancialDepartmentProject.Persistence.DBContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GhajariFinancialDepartmentProject.Persistence.IOC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(option =>
            {
                option.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddDbContext<PiazDbConnection>(option =>
            {
                option.UseSqlServer(configuration.GetConnectionString("PiazConnection"));
            });

            services.AddDbContext<GhajariSiteDbConnection>(option =>
            {
                option.UseSqlServer(configuration.GetConnectionString("GhajariSiteConnection"));
            });

            return services;
        }
    }
}
