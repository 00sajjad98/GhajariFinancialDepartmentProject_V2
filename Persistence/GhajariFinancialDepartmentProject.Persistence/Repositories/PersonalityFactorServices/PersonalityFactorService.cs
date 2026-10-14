using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PersonalityFactorsServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Claims;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerCreditorOrDebtorServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PersonalityFactorServices
{
    public class PersonalityFactorService : IPersonalityFactors
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        private readonly IDapperGenericRepository<SetPersonalityFactor> _setPersonalityFactorDapperyDapperGenericRepository;
        private readonly IDapperGenericRepository<PersonalityFatctors> _personalityFatctorRepository;
        private readonly ICustomerCreditorOrDebtorService _customerCreditorOrDebtorService;
        public PersonalityFactorService(IOptions<ConnectionStringModelForIOC> connectionString, IDapperGenericRepository<SetPersonalityFactor>
            setPersonalityFactorDapperyDapperGenericRepository, IDapperGenericRepository<PersonalityFatctors> personalityFatctorRepository,
            ICustomerCreditorOrDebtorService customerCreditorOrDebtorService)
        {
            _connectionString = connectionString.Value.DefaultConnection;
            _setPersonalityFactorDapperyDapperGenericRepository = setPersonalityFactorDapperyDapperGenericRepository;
            _personalityFatctorRepository = personalityFatctorRepository;
            _customerCreditorOrDebtorService = customerCreditorOrDebtorService;

        }

        public async Task<List<PersonalityFatctors>> GetPersonalityFatctorsAsync(DateTime date)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<PersonalityFatctors>("PersonalityFactorsStoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = date.Date }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<List<PersonalityFactorInternal>> CreatePersonalityFactorDto(List<PersonalityFactorInternal> dtos, List<PiazShops> orders, string peykId , string peykSettlemntId)
        {
            List<SetPersonalityFactor> setPersonalityFactors = await _setPersonalityFactorDapperyDapperGenericRepository.GetAllEntitiesAsync<SetPersonalityFactor>("SetPersonalityFactorStoreProcedure");

            foreach (PersonalityFactorInternal personalityFactorInternal in dtos)
            {
                string personalId = Guid.NewGuid().ToString();
                DynamicParameters dynamicParametersForPersonalityFactors = new DynamicParameters();
                dynamicParametersForPersonalityFactors.Add("@Number_Of_Query", 3);
                dynamicParametersForPersonalityFactors.Add("@Id", personalId);
                dynamicParametersForPersonalityFactors.Add("@DateCreated", DateTime.Now);
                dynamicParametersForPersonalityFactors.Add("@DateModified", DateTime.Now);
                dynamicParametersForPersonalityFactors.Add("@IsHide", "false");
                dynamicParametersForPersonalityFactors.Add("@DateOfHiding", "");
                dynamicParametersForPersonalityFactors.Add("@CreatedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForPersonalityFactors.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForPersonalityFactors.Add("@CustomerId", personalityFactorInternal.CustomerId);
                dynamicParametersForPersonalityFactors.Add("@SepidzId", personalityFactorInternal.PiazshopCode);
                dynamicParametersForPersonalityFactors.Add("@CustomerName", personalityFactorInternal.CustomerName);
                dynamicParametersForPersonalityFactors.Add("@Price", Convert.ToInt64(personalityFactorInternal.Price.Replace(",", "")));
                dynamicParametersForPersonalityFactors.Add("@PeykId", peykId);
                dynamicParametersForPersonalityFactors.Add("@ReceptionId", "99884117-7a0e-4ff1-9cba-1eb0951d4be7");

                if (setPersonalityFactors.Any(e => e.CustomerId == personalityFactorInternal.CustomerId))
                {
                    dynamicParametersForPersonalityFactors.Add("@FirstExtraProperty", "1");
                }

                else if (personalityFactorInternal.CustomerId == 39114.ToString() || 
                         personalityFactorInternal.CustomerId == 54193.ToString() || personalityFactorInternal.CustomerId == 56883.ToString() ||personalityFactorInternal.CustomerId == 60201.ToString() || personalityFactorInternal.CustomerId == 60202.ToString())
                {
                    dynamicParametersForPersonalityFactors.Add("@FirstExtraProperty", "1");
                }
                await _personalityFatctorRepository.InsertEntityAsync("PersonalityFactorsStoreProcedure", dynamicParametersForPersonalityFactors);
                await _customerCreditorOrDebtorService.CreateCustomerCreditorOrDebtor(personalityFactorInternal, peykId,
                    peykSettlemntId, personalId);
            }

            return dtos;
        }

        public async Task<List<PersonalityFactorInternal>> UpdatePersonalityFactorDto(List<PersonalityFactorInternal> dtos, List<PiazShops> orders, string peykId, string peykSettlemntId)
        {
            List<SetPersonalityFactor> setPersonalityFactors = await _setPersonalityFactorDapperyDapperGenericRepository.GetAllEntitiesAsync<SetPersonalityFactor>("SetPersonalityFactorStoreProcedure");

            foreach (PersonalityFactorInternal personalityFactorInternal in dtos)
            {
                PersonalityFatctors factor =
                    await _personalityFatctorRepository.GetEntityByIdAsync<PersonalityFatctors>("PersonalityFactorsStoreProcedure",
                        personalityFactorInternal.PersonalityId);
                DynamicParameters dynamicParametersForPersonalityFactors = new DynamicParameters();
                dynamicParametersForPersonalityFactors.Add("@Number_Of_Query", 4);
                dynamicParametersForPersonalityFactors.Add("@Id", factor.Id);
                dynamicParametersForPersonalityFactors.Add("@DateCreated", factor.DateCreated);
                dynamicParametersForPersonalityFactors.Add("@DateModified", DateTime.Now);
                dynamicParametersForPersonalityFactors.Add("@IsHide", "false");
                dynamicParametersForPersonalityFactors.Add("@DateOfHiding", "");
                dynamicParametersForPersonalityFactors.Add("@CreatedDataBy", factor.CreatedDataBy);
                dynamicParametersForPersonalityFactors.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForPersonalityFactors.Add("@CustomerId", personalityFactorInternal.CustomerId);
                dynamicParametersForPersonalityFactors.Add("@SepidzId", personalityFactorInternal.PiazshopCode);
                dynamicParametersForPersonalityFactors.Add("@CustomerName", personalityFactorInternal.CustomerName);
                dynamicParametersForPersonalityFactors.Add("@Price", Convert.ToInt64(personalityFactorInternal.Price.Replace(",", "")));
                dynamicParametersForPersonalityFactors.Add("@PeykId", peykId);
                dynamicParametersForPersonalityFactors.Add("@ReceptionId", "99884117-7a0e-4ff1-9cba-1eb0951d4be7");

                if (setPersonalityFactors.Any(e => e.CustomerId == personalityFactorInternal.CustomerId))
                {
                    dynamicParametersForPersonalityFactors.Add("@FirstExtraProperty", "1");
                }

                else if (personalityFactorInternal.CustomerId == 39114.ToString() ||
                         personalityFactorInternal.CustomerId == 54193.ToString() || personalityFactorInternal.CustomerId == 56883.ToString() || personalityFactorInternal.CustomerId == 60201.ToString() || personalityFactorInternal.CustomerId == 60202.ToString())
                {
                    dynamicParametersForPersonalityFactors.Add("@FirstExtraProperty", "1");
                }
                await _personalityFatctorRepository.UpdateEntityAsync("PersonalityFactorsStoreProcedure", dynamicParametersForPersonalityFactors);
                await _customerCreditorOrDebtorService.UpdateCustomerCreditorOrDebtor(personalityFactorInternal, peykId, peykSettlemntId, factor.Id);
            }
            return dtos;
        }
    }
}
