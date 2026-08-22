using Dapper;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Claims;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.KadriServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.Kadri;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.KadriServices
{
    public class KadriService : IKadriService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;
        private readonly IDapperGenericRepository<Kadri> _kadriDapperGenericRepository;

        public KadriService(IOptions<ConnectionStringModelForIOC> connectionString,IDapperGenericRepository<Kadri> kadriDapperGenericRepository)
        {
            _connectionString = connectionString.Value.DefaultConnection;
            _kadriDapperGenericRepository=kadriDapperGenericRepository;
        }


        public async Task<List<Kadri>> GetAllKadrisForThisDate(DateTime date)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<Kadri>("KadriStoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = DateTime.Now.Date }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<KadriDTO> CreateKadri(KadriDTO kadriDTO)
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
            dynamicParameters.Add("@Description", kadriDTO.DescriptionKadri);
            await _kadriDapperGenericRepository.InsertEntityAsync("KadriStoreProcedure", dynamicParameters);

            return kadriDTO;
        }

        public async Task<KadriDTO> GetKadriById(string id)
        {
            Kadri kadri = await _kadriDapperGenericRepository.GetEntityByIdAsync<Kadri>("KadriStoreProcedure", id);
            KadriDTO kadriDto = new KadriDTO()
            {
                DescriptionKadri = kadri.DescriptionKadri,
                KadriId = kadri.Id
            };
            return kadriDto;
        }

        public async Task<KadriDTO> UpdateKadri(KadriDTO kadriDto)
        {
            Kadri kadri = await _kadriDapperGenericRepository.GetEntityByIdAsync<Kadri>("KadriStoreProcedure", kadriDto.KadriId);
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@Number_Of_Query", 4);
            dynamicParameters.Add("@Id", kadri.Id);
            dynamicParameters.Add("@DateCreated", kadri.DateCreated);
            dynamicParameters.Add("@DateModified", DateTime.Now);
            dynamicParameters.Add("@IsHide", "false");
            dynamicParameters.Add("@DateOfHiding", "");
            dynamicParameters.Add("@CreatedDataBy", kadri.CreatedDataBy);
            dynamicParameters.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParameters.Add("@Description", kadriDto.DescriptionKadri);
            await _kadriDapperGenericRepository.UpdateEntityAsync("KadriStoreProcedure", dynamicParameters);
            return kadriDto;
        }

        public async Task<KadriDTO> DeleteKadriById(KadriDTO kadriDto)
        {
            Kadri kadri = await _kadriDapperGenericRepository.GetEntityByIdAsync<Kadri>("KadriStoreProcedure", kadriDto.KadriId);
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@Number_Of_Query", 4);
            dynamicParameters.Add("@Id", kadri.Id);
            dynamicParameters.Add("@DateCreated", kadri.DateCreated);
            dynamicParameters.Add("@DateModified", DateTime.Now);
            dynamicParameters.Add("@IsHide", "True");
            dynamicParameters.Add("@DateOfHiding", "");
            dynamicParameters.Add("@CreatedDataBy", kadri.CreatedDataBy);
            dynamicParameters.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParameters.Add("@Description", kadriDto.DescriptionKadri);
            await _kadriDapperGenericRepository.UpdateEntityAsync("KadriStoreProcedure", dynamicParameters);
            return kadriDto;
        }
    }
}
