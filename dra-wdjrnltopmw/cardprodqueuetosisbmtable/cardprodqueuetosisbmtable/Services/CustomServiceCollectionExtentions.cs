using cardprodqueuetosisbmtable.Services;
using EA.FileIO.Extensions;
using EA.Email.Extensions;
//using EA.Mulesoft.Extensions;

public static class CustomServiceCollectionExtensions
{
    /// <summary>
    /// <see cref="IServiceCollection"/> extension methods add project services.
    /// </summary>
    /// <remarks>
    /// AddSingleton - Only one instance is ever created and returned.
    /// AddScoped - A new instance is created and returned for each request/response cycle.
    /// AddTransient - A new instance is created and returned each time.
    /// </remarks>
    public static IServiceCollection AddProjectServices(this IServiceCollection services) =>
        services
            //.AddEAFileIO()
            .AddEmail()
            //.AddMulesoft()
            // TODO: Singletons?
            .AddSingleton<IProcessData, ProcessData>()
            .AddSingleton<IManageQueue, ManageQueue>()
            .AddSingleton<IBadgeMasterReplicationService,BadgeMasterReplicationService>()
            ;
}