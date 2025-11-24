using EA.Email.Extensions;
using EA.Maximo.Extensions;
using EA.Mulesoft.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace maxispisdtowd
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
                .AddMaximo()
                .AddEAFileIO()
                .AddEmail()
                .AddMulesoft()
                .AddTransient<IIntegrationDatabaseWrapper, IntegrationDatabaseWrapper>()
                .AddTransient<IMaximoService, MaximoService>()
                .AddTransient<IMulesoftService, MulesoftService>()
                .AddTask<DRA1>();
    }
}
