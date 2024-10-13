using Microsoft.Extensions.Logging;

namespace CrawlMe.StartUp
{
    public class AppSetting
    {
        private readonly ILogger<AppSetting> _logger;
        public string AzureWebJobsStorage { get; private set; }
        public string ConnectionString { get; private set; }

        public AppSetting(ILogger<AppSetting> logger)
        {
            _logger = logger;

            try
            {
                AzureWebJobsStorage = getStringFromEnv("AzureWebJobsStorage");
                ConnectionString = getStringFromEnv("ConnectionString");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to initialise appsettings {ex.Message}");
                Environment.Exit(1);
            }
        }
        private string getEnv(string key)
        {
            return Environment.GetEnvironmentVariable(key);
        }

        private bool getBoolFromEnv(string key)
        {
            string envValue = getEnv(key);

            if (envValue == null)
            {
                throw new Exception($"Environment variable '{key}' is not set.");
            }
            bool value;
            if (!bool.TryParse(envValue, out value))
            {
                throw new Exception($"Failed to parse the value '{envValue}' for '{key}'. Expected a boolean value.");
            }
            return value;
        }
        private string getStringFromEnv(string key)
        {

            string envValue = getEnv(key);

            if (string.IsNullOrWhiteSpace(envValue))
            {
                throw new ArgumentException($"'{key}' is not set or whitespace.");
            }
            return envValue;
        }
        private List<string> getListFromEnv(string key)
        {

            string envValue = getEnv(key);

            if (string.IsNullOrWhiteSpace(envValue))
            {
                throw new ArgumentException($"'{key}' is not set or whitespace.");
            }
            return envValue.Split(";").Where(s => !string.IsNullOrEmpty(s)).ToList();
        }
        private int getIntFromEnv(string key)
        {
            string envValue = getEnv(key);


            if (envValue == null)
            {
                throw new Exception($"Environment variable '{key}' is not set.");

            }
            int value;
            if (!int.TryParse(envValue, out value))
            {
                throw new Exception($"Failed to parse the value '{envValue}' for '{key}'. Expected a int value.");
            }
            return value;
        }
    }
}
