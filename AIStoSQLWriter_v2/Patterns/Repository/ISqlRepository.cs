using System.Data;

namespace AIStoSQLWriter_v2.Patterns.Repository
{
    /// <summary>
    /// Repository pattern for SQL data access
    /// </summary>
    public interface ISqlRepository
    {
        Task<bool> TableExistsAsync(string tableName);
        Task CreateTableAsync(string tableName, DataTable schema);
        Task DropTableIfExistsAsync(string tableName);
        Task<int> BulkInsertAsync(string tableName, DataTable data);
        Task<bool> TestConnectionAsync();
    }
}
