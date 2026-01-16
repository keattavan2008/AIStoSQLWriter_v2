using AIStoSQLWriter_v2.Patterns.Service;

namespace AIStoSQLWriter_v2.Patterns.Command
{
    /// <summary>
    /// Command for extracting a single table
    /// </summary>
    public class ExtractTableCommand : ICommand
    {
        private readonly IDataExtractionService _extractionService;
        private readonly string _tableName;

        public ExtractTableCommand(IDataExtractionService extractionService, string tableName)
        {
            _extractionService = extractionService ?? throw new ArgumentNullException(nameof(extractionService));
            _tableName = tableName ?? throw new ArgumentNullException(nameof(tableName));
        }

        public bool CanExecute() => !string.IsNullOrWhiteSpace(_tableName);

        public async Task ExecuteAsync()
        {
            if (!CanExecute()) return;

            var config = Configuration.AppConfiguration.Instance;
            var acknowledgementId = await _extractionService.GetLatestAcknowledgementAsync(
                config.DataSource,
                _tableName);

            if (!string.IsNullOrEmpty(acknowledgementId))
            {
                await _extractionService.ExtractAndSaveToSqlAsync(_tableName, acknowledgementId);
            }
        }
    }
}
