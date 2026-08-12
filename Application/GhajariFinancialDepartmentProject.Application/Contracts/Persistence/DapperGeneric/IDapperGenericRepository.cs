using GhajariFinancialDepartmentProject.Domain.Entitites.Common;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric
{
    public interface IDapperGenericRepository<T> where T : BaseEntity
    {
        #region NormalMethods

        #region GetData

        List<T> GetAllEntities<T>(string storeProcedureName);
        T GetEntityById<T>(string storeProcedureName, string id);

        #endregion

        #region CreateData

        void InsertEntity(string storeProcedureName, object parameter);

        #endregion

        #region UpdateData

        void UpdateEntity(string storeProcedureName, object parameter);

        #endregion

        #region RemoveDate

        void DeleteEntityById(string storeProcedureName, string id);

        #endregion

        #endregion

        #region AsyncMethods

        #region GetData

        Task<List<T>> GetAllEntitiesAsync<T>(string storeProcedureName);
        Task<T> GetEntityByIdAsync<T>(string storeProcedureName, string id);

        #endregion

        #region CreateData

        Task InsertEntityAsync(string storeProcedureName, object parameter);

        #endregion

        #region UpdateData

        Task UpdateEntityAsync(string storeProcedureName, object parameter);

        #endregion

        #region DeleteData

        Task DeleteEntityByIdAsync(string storeProcedureName, string id);

        #endregion

        #endregion
    }
}
