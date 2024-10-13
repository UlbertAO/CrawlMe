using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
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

        services.AddSingleton<AppSetting>();
        services.AddSingleton(builder =>
        {
            var appSetting = builder.GetRequiredService<AppSetting>();
            return new TableServiceClient(appSetting.ConnectionString);
        });
        services.AddHostedService<TableInitializer>();

        services.AddScoped<IUserServices, UserServices>();
        services.AddScoped<IGeneralService, GeneralService>();


    })
    .Build();

host.Run();
