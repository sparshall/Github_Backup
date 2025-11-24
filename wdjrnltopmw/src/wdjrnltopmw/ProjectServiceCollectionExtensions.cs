using EA.Email.Extensions;
using EA.PMWeb.Core;
using Microsoft.Extensions.DependencyInjection;
using wdjrnltopmw.Data;

namespace wdjrnltopmw
{
    public static class ProjectServiceCollectionExtensions
    {
        public static IServiceCollection AddProjectServices(this IServiceCollection services) =>
            services
             .AddEmail()
             .AddEAFileIO()
             .AddPMWebClient()
             .AddTransient<IPMWebManager, PMWebManager>()
             .AddTransient<IIntegrationDatabaseWrapper, IntegrationDatabaseWrapper>()
             .AddTask<DRA1>()
             .AddSingleton<IEmailActions, EmailActions>();
    }
}
