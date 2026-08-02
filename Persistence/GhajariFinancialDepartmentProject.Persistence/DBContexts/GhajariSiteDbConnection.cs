using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariSite;
using Microsoft.EntityFrameworkCore;

namespace GhajariFinancialDepartmentProject.Persistence.DBContexts
{
    public class GhajariSiteDbConnection : DbContext
    {
        public GhajariSiteDbConnection(DbContextOptions<GhajariSiteDbConnection> options) : base(options)
        {

        }
        #region DbSets

        public virtual DbSet<DelivererInDates> DelivererSepidzs { get; set; }
        public virtual DbSet<Deliverers> Deliverers { get; set; } 
        #endregion

    }
}
