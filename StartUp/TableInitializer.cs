using Azure.Data.Tables;
using CrawlMe.Controllers;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrawlMe.StartUp
{
    public class TableInitializer : IHostedService
    {
        private readonly TableServiceClient _tableServiceClient;
        private readonly ILogger<TableInitializer> _logger;


        public TableInitializer(TableServiceClient tableServiceClient, ILogger<TableInitializer> logger)
        {
            _tableServiceClient = tableServiceClient;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            string[] tableNames = Enum.GetNames(typeof(TableName));

            foreach (var tableName in tableNames)
            {
                var tableClient = _tableServiceClient.GetTableClient(tableName);
                try
                {
                    await tableClient.CreateIfNotExistsAsync(cancellationToken);

                }
                catch (Exception ex)
                {
                    _logger.LogError($"Something went wrong while initializing table {tableName}");
                }
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            // Perform any necessary cleanup if needed
            return Task.CompletedTask;
        }
    }
}
