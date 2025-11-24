using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Providers;
using EA.Mulesoft.Services;
using EA.Mulesoft.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace EA.Mulesoft.Extensions
{
    public static class MulesoftExtensionMethods
    {
        public static IServiceCollection AddMulesoft(this IServiceCollection services)
        {
            services.AddMemoryCache();
            services.AddKeyVault();

            services.AddHttpClient("muleClient", client => { client.Timeout = System.TimeSpan.FromMilliseconds(600000); }); //10 minutes
            services.AddHttpClient("authClient");
            services.AddSingleton<ICorrelationIdManager, CorrelationIdManager>();
            services
                .AddTransient<ITokenFactory, TokenFactory>()
                .AddTransient<IConfigurationWrapper, ConfigurationWrapper>()
                .AddTransient<IMemoryCacheWrapper, MemoryCacheWrapper>()
                .AddTransient<IMulesoftConfigurationProvider, MulesoftConfigurationProvider>()

                /*
                 * willisj: Make loggers specific to the interface doing the logging rather than a vague [LoggerFactory] logger instance.
                 * BEGIN loggers for service interfaces and implementations
                 */
                .AddTransient<IAuthorizationService, AuthorizationService>()
                .AddTransient<ILoggerWrapper<IAuthorizationService>, LoggerWrapper<IAuthorizationService>>()
                .AddTransient<ILoggerWrapper<IHttpService>, LoggerWrapper<IHttpService>>()
                .AddTransient<IAcademicAffiliateService, AcademicAffiliateService>()
                .AddTransient<ILoggerWrapper<IAcademicAffiliateService>, LoggerWrapper<IAcademicAffiliateService>>()
                .AddTransient<IAcademicAppointeeService, AcademicAppointeeService>()
                .AddTransient<ILoggerWrapper<IAcademicAppointeeService>, LoggerWrapper<IAcademicAppointeeService>>()
                .AddTransient<IAcademicUnitService, AcademicUnitService>()
                .AddTransient<ILoggerWrapper<IAcademicUnitService>, LoggerWrapper<IAcademicUnitService>>()

                .AddTransient<IAcademicCoursesService, AcademicCoursesService>()
                .AddTransient<ILoggerWrapper<IAcademicCoursesService>, LoggerWrapper<IAcademicCoursesService>>()

                .AddTransient<IAcademicPeriodsService, AcademicPeriodsService>()
                .AddTransient<ILoggerWrapper<IAcademicPeriodsService>, LoggerWrapper<IAcademicPeriodsService>>()

                .AddTransient<IAcademicSectionsService, AcademicSectionsService>()
                .AddTransient<ILoggerWrapper<IAcademicSectionsService>, LoggerWrapper<IAcademicSectionsService>>()

                .AddTransient<IFinancialService, FinancialService>()
                .AddTransient<ILoggerWrapper<IFinancialService>, LoggerWrapper<IFinancialService>>()
                .AddTransient<ILocationService, LocationService>()
                .AddTransient<ILoggerWrapper<ILocationService>, LoggerWrapper<ILocationService>>()
                .AddTransient<IOrganizationService, OrganizationService>()
                .AddTransient<ILoggerWrapper<IOrganizationService>, LoggerWrapper<IOrganizationService>>()
                .AddTransient<IPersonService, PersonService>()
                .AddTransient<ILoggerWrapper<IPersonService>, LoggerWrapper<IPersonService>>()
                .AddTransient<ISupplierService, SupplierService>()
                .AddTransient<ILoggerWrapper<ISupplierService>, LoggerWrapper<ISupplierService>>()
                .AddTransient<IStudentService, StudentService>()
                .AddTransient<ILoggerWrapper<IStudentService>, LoggerWrapper<IStudentService>>()
                .AddTransient<IStudentServiceV2, StudentServiceV2>()
                .AddTransient<ILoggerWrapper<IStudentServiceV2>, LoggerWrapper<IStudentServiceV2>>()
                .AddTransient<IWorkerService, WorkerService>()
                .AddTransient<ILoggerWrapper<IWorkerService>, LoggerWrapper<IWorkerService>>()
                .AddTransient<IAthleticTeamService, AthleticTeamService>()
                .AddTransient<ILoggerWrapper<IAthleticTeamService>, LoggerWrapper<IAthleticTeamService>>()
                .AddTransient<IAcademicProgramService, AcademicProgramService>()
                .AddTransient<ILoggerWrapper<IAcademicProgramService>, LoggerWrapper<IAcademicProgramService>>()
                .AddTransient<IBadgeMasterService, BadgeMasterService>()
                .AddTransient<ILoggerWrapper<IBadgeMasterService>, LoggerWrapper<IBadgeMasterService>>()
                /* willisj: END loggers */

                .AddTransient<IHttpClientWrapper, HttpClientWrapper>()

                .AddTransient<IAcademicCoursesOptionsValidator, AcademicCoursesOptionsValidator>()
                .AddTransient<IAcademicCoursesProvider, AcademicCoursesProvider>()
                .AddTransient<IAcademicCoursesHttpService, AcademicCoursesHttpService>()
                .AddTransient<IAcademicCoursesRequestFactory, AcademicCoursesRequestFactory>()
                .AddTransient<IAcademicCoursesQueryStringHelper, AcademicCoursesQueryStringHelper>()

                .AddTransient<IAcademicPeriodsOptionsValidator, AcademicPeriodsOptionsValidator>()
                .AddTransient<IAcademicPeriodsProvider, AcademicPeriodsProvider>()
                .AddTransient<IAcademicPeriodsHttpService, AcademicPeriodsHttpService>()
                .AddTransient<IAcademicPeriodsRequestFactory, AcademicPeriodsRequestFactory>()
                .AddTransient<IAcademicPeriodsQueryStringHelper, AcademicPeriodsQueryStringHelper>()

                .AddTransient<IAcademicSectionsOptionsValidator, AcademicSectionsOptionsValidator>()
                .AddTransient<IAcademicSectionsProvider, AcademicSectionsProvider>()
                .AddTransient<IAcademicSectionsHttpService, AcademicSectionsHttpService>()
                .AddTransient<IAcademicSectionsRequestFactory, AcademicSectionsRequestFactory>()
                .AddTransient<IAcademicSectionsQueryStringHelper, AcademicSectionsQueryStringHelper>()

                .AddTransient<ISupplierOptionsValidator, SupplierOptionsValidator>()
                .AddTransient<ISupplierProvider, SupplierProvider>()
                .AddTransient<ISupplierHttpService, SupplierHttpService>()
                .AddTransient<ISupplierRequestFactory, SupplierRequestFactory>()
                .AddTransient<ISupplierQueryStringHelper, SupplierQueryStringHelper>()

                .AddTransient<IStudentOptionsValidator, StudentOptionsValidator>()
                .AddTransient<IStudentProvider, StudentProvider>()
                .AddTransient<IStudentHttpService, StudentHttpService>()
                .AddTransient<IStudentRequestFactory, StudentRequestFactory>()
                .AddTransient<IStudentQueryStringHelper, StudentQueryStringHelper>()

                .AddTransient<IStudentOptionsValidatorV2, StudentOptionsValidatorV2>()
                .AddTransient<IStudentProviderV2, StudentProviderV2>()
                .AddTransient<IStudentHttpServiceV2, StudentHttpServiceV2>()
                .AddTransient<IStudentRequestFactoryV2, StudentRequestFactoryV2>()
                .AddTransient<IStudentQueryStringHelperV2, StudentQueryStringHelperV2>()

                .AddTransient<IWorkerOptionsValidator, WorkerOptionsValidator>()
                .AddTransient<IWorkerProvider, WorkerProvider>()
                .AddTransient<IWorkerHttpService, WorkerHttpService>()
                .AddTransient<IWorkerRequestFactory, WorkerRequestFactory>()
                .AddTransient<IWorkerQueryStringHelper, WorkerQueryStringHelper>()

                .AddTransient<IAcademicAffiliateProvider, AcademicAffiliateProvider>()
                .AddTransient<IAcademicAffiliateHttpService, AcademicAffiliateHttpService>()
                .AddTransient<IAcademicAffiliateRequestFactory, AcademicAffiliateRequestFactory>()

                .AddTransient<IAcademicAppointeeOptionsValidator, AcademicAppointeeOptionsValidator>()
                .AddTransient<IAcademicAppointeeProvider, AcademicAppointeeProvider>()
                .AddTransient<IAcademicAppointeeHttpService, AcademicAppointeeHttpService>()
                .AddTransient<IAcademicAppointeeRequestFactory, AcademicAppointeeRequestFactory>()
                .AddTransient<IAcademicAppointeeQueryStringHelper, AcademicAppointeeQueryStringHelper>()

                .AddTransient<IAcademicUnitProvider, AcademicUnitProvider>()
                .AddTransient<IAcademicUnitHttpService, AcademicUnitHttpService>()
                .AddTransient<IAcademicUnitRequestFactory, AcademicUnitRequestFactory>()
                .AddTransient<IAcademicUnitQueryStringHelper, AcademicUnitQueryStringHelper>()

                .AddTransient<IFinancialOptionsValidator, FinancialOptionsValidator>()
                .AddTransient<IFinancialProvider, FinancialProvider>()
                .AddTransient<IFinancialHttpService, FinancialHttpService>()
                .AddTransient<IFinancialRequestFactory, FinancialRequestFactory>()
                .AddTransient<IFinancialQueryStringHelper, FinancialQueryStringHelper>()

                .AddTransient<ILocationOptionsValidator, LocationOptionsValidator>()
                .AddTransient<ILocationProvider, LocationProvider>()
                .AddTransient<ILocationHttpService, LocationHttpService>()
                .AddTransient<ILocationRequestFactory, LocationRequestFactory>()
                .AddTransient<ILocationsQueryStringHelper, LocationsQueryStringHelper>()

                .AddTransient<IOrganizationOptionsValidator, OrganizationOptionsValidator>()
                .AddTransient<IOrganizationProvider, OrganizationProvider>()
                .AddTransient<IOrganizationHttpService, OrganizationHttpService>()
                .AddTransient<IOrganizationRequestFactory, OrganizationRequestFactory>()
                .AddTransient<IOrganizationQueryStringHelper, OrganizationQueryStringHelper>()

                .AddTransient<IPersonOptionsValidator, PersonOptionsValidator>()
                .AddTransient<IPersonProvider, PersonProvider>()
                .AddTransient<IPersonHttpService, PersonHttpService>()
                .AddTransient<IPersonIdsRequestFactory, PersonIdsRequestFactory>()
                .AddTransient<IPersonIdQueryStringHelper, PersonIdQueryStringHelper>()

                .AddTransient<IAthleticTeamOptionsValidator, AthleticTeamOptionsValidator>()
                .AddTransient<IAthleticTeamProvider, AthleticTeamProvider>()
                .AddTransient<IAthleticTeamHttpService, AthleticTeamHttpService>()
                .AddTransient<IAthleticTeamRequestFactory, AthleticTeamRequestFactory>()
                .AddTransient<IAthleticTeamQueryStringHelper, AthleticTeamQueryStringHelper>()

                .AddTransient<IAcademicProgramOptionsValidator, AcademicProgramOptionsValidator>()
                .AddTransient<IAcademicProgramProvider, AcademicProgramProvider>()
                .AddTransient<IAcademicProgramHttpService, AcademicProgramHttpService>()
                .AddTransient<IAcademicProgramRequestFactory, AcademicProgramRequestFactory>()
                .AddTransient<IAcademicProgramQueryStringHelper, AcademicProgramQueryStringHelper>()

                .AddTransient<IBadgeMasterOptionsValidator, BadgeMasterOptionsValidator>()
                .AddTransient<IBadgeMasterProvider, BadgeMasterProvider>()
                .AddTransient<IBadgeMasterHttpService, BadgeMasterHttpService>()
                .AddTransient<IBadgeMasterRequestFactory, BadgeMasterRequestFactory>()
                .AddTransient<IBadgeMasterQueryStringHelper, BadgeMasterQueryStringHelper>()

                .AddTransient<IBaseQueryStringHelper, BaseQueryStringHelper>();

            return services;
        }
    }
}
