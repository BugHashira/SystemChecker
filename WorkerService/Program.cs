using WorkerService.Services;

IHost host = Host.CreateDefaultBuilder(args)
    .UseWindowsService(options =>
    {
        options.ServiceName = "SystemCheckerService";
    })
    .ConfigureServices(services =>
    {
        services.AddHostedService<SystemCheckService>();
    })
    .Build();

await host.RunAsync();
