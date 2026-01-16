using System.Data;
using System.Data.SqlClient;
using AIStoSQLWriter_v2.Configuration;

namespace AIStoSQLWriter_v2.Patterns.Repository
{
    /// <summary>
    /// SQL Server repository implementation
    /// </summary>
    public class SqlRepository : ISqlRepository, IDisposable
    {
        private readonly string _connectionString;
        private SqlConnection? _connection;

        public SqlRepository()
        {
            _connectionString = AppConfiguration.Instance.ConnectionString;
        }

        public SqlRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> TableExistsAsync(string tableName)
        {
            var sanitizedTableName = SanitizeTableName(tableName);
            var query = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @TableName";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TableName", sanitizedTableName);

            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }

        public async Task DropTableIfExistsAsync(string tableName)
        {
            var sanitizedTableName = SanitizeTableName(tableName);
            var query = $"IF EXISTS (SELECT * FROM sysobjects WHERE name='{sanitizedTableName}' AND xtype='U') " +
                       $"DROP TABLE [{sanitizedTableName}];";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(query, connection);
            await command.ExecuteNonQueryAsync();
        }

        public async Task CreateTableAsync(string tableName, DataTable schema)
        {
            var sanitizedTableName = SanitizeTableName(tableName);
            var createTableQuery = $"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='{sanitizedTableName}' AND xtype='U') " +
                                  $"CREATE TABLE [{sanitizedTableName}] (";

            foreach (DataColumn column in schema.Columns)
            {
                string sqlType = GetSqlType(column.DataType);
                createTableQuery += $"[{column.ColumnName}] {sqlType},";
            }

            createTableQuery = createTableQuery.TrimEnd(',') + ");";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(createTableQuery, connection);
            await command.ExecuteNonQueryAsync();
        }

        public async Task<int> BulkInsertAsync(string tableName, DataTable data)
        {
            if (data == null || data.Rows.Count == 0)
                return 0;

            var sanitizedTableName = SanitizeTableName(tableName);

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var bulkCopy = new SqlBulkCopy(connection)
            {
                DestinationTableName = sanitizedTableName
            };

            foreach (DataColumn column in data.Columns)
            {
                bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
            }

            await bulkCopy.WriteToServerAsync(data);
            return data.Rows.Count;
        }

        private static string SanitizeTableName(string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("Table name cannot be null or empty", nameof(tableName));

            return tableName
                .Replace("-", "_")
                .Replace(" ", "_")
                .Replace(".csv", "")
                .Replace(".", "_");
        }

        private static string GetSqlType(Type type)
        {
            return Type.GetTypeCode(type) switch
            {
                TypeCode.Int32 => "INT",
                TypeCode.String => "NVARCHAR(MAX)",
                TypeCode.DateTime => "DATETIME",
                TypeCode.Boolean => "BIT",
                TypeCode.Decimal => "DECIMAL(18, 2)",
                TypeCode.Double => "FLOAT",
                TypeCode.Single => "REAL",
                _ => throw new NotSupportedException($"Type {type.Name} is not supported")
            };
        }

        public void Dispose()
        {
            _connection?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
