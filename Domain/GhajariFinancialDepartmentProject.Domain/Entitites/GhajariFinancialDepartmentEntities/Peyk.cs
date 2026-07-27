using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class Peyk : BaseEntity
    {
        #region Ctor

        public Peyk()
        {
            OnlinePayments = new HashSet<OnlinePayment>();
            DepositPayments = new HashSet<DepositPayment>();
            CustomerDebtPayments = new HashSet<CustomerDebtPayment>();
            CustomerDebtRecives = new HashSet<CustomerDebtRecive>();
            PeykSettlements = new HashSet<PeykSettlement>();
            NotCounteds = new HashSet<NotCounted>();
            PersonalityFatctors = new HashSet<PersonalityFatctors>();
            PeykBuySomethings = new HashSet<PeykBuySomething>();
            PeykDebtPayments = new HashSet<PeykDebtPayment>();
            PeykDebtRecives = new HashSet<PeykDebtRecive>();
            PeykCreditorOrDebtors = new HashSet<PeykCreditorOrDebtor>();
            ZoodpazSalesCollection = new HashSet<ZoodpazSales>();
            ExtraPeykFares = new HashSet<ExtraPeykFare>();
            ReturnDeposits = new HashSet<ReturnDeposit>();
            PeykRightsHistories = new HashSet<PeykRightsHistory>();
        }

        #endregion

        #region Properties

        [Display(Name = "نام راننده")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string Name { get; set; }


        [Display(Name = "کد سپیدز")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public int SepidzId { get; set; }


        [Display(Name = "شماره تلفن همراه پیک")]
        [DataType(DataType.PhoneNumber)]

        public string? PhoneNumber { get; set; }


        [Display(Name = "در رستوران کار می کند")]
        public bool IsActive { get; set; }


        [Display(Name = "نام عکس پیک شما")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string ImageName { get; set; }

        #endregion

        #region NavigationProperties

        [InverseProperty(nameof(OnlinePayment.Peyk))]
        public virtual ICollection<OnlinePayment> OnlinePayments { get; set; }


        [InverseProperty(nameof(DepositPayment.Peyk))]
        public virtual ICollection<DepositPayment> DepositPayments { get; set; }


        [InverseProperty(nameof(CustomerDebtPayment.Peyk))]
        public virtual ICollection<CustomerDebtPayment> CustomerDebtPayments { get; set; }


        [InverseProperty(nameof(CustomerDebtRecive.Peyk))]
        public virtual ICollection<CustomerDebtRecive> CustomerDebtRecives { get; set; }


        [InverseProperty(nameof(PeykSettlement.Peyk))]
        public virtual ICollection<PeykSettlement> PeykSettlements { get; set; }

        [InverseProperty(nameof(NotCounted.Peyk))]
        public virtual ICollection<NotCounted> NotCounteds { get; set; }

        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.PersonalityFatctors.Peyk))]
        public virtual ICollection<PersonalityFatctors> PersonalityFatctors { get; set; }

        [InverseProperty(nameof(PeykBuySomething.Peyk))]
        public virtual ICollection<PeykBuySomething> PeykBuySomethings { get; set; }

        [InverseProperty(nameof(PeykDebtPayment.Peyk))]
        public virtual ICollection<PeykDebtPayment> PeykDebtPayments { get; set; }

        [InverseProperty(nameof(PeykDebtRecive.Peyk))]
        public virtual ICollection<PeykDebtRecive> PeykDebtRecives { get; set; }

        [InverseProperty(nameof(PeykCreditorOrDebtor.Peyk))]
        public virtual ICollection<PeykCreditorOrDebtor> PeykCreditorOrDebtors { get; set; }

        [InverseProperty(nameof(ZoodpazSales.Peyk))]
        public virtual ICollection<ZoodpazSales> ZoodpazSalesCollection { get; set; }

        [InverseProperty(nameof(ExtraPeykFare.Peyk))]
        public virtual ICollection<ExtraPeykFare> ExtraPeykFares { get; set; }

        [InverseProperty(nameof(ReturnDeposit.Peyk))]

        public virtual ICollection<ReturnDeposit> ReturnDeposits { get; set; }

        [InverseProperty(nameof(PeykRightsHistory.Peyk))]
        public virtual ICollection<PeykRightsHistory> PeykRightsHistories { get; set; }
        #endregion
    }
}
