using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Netflix.Catalog.Functions.Services;

var host = new HostBuilder()
    .ConfigureAppConfiguration(builder =>
    {
        builder.AddJsonFile("local.settings.json", optional: true, reloadOnChange: true)
               .AddEnvironmentVariables();
    })
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices((context, services) =>
    {
        var config = context.Configuration;
        var sqlConn = config["SqlConnectionString"] ?? throw new Exception("SqlConnectionString missing");
        var blobConn = config["BlobStorageConnectionString"] ?? throw new Exception("BlobStorageConnectionString missing");
        var container = config["BlobContainerName"] ?? "capas";

        services.AddSingleton(new SqlService(sqlConn));
        services.AddSingleton(new BlobService(blobConn, container));
    })
    .Build();

host.Run();
