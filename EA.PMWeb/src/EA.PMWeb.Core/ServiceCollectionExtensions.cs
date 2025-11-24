using System.Net.Http.Headers;
using AutoMapper;
using EA.KeyVault;
using EA.PMWeb.Core.Mappers;
using EA.PMWeb.Core.ViewModels;
using FluentValidation;
using EA.PMWeb.Core;
using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EA.PMWeb.Core.ViewModels.Location.svc;

namespace EA.PMWeb.Core
{
    public static class EATaskServiceCollectionExtensions
    {
        public static IServiceCollection AddPMWebClient(this IServiceCollection services)
        {
            
            services.AddHttpClient("pmWeb", x =>
            {
                x.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }).AddHttpMessageHandler<PMWebDelegatingHandler>();

            // Auto Mapper Configurations
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
            });

            IMapper mapper = mappingConfig.CreateMapper();
            services.AddSingleton(mapper);
            services.AddKeyVault();

            return services
                .AddTransient<IPMWebProvider, PMWebProvider>()
                .AddTransient<IPMWebService, PMWebService>()
                .AddTransient<IPMWebClientWrapper, PMWebClientWrapper>()
                .AddTransient<IHttpClientWrapper, HttpClientWrapper>()
                .AddTransient<ILoggerWrapper, LoggerWrapper>()
                .AddTransient<IOptionsProvider, OptionsProvider>()
                .AddTransient<IPMWebRequestValidator, IpmWebRequestValidator>()
                .AddTransient<IConfigurationWrapper, ConfigurationWrapper>()
                .AddTransient<IValidator<CompanyViewModel>, CompanyViewModelValidator>()
                .AddTransient<IValidator<APPaymentViewModel>, APPaymentViewModelValidator>()
                .AddTransient<IValidator<JournalEntryViewModel>, JournalEntryViewModelValidator>()
                .AddTransient<IValidator<BuildingInfoViewModel>, BuildingEntryViewModelValidator>()
                .AddTransient<IValidator<FloorInfoViewModel>, FloorEntryViewModelValidator>()
                .AddTransient<PMWebDelegatingHandler>();
        }
    }
}
