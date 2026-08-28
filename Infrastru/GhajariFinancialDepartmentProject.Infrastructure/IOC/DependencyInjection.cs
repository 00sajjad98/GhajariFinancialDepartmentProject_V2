using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Infrastructure.Services.AlertServices;
using GhajariFinancialDepartmentProject.Infrastructure.Services.DateTimeConverterServices;
using GhajariFinancialDepartmentProject.Infrastructure.Services.IAdadAvalService;
using GhajariFinancialDepartmentProject.Infrastructure.Services.ImageUploadService;
using GhajariFinancialDepartmentProject.Infrastructure.Services.OnlineSalesServices;
using GhajariFinancialDepartmentProject.Infrastructure.Services.PersonalityFactorService;
using GhajariFinancialDepartmentProject.Infrastructure.Services.PeykFareServices;
using GhajariFinancialDepartmentProject.Infrastructure.Services.PeykSettlementServices;
using GhajariFinancialDepartmentProject.Infrastructure.Services.PhoneNumberServices;
using GhajariFinancialDepartmentProject.Infrastructure.Services.POSMachinesSerivces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GhajariFinancialDepartmentProject.Infrastructure.IOC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IAlertService, AlertService>();
            services.AddScoped<IDateTimeConverterService, DateTimeConverterService>();
            services.AddScoped<IImageUploadService, ImageUploadService>();
            services.AddScoped<IPhoneNumberService, PhoneNumberService>();
            services.AddScoped<IPOSMachineService, POSMachineServices>();
            services.AddScoped<IOnlineSalesServices, OnlineSalesService>();
            services.AddScoped<IPeykFareService, PeykFareService>();
            services.AddScoped<IAdadAvalServiceInfra, AdadAvalServiceInfra>();
            services.AddScoped<IPersonalityFactorServiceInfra, PersonalityFactorServiceInfra>();
            services.AddScoped<IPeykSettlementServiceInfra, PeykSettlementServiceInfra>();
            return services;
        }
    }
}
