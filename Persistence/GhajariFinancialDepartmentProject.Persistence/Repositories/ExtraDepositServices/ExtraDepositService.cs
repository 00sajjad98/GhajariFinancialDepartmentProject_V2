using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.Deposit;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.ExtraDepositServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using GhajariFinancialDepartmentProject.Persistence.StoreProcedures.Deposit2StoreProcedure;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.ExtraDepositServices
{
    public class ExtraDepositService : IExtraDepositService
    {
        private readonly IDepositService _depositService;
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public ExtraDepositService(IDepositService depositService, IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _depositService = depositService;
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public async Task CreateExteraDeposit(List<ExtraDepositInternal> dtos)
        {
            int counter = 0;

            foreach (ExtraDepositInternal extraDepositInternal in dtos)
            {
                Deposit2toSamanBankDto dto = new Deposit2toSamanBankDto()
                {
                    Amount = extraDepositInternal.ExtraDeposit_Amount[counter].Replace(",", ""),
                    CustomerId = Convert.ToInt32(extraDepositInternal.ExtraDeposit_CustomerId[counter]),
                    IsDepositToSamanBank = true,
                    Description = "اضافه واریزی مشتری",
                };
                await _depositService.CreateDeposit2Dto(dto);
                counter += 1;
            }
        }

        public async Task UpdateExteraDeposit(List<ExtraDepositInternal> dtos)
        {
            int counter = 0;

            foreach (ExtraDepositInternal extraDepositInternal in dtos)
            {
                DepositPayment2 model = findDepositPaymentByCustomerId(extraDepositInternal.ExtraDeposit_CustomerId[counter]);

                Deposit2toSamanBankDto dto = new Deposit2toSamanBankDto()
                {
                    Amount = extraDepositInternal.ExtraDeposit_Amount[counter].Replace(",", ""),
                    CustomerId = Convert.ToInt32(extraDepositInternal.ExtraDeposit_CustomerId[counter]),
                    IsDepositToSamanBank = true,
                    Description = "اضافه واریزی مشتری",
                    DepoId = model.Id
                };
                await _depositService.EditDeposit2Dto(dto);
                counter += 1;
            }
        }

        private DepositPayment2 findDepositPaymentByCustomerId(string customerId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<DepositPayment2>("Deposit2StoreProcedure", param: new { @Number_Of_Query = 7, @CustomerId = customerId }, commandType: CommandType.StoredProcedure).Result.Single();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
