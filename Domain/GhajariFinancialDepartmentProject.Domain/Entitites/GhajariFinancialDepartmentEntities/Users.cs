using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class Users : IdentityUser
    {
        #region Ctor

        public Users()
        {
            UserPermissions = new HashSet<UserPermission>();
            PeykSettlements = new HashSet<PeykSettlement>();
            NotCounteds = new HashSet<NotCounted>();
            PersonalityFatctors = new HashSet<PersonalityFatctors>();
            PeykCreditorOrDebtors = new HashSet<PeykCreditorOrDebtor>();
            DepositPayment2 = new HashSet<DepositPayment2>();
        }

        #endregion

        #region Properties

        [Display(Name = "نام")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string FirstName { get; set; }


        [Display(Name = "نام خانوادگی")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string lastName { get; set; }


        [Display(Name = "فعال است؟")]
        public bool IsActive { get; set; }


        [Display(Name = "شغل")]
        [MaxLength(250, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string JobName { get; set; }


        [Display(Name = "شرح شغل")]
        [MaxLength(250, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string AboutUser { get; set; }


        [Display(Name = "عکس کاربر")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string ImageName { get; set; }


        [Display(Name = "تاریخ ایجاد")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public DateTime DateCreated { get; set; }


        [Display(Name = "تاریخ آخرین تغییر")]
        public DateTime DateModified { get; set; }


        [Display(Name = "حذف شده؟")]
        public bool IsHide { get; set; }


        [Display(Name = "تاریخ حذف")]
        public DateTime DateOfHiding { get; set; }


        [Display(Name = "ایجاد شد توسط")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string CreatedDataBy { get; set; }


        [Display(Name = "تغییر یافت توسط")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string ModifiedDataBy { get; set; }

        #region Unnecessary Properties

        public virtual string? FirstExtraProperty { get; set; }

        public virtual string? SecondExtraProperty { get; set; }

        public virtual string? ThirdExtraProperty { get; set; }

        public virtual string? FourthExtraProperty { get; set; }

        public virtual string? FifthExtraProperty { get; set; }

        #endregion

        #endregion

        #region NavigationProperties

        [InverseProperty(nameof(UserPermission.User))]
        public virtual ICollection<UserPermission> UserPermissions { get; set; }

        [InverseProperty(nameof(PeykSettlement.User))]
        public virtual ICollection<PeykSettlement> PeykSettlements { get; set; }

        [InverseProperty(nameof(NotCounted.Users))]
        public virtual ICollection<NotCounted> NotCounteds { get; set; }

        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.PersonalityFatctors.Reception))]
        public virtual ICollection<PersonalityFatctors> PersonalityFatctors { get; set; }

        [InverseProperty(nameof(PeykCreditorOrDebtor.User))]
        public virtual ICollection<PeykCreditorOrDebtor> PeykCreditorOrDebtors { get; set; }

        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.DepositPayment2.User))]
        public virtual ICollection<DepositPayment2> DepositPayment2 { get; set; }

        #endregion
    }
}
