using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.ZoodPazServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.DTOs.Zoopaz;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Claims;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.ZoodPazServices
{
    public class ZoodpazService : IZoodPazService
    {
        private readonly IDapperGenericRepository<ZoodpazSales> _repository;
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public ZoodpazService(IDapperGenericRepository<ZoodpazSales> repository , IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
            _repository = repository;
        }

        public async Task CreateZoodPazSales(ZoodPazDto zoodPazDto)
        {
            int counter = 0;

            foreach (string amountSale in zoodPazDto.AmountSales)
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
                dynamicParametersForBuySomething.Add("@PeykId", zoodPazDto.PeykId);
                dynamicParametersForBuySomething.Add("@Amount", Convert.ToInt64(amountSale[0].ToString().Replace(",", "")));
                dynamicParametersForBuySomething.Add("@PeykSettlementId", zoodPazDto.PeykSettlementId);
                await _repository.InsertEntityAsync("ZoodpazStoreProcedure", dynamicParametersForBuySomething);
                counter += 1;
            }
        }

        public async Task UpdateZoodPazSales(ZoodPazDto zoodPazDto)
        {
            int counter = 0;

            foreach (string amountSale in zoodPazDto.AmountSales)
            {
                ZoodpazSales zoodpaz = await FindZoodPazByPeykId(zoodPazDto.PeykId, zoodPazDto.PeykSettlementId);
                DynamicParameters dynamicParametersForBuySomething = new DynamicParameters();
                dynamicParametersForBuySomething.Add("@Number_Of_Query", 4);
                dynamicParametersForBuySomething.Add("@Id", zoodpaz.Id);
                dynamicParametersForBuySomething.Add("@DateCreated", zoodpaz.DateCreated);
                dynamicParametersForBuySomething.Add("@DateModified", DateTime.Now);
                dynamicParametersForBuySomething.Add("@IsHide", "false");
                dynamicParametersForBuySomething.Add("@DateOfHiding", "");
                dynamicParametersForBuySomething.Add("@CreatedDataBy", zoodpaz.CreatedDataBy);
                dynamicParametersForBuySomething.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForBuySomething.Add("@PeykId", zoodPazDto.PeykId);
                dynamicParametersForBuySomething.Add("@Amount", Convert.ToInt64(amountSale[0].ToString().Replace(",", "")));
                dynamicParametersForBuySomething.Add("@PeykSettlementId", zoodPazDto.PeykSettlementId);
                await _repository.UpdateEntityAsync("ZoodpazStoreProcedure", dynamicParametersForBuySomething);
                counter += 1;
            }
        }


        private async Task<ZoodpazSales> FindZoodPazByPeykId(string peykId,string peykSettlementId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                   return DbConnection.QueryAsync<ZoodpazSales>("ZoodpazSales", param: new
                   {
                       @Number_Of_Query = 6 ,
                       @PeykId = peykId,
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
