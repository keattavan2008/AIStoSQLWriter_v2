namespace AIStoSQLWriter_v2.Configuration
{
    /// <summary>
    /// Singleton pattern for application configuration management
    /// </summary>
    public sealed class AppConfiguration
    {
        private static AppConfiguration? _instance;
        private static readonly object _lock = new object();

        private AppConfiguration() { }

        public static AppConfiguration Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new AppConfiguration();
                        }
                    }
                }
                return _instance;
            }
        }

        public string DataApiUrl { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public string SqlServer { get; set; } = string.Empty;
        public string Database { get; set; } = string.Empty;
        public string ConnectionString => $"Server={SqlServer};Database={Database};Trusted_Connection=True;";
        public string DataSource { get; set; } = string.Empty;
        public int WaitingTimeInMinutesForLiveData { get; set; } = 3;

        public void UpdateConfiguration(string dataApiUrl, string sqlServer, string database, string dataSource)
        {
            DataApiUrl = dataApiUrl.TrimEnd('/');
            SqlServer = sqlServer;
            Database = database;
            DataSource = dataSource;
        }

        public void SetAccessToken(string token)
        {
            AccessToken = token;
        }

        public void ClearAccessToken()
        {
            AccessToken = string.Empty;
        }
    }
}
