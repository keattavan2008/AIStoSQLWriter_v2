using AIStoSQLWriter_v2.Patterns.Service;

namespace AIStoSQLWriter_v2.Patterns.Command
{
    /// <summary>
    /// Command for extracting all tables
    /// </summary>
    public class ExtractAllTablesCommand : ICommand
    {
        private readonly IDataExtractionService _extractionService;

        public ExtractAllTablesCommand(IDataExtractionService extractionService)
        {
            _extractionService = extractionService ?? throw new ArgumentNullException(nameof(extractionService));
        }

        public bool CanExecute() => true;

        public async Task ExecuteAsync()
        {
            var config = Configuration.AppConfiguration.Instance;
            var tableNames = await _extractionService.GetAllTableNamesAsync(config.DataSource);

            foreach (var tableName in tableNames)
            {
                var acknowledgementId = await _extractionService.GetLatestAcknowledgementAsync(
                    config.DataSource,
                    tableName);

                if (!string.IsNullOrEmpty(acknowledgementId))
                {
                    await _extractionService.ExtractAndSaveToSqlAsync(tableName, acknowledgementId);
                }
            }
        }
    }
}
