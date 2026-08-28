using System.Security.Claims;
using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykSettlementService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PeykServices
{
    public class PeykService : IPeykService
    {
        private readonly IOrdersFromPiazService _ordersFromPiazService;
        private readonly IDapperGenericRepository<Peyk> _peykDapperGenericRepository;
        private readonly IPeykSettlementService _peykSettlementService;
        private readonly IDeliverersService _deliverersService;
        public PeykService(IOrdersFromPiazService ordersFromPiazService, IDapperGenericRepository<Peyk> peykDapperGenericRepository, IPeykSettlementService peykSettlementService, IDeliverersService deliverersService)
        {
            _ordersFromPiazService = ordersFromPiazService;
            _peykDapperGenericRepository = peykDapperGenericRepository;
            _peykSettlementService = peykSettlementService;
            _deliverersService = deliverersService;
        }

        public async Task<List<Peyk>> ShowTodayPeyks()
        {
            List<PiazShops> orders = await _ordersFromPiazService.GetAllOrdersForThisDateFromPiazShops(DateTime.Now.Date.ToString());
            List<Peyk> peyks = await _peykDapperGenericRepository.GetAllEntitiesAsync<Peyk>("PeykStoreProcedure");

            List<Peyk> showPeyks = new List<Peyk>();
            foreach (var item in peyks)
            {
                if (orders.Any(e => e.DelivererID == item.SepidzId))
                {
                    if (!showPeyks.Any(e => e.Id == item.Id))
                    {
                        showPeyks.Add(new Peyk
                        {
                            Id = item.Id,
                            CreatedDataBy = item.CreatedDataBy,
                            DateCreated = item.DateCreated,
                            DateModified = item.DateModified,
                            DateOfHiding = item.DateOfHiding,
                            SepidzId = item.SepidzId,
                            PhoneNumber = item.PhoneNumber,
                            Name = item.Name,
                            ImageName = item.ImageName,
                            IsActive = await _peykSettlementService.IsSettlement(item.Id),
                            IsHide = item.IsHide,
                            ModifiedDataBy = item.ModifiedDataBy,

                        });
                    }
                }
            }
            return showPeyks;
        }

        public async Task InsertPeykFromPiaz()
        {
            List<PiazDelivers> piazDeliversList = await _deliverersService.GetAllDeliverersAsync();
            List<Peyk> peyks = await _peykDapperGenericRepository.GetAllEntitiesAsync<Peyk>("PeykStoreProcedure");

            foreach (PiazDelivers piazDeliver in piazDeliversList)
            {
                if (peyks.Any(e => e.SepidzId == piazDeliver.DelivererID) == false)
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
                    dynamicParameters.Add("@Name", piazDeliver.DelivererName);
                    dynamicParameters.Add("@SepidzId", piazDeliver.DelivererID);
                    dynamicParameters.Add("@IsActive", true);
                    dynamicParameters.Add("@PhoneNumber", piazDeliver.PhoneNumber);
                    dynamicParameters.Add("@ImageName", "");
                    await _peykDapperGenericRepository.InsertEntityAsync("PeykStoreProcedure", dynamicParameters);
                }
            }

        }
    }
}
