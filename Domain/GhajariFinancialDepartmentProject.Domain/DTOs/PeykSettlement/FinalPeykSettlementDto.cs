namespace GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement
{
    public class FinalPeykSettlementDto
    {
        public string PeykSettlementId { get; set; }
        public string PeykId { get; set; }
        public string TotoalSepidzFactors { get; set; }
        public string Pos { get; set; }
        public string OnlinePayment { get; set; }
        public string DepositPayment { get; set; }
        public string TotalNotCounted { get; set; }
        public string AmountFare { get; set; }
        public int HaveALunch { get; set; }
        public ReciveMoneyInternal ReciveMonies { get; set; }
        public PayMoneyInternal PayMoneis { get; set; }
        public List<PersonalityFactorInternal> PersonalityFactor { get; set; }
        public List<string> SamanBank1 { get; set; }
        public List<string> SamanBank2 { get; set; }
        public string POSName { get; set; }
        public bool getFare { get; set; }
        public string PeykDebtRecive { get; set; }
        public string PeykDebtPayment { get; set; }
        public string PeykTip { get; set; }
        public string OverPay { get; set; }
        public string AmountCash { get; set; }
        public List<string> DeletedVarizi { get; set; }
        public List<CustomerDebtInternal> CustomerDebts { get; set; }
        public List<CustomerCreditorInternal> CustomerCreditors { get; set; }
        public List<string> ZoodpazSalesAmount { get; set; }
        public List<ExtraDepositInternal> ExtraDeposits { get; set; }
        public List<ReturnDepositInternal> ReturnDeposits { get; set; }
        public BuySomethingbByPeykInternal BuySomethingbByPeykInternal { get; set; }
    }

    public class ReciveMoneyInternal
    {
        public List<string> ReviceMoney_Amount { get; set; }
        public List<string> ReviceMoney_CustomerId { get; set; }
        public List<string> ReviceMoney_Description { get; set; }
    }

    public class PayMoneyInternal
    {
        public List<string> PayMoney_Amount { get; set; }
        public List<string> PayMoney_CustomerId { get; set; }
        public List<string> PayMoney_Description { get; set; }
    }

    public class BuySomethingbByPeykInternal
    {
        public List<string> BuySomethingbByPeyk_Amount { get; set; }
        public List<string> BuySomethingbByPeyk_Description { get; set; }
    }

    public class CustomerDebtInternal
    {
        public List<string> CustomerDebt_Amount { get; set; }
        public List<string> CustomerDebt_CustomerId { get; set; }
    }

    public class CustomerCreditorInternal
    {
        public List<string> CustomerCreditor_Amount { get; set; }
        public List<string> CustomerCreditor_CustomerId { get; set; }
    }

    public class ExtraDepositInternal
    {
        public List<string> ExtraDeposit_Amount { get; set; }
        public List<string> ExtraDeposit_CustomerId { get; set; }
    }

    public class ReturnDepositInternal
    {
        public List<string> ReturnDeposit_Amount { get; set; }
        public List<string> ReturnDeposit_CustomerId { get; set; }
    }

    public class PersonalityFactorInternal
    {
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Price { get; set; }
        public int PiazshopCode { get; set; }
        public string PersonalityId { get; set; }
    }
}
