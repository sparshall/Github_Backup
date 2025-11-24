using EA.Atrium.Clients;
using EA.Atrium.Services.Person;
using EA.Atrium.Services.System;
using EA.Email.Extensions;
using EA.KeyVault;
using Microsoft.Extensions.DependencyInjection;
using sispeopletoatrium.Data;

namespace sispeopletoatrium
{
    /// <summary>
    /// <see cref="IServiceCollection"/> extension methods add project services.
    /// </summary>
    /// <remarks>
    /// AddSingleton - Only one instance is ever created and returned.
    /// AddScoped - A new instance is created and returned for each request/response cycle.
    /// AddTransient - A new instance is created and returned each time.
    /// </remarks>
    public static class ProjectServiceCollectionExtensions
    {
        public static IServiceCollection AddProjectServices(this IServiceCollection services) =>
            services
                .AddEAFileIO()
                .AddEmail()
                .AddKeyVault()
                .AddTransient<SisDBContext>()
                .AddTransient<IAtriumAPIClient, AtriumAPIClient>()
                .AddTransient<IAtriumSystemService, AtriumSystemService>()
                .AddTransient<IAtriumPersonService, AtriumPersonService>()
                .AddTransient<IProcessData,ProcessData>()
                .AddTask<DRA1>();
    }
}
