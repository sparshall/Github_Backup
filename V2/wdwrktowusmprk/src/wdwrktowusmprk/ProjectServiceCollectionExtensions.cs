using EA.Email.Extensions;
using EA.Mulesoft.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace wdwrktowusmprk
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
                .AddMulesoft()
                .AddEAFileIO()
                .AddEmail()
                .AddTransient<IMulesoftManager, MulesoftManager>()
                .AddTransient<IIntegrationDatabaseWrapper, IntegrationDatabaseWrapper>()
                .AddTask<DRA1>();
    }
}
