using wdstutowusmfusion.Services;
using EA.FileIO.Extensions;
using EA.Email.Extensions;
using wdstutowusmfusion.Services.Interfaces;
using EA.Mulesoft.Extensions;
using wdstutowusmfusion.Queries;
using wdstutowusmfusion.Data;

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
            .AddEAFileIO()
            .AddEmail()
            .AddMulesoft()
            .AddScoped<IDemographicsTransformer, DemographicsTransformer>()
            .AddScoped<IStudentQuery, StudentQuery>()
            .AddScoped<IDemographicsRowBuilder, DemographicsRowBuilder>()
            .AddScoped<IProcessData, ProcessData>()
            .AddScoped<IStudentIdsToBuildQuery, StudentIdsToBuildQuery>()
            .AddScoped<IActiveStudentIdsQuery, ActiveStudentIdsQuery>()
            .AddScoped<IStudentLastActiveTable, StudentLastActiveTable>();
}
