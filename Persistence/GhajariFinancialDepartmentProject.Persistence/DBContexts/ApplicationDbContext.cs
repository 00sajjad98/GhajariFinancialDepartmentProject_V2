using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GhajariFinancialDepartmentProject.Persistence.DBContexts
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<IdentityUserRole<Guid>>().HasKey(p => new { p.UserId, p.RoleId });

            builder.Entity<DepositPayment>()
                .HasOne(c => c.Peyk)
                .WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull);

            builder.Entity<NotCounted>()
                .HasOne(c => c.Peyk)
                .WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull);

            builder.Entity<PeykSettlement>()
                .HasOne(c => c.Peyk)
                .WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull);


            builder.Entity<OnlinePayment>()
                .HasOne(c => c.Peyk)
                .WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull);


            builder.Entity<PermissionDetail>()
                .HasOne(c => c.ParentIDForeignKey)
                .WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull);

            base.OnModelCreating(builder);

            builder.Entity<IdentityUserRole<Guid>>().HasKey(p => new { p.UserId, p.RoleId });
        }

        #region DbSets

        public virtual DbSet<AdadAval> AdadAvals { get; set; }
        public virtual DbSet<CashDeskClose> CashDeskCloses { get; set; }
        public virtual DbSet<CustomerDebtPayment> CustomerDebtPayments { get; set; }
        public virtual DbSet<CustomerDebtRecive> CustomerDebtRecives { get; set; }
        public virtual DbSet<DepositPayment> DepositPayments { get; set; }
        public virtual DbSet<NotCounted> NotCounteds { get; set; }
        public virtual DbSet<OnlinePayment> OnlinePayments { get; set; }
        public virtual DbSet<Permission> Permissions { get; set; }
        public virtual DbSet<PermissionConnectedTogether> PermissionConnectedTogethers { get; set; }
        public virtual DbSet<PermissionDetail> PermissionDetails { get; set; }
        public virtual DbSet<Peyk> Peyks { get; set; }
        public virtual DbSet<PeykSettlement> PeykSettlements { get; set; }
        public virtual DbSet<ReceivceOrPayMoney> ReceivceOrPayMonies { get; set; }
        public virtual DbSet<UserPermission> UserPermissions { get; set; }
        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<PersonalityFatctors> PersonalityFatctors { get; set; }
        public virtual DbSet<PeykBuySomething> PeykBuySomethings { get; set; }
        public virtual DbSet<PeykDebtRecive> PeykDebtRecives { get; set; }
        public virtual DbSet<PeykDebtPayment> PeykDebtPayments { get; set; }
        public virtual DbSet<PeykCreditorOrDebtor> PeykCreditorOrDebtors { get; set; }
        public virtual DbSet<DepositPayment2> DepositPayment2 { get; set; }
        public virtual DbSet<CustomerCreditorOrDebtor> CustomerCreditorOrDebtors { get; set; }
        public virtual DbSet<Kadri> Kadris { get; set; }
        public virtual DbSet<TodayChash> TodayChashes { get; set; }
        public virtual DbSet<ZoodpazSales> ZoodpazSales { get; set; }
        public virtual DbSet<DescriptionOfCashDesk> DescriptionOfCashDesk { get; set; }
        public virtual DbSet<ReturnDeposit> ReturnDeposits { get; set; }
        public virtual DbSet<PeykRightsHistory> PeykRightsHistories { get; set; }
        public virtual DbSet<SetPersonalityFactor> SetPersonalityFactors{ get; set; }

        #endregion

    }
}
