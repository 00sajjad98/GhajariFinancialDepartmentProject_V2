using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.BuySomethingServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Claims;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.BuySomethingServices
{
    public class BuySomethingService : IBuySomethingServices
    {
        private readonly IDapperGenericRepository<PeykBuySomething> _repository;
        private readonly IDateTimeConverterService _dateTimeConverterService;
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public BuySomethingService(IDapperGenericRepository<PeykBuySomething> repository, IDateTimeConverterService dateTimeConverterService , IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
            _repository = repository;
            _dateTimeConverterService = dateTimeConverterService;
        }

        public async Task CreatePeykBuySomething(BuySomethingbByPeykInternal dto,string peykId, string peykSettlementId)
        {
            int counter = 0;

            foreach (string amount in dto.BuySomethingbByPeyk_Amount)
            {
                DynamicParameters dynamicParametersForBuySomething = new DynamicParameters();
                dynamicParametersForBuySomething.Add("@Number_Of_Query", 3);
                dynamicParametersForBuySomething.Add("@Id", Guid.NewGuid().ToString());
                dynamicParametersForBuySomething.Add("@DateCreated", DateTime.Now);
                dynamicParametersForBuySomething.Add("@DateModified", DateTime.Now);
                dynamicParametersForBuySomething.Add("@IsHide", "false");
                dynamicParametersForBuySomething.Add("@DateOfHiding", "");
                dynamicParametersForBuySomething.Add("@CreatedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForBuySomething.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForBuySomething.Add("@PeykId", peykId);
                dynamicParametersForBuySomething.Add("@PeykSettlementId", peykSettlementId);
                dynamicParametersForBuySomething.Add("@Amount", Convert.ToInt64(dto.BuySomethingbByPeyk_Amount[counter].Replace(",", "")));
                dynamicParametersForBuySomething.Add("@PersianDate", _dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now));
                dynamicParametersForBuySomething.Add("@Description", dto.BuySomethingbByPeyk_Description[counter]);
                await _repository.InsertEntityAsync("PeykBuySomethingStoreProcedure", dynamicParametersForBuySomething);
                counter += 1;
            }
        }

        public async Task UpdatePeykBuySomething(BuySomethingbByPeykInternal dto, string peykId, string peykSettlementId)
        {
            int counter = 0;

            foreach (string amount in dto.BuySomethingbByPeyk_Amount)
            {
                PeykBuySomething peykBuySomething = await FindByPeykId(peykId, peykSettlementId);
                DynamicParameters dynamicParametersForBuySomething = new DynamicParameters();
                dynamicParametersForBuySomething.Add("@Number_Of_Query", 4);
                dynamicParametersForBuySomething.Add("@Id", peykBuySomething.Id);
                dynamicParametersForBuySomething.Add("@DateCreated", peykBuySomething.DateCreated);
                dynamicParametersForBuySomething.Add("@DateModified", DateTime.Now);
                dynamicParametersForBuySomething.Add("@IsHide", "false");
                dynamicParametersForBuySomething.Add("@DateOfHiding", "");
                dynamicParametersForBuySomething.Add("@CreatedDataBy", peykBuySomething.CreatedDataBy);
                dynamicParametersForBuySomething.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForBuySomething.Add("@PeykId", peykId);
                dynamicParametersForBuySomething.Add("@PeykSettlementId", peykSettlementId);
                dynamicParametersForBuySomething.Add("@Amount", Convert.ToInt64(dto.BuySomethingbByPeyk_Amount[counter].Replace(",", "")));
                dynamicParametersForBuySomething.Add("@PersianDate", _dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now));
                dynamicParametersForBuySomething.Add("@Description", dto.BuySomethingbByPeyk_Description[counter]);
                await _repository.UpdateEntityAsync("PeykBuySomethingStoreProcedure", dynamicParametersForBuySomething);
                counter += 1;
            }
        }

        private async Task<PeykBuySomething> FindByPeykId(string peykId, string peykSettlementId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                  return DbConnection.QueryAsync<PeykBuySomething>("PeykBuySomethingStoreProcedure", param: new
                  {
                      @Number_Of_Query = 6,
                      @PeyId = peykId,
                      @PeykSettlementId = peykSettlementId
                  }, commandType: CommandType.StoredProcedure).Result.Single();
                   
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
