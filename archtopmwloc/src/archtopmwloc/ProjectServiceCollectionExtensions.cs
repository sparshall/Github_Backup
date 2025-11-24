using EA.Email.Extensions;
using EA.Mulesoft.Extensions;
using EA.PMWeb.Core;
using Microsoft.Extensions.DependencyInjection;

namespace archtopmwloc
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
                .AddEmail()
                .AddEAFileIO()
                .AddMulesoft()
                .AddPMWebClient()
                .AddTransient<ILocationManager, LocationManager>()
                .AddTransient<IPMWebManager, PMWebManager>()
                .AddTransient<IIntegrationDatabaseWrapper, IntegrationDatabaseWrapper>()
                .AddTask<DRA1>();
    }
}
