using AVEVA.IntegrationService.DataAPI.SDK.ApiClient;
using AVEVA.IntegrationService.DataAPI.SDK.Event;
using AIStoSQLWriter_v2.Configuration;
using AIStoSQLWriter_v2.Patterns.Authentication;
using AIStoSQLWriter_v2.Patterns.Command;
using AIStoSQLWriter_v2.Patterns.Factory;
using AIStoSQLWriter_v2.Patterns.Observer;
using AIStoSQLWriter_v2.Patterns.Repository;
using AIStoSQLWriter_v2.Patterns.Service;
using AIStoSQLWriter_v2.Helpers;

namespace AIStoSQLWriter_v2
{
    public partial class MainForm : Form
    {
        // Design Pattern Components
        private readonly AppConfiguration _config;
        private IAuthenticationStrategy? _authStrategy;
        private IApiClientFactory _apiClientFactory;
        private DataApiClient? _dataApiClient;
        private HealthCheckClient? _healthCheckClient;
        private ISqlRepository _sqlRepository;
        private IDataExtractionService? _extractionService;
        private ISubscriptionService? _subscriptionService;
        private ILogger _logger;

        public MainForm()
        {
            InitializeComponent();

            // Initialize configuration (Singleton pattern)
            _config = AppConfiguration.Instance;

            // Initialize logger (Observer pattern)
            _logger = new ListBoxLogger(loggerListBox);

            // Initialize repository (Repository pattern)
            _sqlRepository = new SqlRepository();

            // Initialize factory (Factory pattern)
            _apiClientFactory = new ApiClientFactory();

            // Load default values from UI
            LoadConfigurationFromUI();
        }

        private void LoadConfigurationFromUI()
        {
            _config.UpdateConfiguration(
                txtDataAPIUrl.Text,
                txtSQLServer.Text,
                txtDatabase.Text,
                txtDatasource.Text
            );
        }

        private void InitializeServices()
        {
            if (_authStrategy == null)
            {
                _logger.LogError("Authentication strategy not set. Please authenticate first.");
                return;
            }

            LoadConfigurationFromUI();

            // Create API clients using factory (Factory pattern)
            _dataApiClient = _apiClientFactory.CreateDataApiClient(_authStrategy);
            _healthCheckClient = _apiClientFactory.CreateHealthCheckClient(_authStrategy);

            // Initialize services (Service pattern)
            _extractionService = new DataExtractionService(_dataApiClient, _sqlRepository, _logger);
            _subscriptionService = new SubscriptionService(_authStrategy, _logger);

            // Subscribe to subscription service events
            _subscriptionService.MessagePublished += OnSubscriptionMessagePublished;
        }

        private void btnSetToken_Click(object sender, EventArgs e)
        {
            var token = InputBoxHelper.ShowInputBox(prompt: "Enter token:", title: "Access token");
            if (string.IsNullOrEmpty(token) || token == "apan")
            {
                _logger.LogWarning("Invalid or cancelled token input");
                return;
            }

            // Set authentication strategy (Strategy pattern)
            _config.SetAccessToken(token);
            _authStrategy = new TokenAuthenticationStrategy(token);

            InitializeServices();
            _ = CheckDataAPIAsync();
        }

        private void btnNtlmAuth_Click(object sender, EventArgs e)
        {
            // Set NTLM authentication strategy (Strategy pattern)
            _config.ClearAccessToken();
            _authStrategy = new NtlmAuthenticationStrategy();

            InitializeServices();
            _ = CheckDataAPIAsync();
        }

        private async Task CheckDataAPIAsync()
        {
            try
            {
                if (_healthCheckClient == null)
                {
                    _logger.LogError("Health check client not initialized. Please authenticate first.");
                    return;
                }

                var host = _config.DataApiUrl.TrimEnd('/') + "/";
                var apiHealthCheck = await _healthCheckClient.HealthCheckAPI(host);

                if (InvokeRequired)
                {
                    Invoke(new Action(() => UpdateHealthStatus(apiHealthCheck)));
                }
                else
                {
                    UpdateHealthStatus(apiHealthCheck);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error checking Data API health", ex);
                if (InvokeRequired)
                {
                    Invoke(new Action(() =>
                    {
                        labelDataAPIStatus.Text = "Error checking API";
                        labelDataAPIStatus.ForeColor = Color.Red;
                    }));
                }
            }
        }

        private void UpdateHealthStatus(System.Net.HttpStatusCode statusCode)
        {
            if (statusCode == System.Net.HttpStatusCode.OK)
            {
                labelDataAPIStatus.Text = "OK.";
                labelDataAPIStatus.ForeColor = Color.Green;
                _logger.LogInfo("Data API health check: OK");
            }
            else
            {
                labelDataAPIStatus.Text = $"The DATA API is down. Status code: {statusCode}";
                labelDataAPIStatus.ForeColor = Color.Red;
                _logger.LogWarning($"Data API health check failed. Status code: {statusCode}");
            }
        }



        private async void chkSubscribe_CheckedChanged(object sender, EventArgs e)
        {
            if (_subscriptionService == null)
            {
                _logger.LogError("Subscription service not initialized. Please authenticate first.");
                chkSubscribe.Checked = false;
                return;
            }

            LoadConfigurationFromUI();

            if (chkSubscribe.Checked)
            {
                await _subscriptionService.SubscribeAsync(_config.DataSource);
            }
            else
            {
                await _subscriptionService.UnsubscribeAsync(_config.DataSource);
            }
        }


        private void MainForm_Load(object sender, EventArgs e)
        {
            _logger.LogInfo("Application started");
        }

        private async void btnExtract_Click(object sender, EventArgs e)
        {
            if (_extractionService == null)
            {
                _logger.LogError("Extraction service not initialized. Please authenticate first.");
                return;
            }

            var tableName = txtContext.Text.Trim();
            if (string.IsNullOrWhiteSpace(tableName))
            {
                _logger.LogWarning("Table name is required");
                return;
            }

            LoadConfigurationFromUI();

            // Use Command pattern for extraction
            var command = new ExtractTableCommand(_extractionService, tableName);
            if (command.CanExecute())
            {
                await command.ExecuteAsync();
            }
            else
            {
                _logger.LogWarning("Cannot execute extract command. Invalid table name.");
            }
        }

        private async void btnExtractAll_Click(object sender, EventArgs e)
        {
            if (_extractionService == null)
            {
                _logger.LogError("Extraction service not initialized. Please authenticate first.");
                return;
            }

            LoadConfigurationFromUI();

            // Use Command pattern for extracting all tables
            var command = new ExtractAllTablesCommand(_extractionService);
            await command.ExecuteAsync();
        }

        private async void OnSubscriptionMessagePublished(object? sender, PubSubMessageEventArgs e)
        {
            if (e.PubSubMessage.Context == null || _extractionService == null)
                return;

            var tableName = TableNameExtractor.ExtractTableName(e.PubSubMessage.Context);
            if (string.IsNullOrWhiteSpace(tableName))
            {
                _logger.LogWarning("Could not extract table name from message context");
                return;
            }

            _logger.LogInfo($"PubSub client received message for {e.PubSubMessage.Datasource}, table {tableName}");

            try
            {
                await _extractionService.ExtractAndSaveToSqlAsync(
                    tableName,
                    e.PubSubMessage.AcknowledgementId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error processing subscription message for table '{tableName}'", ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            loggerListBox.Items.Clear();
            _logger.LogInfo("Log cleared");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Cleanup resources
            _subscriptionService?.Dispose();
            _sqlRepository?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
