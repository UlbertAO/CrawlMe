using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Microsoft.Extensions.Azure;
using Azure.Data.Tables;
using CrawlMe.Services.IServices;
using CrawlMe.Services;
using CrawlMe.StartUp;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
        services.AddAutoMapper(typeof(Program));
        services.AddSingleton(builder =>
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionString");
            return new TableServiceClient(connectionString);
        });

        services.AddHostedService<TableInitializer>();
        services.AddScoped<IUserServices, UserServices>();


    })
    .Build();

host.Run();
