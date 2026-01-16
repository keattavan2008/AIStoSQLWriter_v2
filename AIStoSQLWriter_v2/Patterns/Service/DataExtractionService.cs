using System.Data;
using System.Text.Json;
using AVEVA.IntegrationService.DataAPI.SDK.ApiClient;
using AIStoSQLWriter_v2.Patterns.Observer;
using AIStoSQLWriter_v2.Patterns.Repository;

namespace AIStoSQLWriter_v2.Patterns.Service
{
    /// <summary>
    /// Service implementation for data extraction
    /// </summary>
    public class DataExtractionService : IDataExtractionService
    {
        private readonly DataApiClient _dataApiClient;
        private readonly ISqlRepository _sqlRepository;
        private readonly ILogger _logger;

        public DataExtractionService(
            DataApiClient dataApiClient,
            ISqlRepository sqlRepository,
            ILogger logger)
        {
            _dataApiClient = dataApiClient ?? throw new ArgumentNullException(nameof(dataApiClient));
            _sqlRepository = sqlRepository ?? throw new ArgumentNullException(nameof(sqlRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<DataTable?> ExtractTableDataAsync(string tableName, string acknowledgementId)
        {
            try
            {
                var config = Configuration.AppConfiguration.Instance;
                var result = await _dataApiClient.GetTableDataByAcknowledgementId(
                    datasourceName: config.DataSource,
                    acknowledgementId: acknowledgementId);

                if (result != null)
                {
                    _logger.LogInfo($"Received {result.Rows.Count} rows for table '{tableName}'");
                    return result;
                }

                _logger.LogWarning($"No data received for table '{tableName}'");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error extracting data for table '{tableName}'", ex);
                return null;
            }
        }

        public async Task<string> GetLatestAcknowledgementAsync(string dataSourceName, string tableName)
        {
            try
            {
                var acks = await _dataApiClient.GetAcknowledgements(dataSourceName);

                var filteredAcks = acks.Where(message =>
                {
                    try
                    {
                        var jsonDoc = JsonDocument.Parse(message.Context);
                        var path = jsonDoc.RootElement.GetProperty("Path").GetString();
                        return path?.Contains($"/Tables('{tableName}')") ?? false;
                    }
                    catch
                    {
                        return false;
                    }
                }).ToList();

                var latestAck = filteredAcks.OrderByDescending(x => x.CreatedTime).FirstOrDefault();
                return latestAck?.AcknowledgementId ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting latest acknowledgement for table '{tableName}'", ex);
                return string.Empty;
            }
        }

        public async Task<List<string>> GetAllTableNamesAsync(string dataSource)
        {
            try
            {
                var baseResult = await _dataApiClient.GetTables(dataSource, liveData: false);
                var tableNames = new List<string>();

                foreach (DataRow row in baseResult.Rows)
                {
                    if (row.ItemArray.Length > 0 && row.ItemArray[0] != null)
                    {
                        tableNames.Add(row.ItemArray[0].ToString() ?? string.Empty);
                    }
                }

                _logger.LogInfo($"Retrieved {tableNames.Count} tables from datasource '{dataSource}'");
                return tableNames;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting table names from datasource '{dataSource}'", ex);
                return new List<string>();
            }
        }

        public async Task<bool> ExtractAndSaveToSqlAsync(string tableName, string acknowledgementId)
        {
            try
            {
                _logger.LogInfo($"Extracting data for table '{tableName}'");

                var dataTable = await ExtractTableDataAsync(tableName, acknowledgementId);
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    _logger.LogWarning($"No data to insert for table '{tableName}'");
                    return false;
                }

                // Drop and recreate table
                await _sqlRepository.DropTableIfExistsAsync(tableName);
                await _sqlRepository.CreateTableAsync(tableName, dataTable);

                // Insert data
                var rowsInserted = await _sqlRepository.BulkInsertAsync(tableName, dataTable);
                _logger.LogInfo($"Successfully inserted {rowsInserted} rows into SQL table '{tableName}'");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error extracting and saving table '{tableName}' to SQL", ex);
                return false;
            }
        }
    }
}
