using EA.Email.Extensions;
using EA.KeyVault;
using EA.Mulesoft.Extensions;
using Microsoft.Extensions.DependencyInjection;
using sisstutot2flexdan.Data;

namespace sisstutot2flexdan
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
        public static IServiceCollection AddProjectServices(this IServiceCollection services)
        {
            services
                .AddTask<DRA1>()
                .AddMulesoft()
                .AddEAFileIO()
                .AddEmail()
                .AddKeyVault()
                .AddTransient<IMulesoftManager, MulesoftManager>()
                .AddTransient<IStudentManager, StudentManager>()
                .AddTransient<ITransformManager, TransformManager>()
                .AddTransient<IntDBContext>()
                .AddTransient<IT2FlexMapper, T2FlexMapper>();
                
            return services;
        }   
    }
}
