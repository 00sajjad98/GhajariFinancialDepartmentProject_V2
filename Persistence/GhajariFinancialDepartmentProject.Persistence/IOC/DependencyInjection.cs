using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.AdadAvalService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.BuySomethingServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CashDeskService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerCreditorOrDebtorServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerDebtPaymentServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerDebtReciveService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.Deposit;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DepositPaymentServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DescriptionOfCashDeskServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.ExtraDepositServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.KadriServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PayOrReciveMoneyServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PermissionConnectedTogetherService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PermissionDetailServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PersonalityFactorsServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtorOrCreditorServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtPaymentServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtReciveServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykSettlementService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.ReturnDepositService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.SetPersonalityFactorServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.TodayCashServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.UserPermissionServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.ZoodPazServices;
using GhajariFinancialDepartmentProject.Persistence.DBContexts;
using GhajariFinancialDepartmentProject.Persistence.Repositories.AdadAvalService;
using GhajariFinancialDepartmentProject.Persistence.Repositories.BuySomethingServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.ChashDeskService;
using GhajariFinancialDepartmentProject.Persistence.Repositories.CustomerCreditorOrDebtorServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.CustomerDebtPayment;
using GhajariFinancialDepartmentProject.Persistence.Repositories.CustomerDebtReciveServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.Deposit;
using GhajariFinancialDepartmentProject.Persistence.Repositories.DepositPaymentServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.DescriptionOfCashDeskServiecs;
using GhajariFinancialDepartmentProject.Persistence.Repositories.ExtraDepositServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.KadriServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.PayOrReciveMoneyServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.PermissionConnectedTogetherServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.PermissionDetailServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.PersonalityFactorServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.PeykDebtorOrCreditorServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.PeykDebtPaymentServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.PeykDebtReciveServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.PeykServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.PeykSettlementService;
using GhajariFinancialDepartmentProject.Persistence.Repositories.PiazServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.ReturnDepositServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.SetPersonalityFactorServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.TodayCashServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.UserPermissionServices;
using GhajariFinancialDepartmentProject.Persistence.Repositories.ZoodPazServices;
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

            services.AddScoped<IAdadAvalService, AdadAvalService>();
            services.AddScoped<IChashDeskService, ChashDeskService>();
            services.AddScoped<IDepositPaymentService, DepositPaymentService>();
            services.AddScoped<IKadriService, KadriService>();
            services.AddScoped<IPayOrReciveMoneyService, PayOrReciveMoneyService>();
            services.AddScoped<IPermissionConnectedTogetherService, PermissionConnectedTogetherService>();
            services.AddScoped<IPermissionDetailService, PermissionDetailService>();
            services.AddScoped<IPeykDebtorOrCreditor, PeykDebtorOrCreditor>();
            services.AddScoped<IPeykSettlementService, PeykSettlementService>();
            services.AddScoped<ICustomerFromPiazService, CustomerFromPiazService>();
            services.AddScoped<IDeliverersService, DeliverersService>();
            services.AddScoped<IOrdersFromPiazService, OrdersFromPiazService>();
            services.AddScoped<IUserPermissionService, UserPermissionService>();
            services.AddScoped<IDepositService, DepositService>();
            services.AddScoped<IPersonalityFactors, PersonalityFactorService>();
            services.AddScoped<ICustomerDebtReciveService, CustomerDebtReciveService>();
            services.AddScoped<IPeykService, PeykService>();
            services.AddScoped<ISetPersonalityFactorService, SetPersonalityFactorService>();
            services.AddScoped<ICustomerCreditorOrDebtorService, CustomerCreditorOrDebtorService>();
            services.AddScoped<IPeykDebtPaymentService, PeykDebtPaymentService>();
            services.AddScoped<IPeykDebtReciveService, PeykDebtReciveService>();
            services.AddScoped<IExtraDepositService, ExtraDepositService>();
            services.AddScoped<IReturnDepositServices, RetrunDepositService>();
            services.AddScoped<IZoodPazService, ZoodpazService>();
            services.AddScoped<IBuySomethingServices, BuySomethingService>();
            services.AddScoped<ICustomerDebtPaymentService, CustomerDebtPaymentService>();
            services.AddScoped<IDescriptionOfCashDeskServices, DescriptionOfCashDeskServices>();
            services.AddScoped<ITodayCashServices, TodayCashServices>();

            return services;
        }
    }
}
