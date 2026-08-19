using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.AdadAvalService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykSettlementService;
using GhajariFinancialDepartmentProject.Domain.DTOs.AdadAval;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Claims;
using System.Security.Principal;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.AdadAvalService
{
    public class AdadAvalService : IAdadAvalService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;
        private readonly IDapperGenericRepository<AdadAval> _adadAvalDapperGenericRepository;
        private readonly IPeykSettlementService _peykSettlementService;


        public AdadAvalService(IOptions<ConnectionStringModelForIOC> connectionString,IDapperGenericRepository<AdadAval> adadAvalDapperGenericRepository,       IPeykSettlementService peykSettlementService)
        {
            _connectionString = connectionString.Value.DefaultConnection;
            _adadAvalDapperGenericRepository = adadAvalDapperGenericRepository;
            _peykSettlementService = peykSettlementService;
        }

        public async Task<AdadAval> GetAdadAvalForToday()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var time = DateTime.Now.ToString("yyyy-MM-dd");
                    return DbConnection.QueryAsync<AdadAval>("AdadAvalStoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = time }, commandType: CommandType.StoredProcedure).Result.FirstOrDefault();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<AdadAvalDto> InsertAdadAval(AdadAvalDto adadAvalDto)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@Number_Of_Query", 3);
            dynamicParameters.Add("@Id", Guid.NewGuid().ToString());
            dynamicParameters.Add("@DateCreated", DateTime.Now);
            dynamicParameters.Add("@DateModified", DateTime.Now);
            dynamicParameters.Add("@IsHide", "false");
            dynamicParameters.Add("@DateOfHiding", "");
            dynamicParameters.Add("@CreatedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParameters.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParameters.Add("@TotalSalesFromSepidz", adadAvalDto.TotalSalesFromSepidz);
            dynamicParameters.Add("@TotalSalesFromSnappFood", adadAvalDto.TotalSalesFromSnappFood);
            dynamicParameters.Add("@TotalSalesFromGhajariWebSite", adadAvalDto.TotalSalesFromGhajariWebSite);
            dynamicParameters.Add("@TotalPeykFare", adadAvalDto.TotalPeykFare);
            dynamicParameters.Add("@TotalSamanBankRecived", adadAvalDto.TotalSamanBankRecived);
            dynamicParameters.Add("@ReceptionPOS", adadAvalDto.ReceptionPOS);
            dynamicParameters.Add("@HozoriPOS", await _peykSettlementService.PeykSettlement("d587c816-d53b-4036-a44b-29a6312485f2"));
            dynamicParameters.Add("@TotalPeykPOS", adadAvalDto.TotalPeykPOS);
            dynamicParameters.Add("@TotalNotCouned", adadAvalDto.TotalNotCouned);
            dynamicParameters.Add("@TotalPeykPOS", adadAvalDto.TotalPeykPOS);
            dynamicParameters.Add("@Result", adadAvalDto.Result);
            dynamicParameters.Add("@FirstPersonalityFactor", adadAvalDto.FirstPersonalityFactor);
            dynamicParameters.Add("@SecondPersonalityFactor", adadAvalDto.SecondPersonalityFactor);
            dynamicParameters.Add("@PersianDate", DateTime.Now.Date);
            await _adadAvalDapperGenericRepository.InsertEntityAsync("AdadAvalStoreProcedure", dynamicParameters);
            return adadAvalDto;
        }

        public async Task<AdadAvalDto> UpdateAdadAval(AdadAvalDto adadAvalDto)
        {
            AdadAval adadAval = await _adadAvalDapperGenericRepository.GetEntityByIdAsync<AdadAval>("AdadAvalStoreProcedure", adadAvalDto.AdadAvalId);

            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@Number_Of_Query", 4);
            dynamicParameters.Add("@Id", adadAval.Id);
            dynamicParameters.Add("@DateCreated", adadAval.DateCreated);
            dynamicParameters.Add("@DateModified", DateTime.Now);
            dynamicParameters.Add("@IsHide", "false");
            dynamicParameters.Add("@DateOfHiding", "");
            dynamicParameters.Add("@CreatedDataBy", adadAval.CreatedDataBy);
            dynamicParameters.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParameters.Add("@TotalSalesFromSepidz", adadAvalDto.TotalSalesFromSepidz);
            dynamicParameters.Add("@TotalSalesFromSnappFood", adadAvalDto.TotalSalesFromSnappFood);
            dynamicParameters.Add("@TotalSalesFromGhajariWebSite", adadAvalDto.TotalSalesFromGhajariWebSite);
            dynamicParameters.Add("@TotalPeykFare", adadAvalDto.TotalPeykFare);
            dynamicParameters.Add("@TotalSamanBankRecived", adadAvalDto.TotalSamanBankRecived);
            dynamicParameters.Add("@ReceptionPOS", adadAvalDto.ReceptionPOS);
            dynamicParameters.Add("@HozoriPOS", await _peykSettlementService.PeykSettlement("d587c816-d53b-4036-a44b-29a6312485f2"));
            dynamicParameters.Add("@TotalPeykPOS", adadAvalDto.TotalPeykPOS);
            dynamicParameters.Add("@TotalNotCouned", adadAvalDto.TotalNotCouned);
            dynamicParameters.Add("@TotalPeykPOS", adadAvalDto.TotalPeykPOS);
            dynamicParameters.Add("@Result", adadAvalDto.Result);
            dynamicParameters.Add("@FirstPersonalityFactor", adadAvalDto.FirstPersonalityFactor);
            dynamicParameters.Add("@SecondPersonalityFactor", adadAvalDto.SecondPersonalityFactor);
            dynamicParameters.Add("@PersianDate", DateTime.Now.Date);
            await _adadAvalDapperGenericRepository.UpdateEntityAsync("AdadAvalStoreProcedure", dynamicParameters);

            return adadAvalDto;
        }
    }
}
