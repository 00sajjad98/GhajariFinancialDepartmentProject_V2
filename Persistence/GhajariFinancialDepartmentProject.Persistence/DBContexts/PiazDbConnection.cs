using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;
using Microsoft.EntityFrameworkCore;

namespace GhajariFinancialDepartmentProject.Persistence.DBContexts
{
    public class PiazDbConnection : DbContext
    {
        public PiazDbConnection(DbContextOptions<PiazDbConnection> options) : base(options)
        {

        }
        #region DbSets
        public virtual DbSet<PiazDelivers> Delivers { get; set; }

        #endregion
    }
}
