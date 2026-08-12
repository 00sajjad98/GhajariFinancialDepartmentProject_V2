using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Infrastructure.Services.AlertServices;
using GhajariFinancialDepartmentProject.Infrastructure.Services.DateTimeConverterServices;
using GhajariFinancialDepartmentProject.Infrastructure.Services.ImageUploadService;
using GhajariFinancialDepartmentProject.Infrastructure.Services.PhoneNumberServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GhajariFinancialDepartmentProject.Infrastructure.IOC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IAlertService,AlertService>();
            services.AddScoped<IDateTimeConverterService,DateTimeConverterService>();
            services.AddScoped<IImageUploadService,ImageUploadService>();
            services.AddScoped<IPhoneNumberService,PhoneNumberService>();
            return services;
        }
    }
}
