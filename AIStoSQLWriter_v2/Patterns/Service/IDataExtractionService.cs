using System.Data;

namespace AIStoSQLWriter_v2.Patterns.Service
{
    /// <summary>
    /// Service pattern for data extraction business logic
    /// </summary>
    public interface IDataExtractionService
    {
        Task<DataTable?> ExtractTableDataAsync(string tableName, string acknowledgementId);
        Task<string> GetLatestAcknowledgementAsync(string dataSourceName, string tableName);
        Task<List<string>> GetAllTableNamesAsync(string dataSource);
        Task<bool> ExtractAndSaveToSqlAsync(string tableName, string acknowledgementId);
    }
}
