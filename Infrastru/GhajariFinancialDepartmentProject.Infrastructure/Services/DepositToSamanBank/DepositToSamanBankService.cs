using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.Deposit;
using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Infrastructure.Services.DepositToSamanBank
{
    public class DepositToSamanBankService : IDepositToSamanBankService
    {
        private readonly IDepositService _depositService;

        public DepositToSamanBankService(IDepositService depositService)
        {
            _depositService = depositService;
        }

        public async Task<List<DepositPayment>> GetTodayDepositToSamanBank() => await _depositService.GetAllTodaysDepositToSamanBank();
        public async Task<List<DepositPayment2>> GetTodayDeposit2SamanBank() => await _depositService.GetAllTodaysDeposit2SamanBank();
        public async Task<List<DepositToSamanBankDto>> CreateDepositToSamanBankDto(List<Peyk> peyks)
        {
            List<DepositPayment> listOfDepositPayments = await GetTodayDepositToSamanBank();
            List<DepositPayment2> listOfDepositPayments2 = await GetTodayDeposit2SamanBank();
            List<DepositToSamanBankDto> depositToSamanBankDto = new List<DepositToSamanBankDto>();

            for (int i = 0; i < listOfDepositPayments.Count; i++)
            {
                var peyk = peyks.Where(e => e.SepidzId == listOfDepositPayments[i].SepidzId).ToList();

                depositToSamanBankDto.Add(new DepositToSamanBankDto()
                {
                    Counter = i + 1,
                    CustomerName = listOfDepositPayments[i].CustomerName,
                    PeykName = peyk.First().Name,
                    Amount = (listOfDepositPayments[i].ThirdExtraProperty != "0") ? Convert.ToInt64(listOfDepositPayments[i].ThirdExtraProperty) : Convert.ToInt64(listOfDepositPayments[i].AmountPayment),
                    IsSamanBank = listOfDepositPayments[i].IsDepositedToSamanBank
                });

            }

            for (int i = 0; i < listOfDepositPayments2.Count; i++)
            {
                depositToSamanBankDto.Add(new DepositToSamanBankDto()
                {
                    Counter = depositToSamanBankDto.Count + 1,
                    CustomerName = listOfDepositPayments2[i].Description,
                    PeykName = "",
                    Amount = listOfDepositPayments2[i].Amount,
                    IsSamanBank = listOfDepositPayments2[i].IsDepositToSamanBank
                });
            }

            return depositToSamanBankDto;

        }
        public long TotalDepositToSamanBank(List<DepositToSamanBankDto> depositToSamanBankDtos) => depositToSamanBankDtos.Sum(e => e.Amount);

    }
}
