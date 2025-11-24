using wdstutopncdemog.Services;
using EA.FileIO.Extensions;
using EA.Email.Extensions;
using EA.Mulesoft.Extensions;
using wdstutopncdemog.Services.Translators;
using wdstutopncdemog.Services.Builders;
using wdstutopncdemog.Queries;
using wdstutopncdemog.Services.Writers;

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
		
            .AddScoped<IProcessData, ProcessData>()
			.AddScoped<IDataRetriever, DataRetriever>()

			.AddScoped<ICAPApiService, CAPApiService>()

            .AddScoped<IStudentQuery, StudentQuery>()
            .AddScoped<IStudentOutdatedQuery, StudentOutdatedQuery>()
            .AddScoped<IStudentFutureTermQuery, StudentFutureTermQuery>()    

            .AddScoped<IStudentDemographicsTranslationFactory, DemographicsTranslationFactory>()
            
            .AddScoped<IDemographicsTranslationService, DemographicsTranslationService>()
            .AddScoped<IDemographicsRowBuilder, DemographicsRowBuilder>()
            .AddScoped<IDemographicsFileWriter, DemographicsFileWriter>();

}