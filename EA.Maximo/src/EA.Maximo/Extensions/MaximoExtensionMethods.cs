using System;
using System.Net.Http;
using EA.KeyVault;
using EA.Maximo.Factories;
using EA.Maximo.Services;
using EA.Maximo.Wrappers;
using Microsoft.Extensions.DependencyInjection;

namespace EA.Maximo.Extensions
{
    public static class MaximoExtensionMethods
    {
        public static IServiceCollection AddMaximo(this IServiceCollection services)
        {
            services.AddMemoryCache();
            services.AddKeyVault();

            services.AddHttpClient(
                        HttpClientWrapper.CLIENT_KEY, 
                        client => { client.Timeout = TimeSpan.FromMinutes(10); }) //;
                 .ConfigureHttpMessageHandlerBuilder((c) => c.PrimaryHandler =
                     new HttpClientHandler()
                     {
                         AllowAutoRedirect = false
                     }
                   );

            services
                .AddTransient<Wrappers.IMemoryCacheWrapper, Wrappers.MemoryCacheWrapper>()
                .AddTransient<IHttpClientWrapper, HttpClientWrapper>()

                .AddTransient<ILoggerWrapper<ISystemInfoService>, LoggerWrapper<ISystemInfoService>>()
                .AddTransient<ISystemInfoRequestFactory, SystemInfoRequestFactory>()
                .AddTransient<ISystemInfoService, SystemInfoService>()

                .AddTransient<IMaximoRequestFactory, MaximoRequestFactory>()

                .AddTransient<ILoggerWrapper<IMaximoMXPersonService>, LoggerWrapper<IMaximoMXPersonService>>()
                .AddTransient<ILoggerWrapper<IMaximoMXglcompService>, LoggerWrapper<IMaximoMXglcompService>>()
                .AddTransient<ILoggerWrapper<IMaximoMXwoService>, LoggerWrapper<IMaximoMXwoService>>()

                .AddTransient<IMaximoMXPersonService, MaximoMXPersonService>()
                .AddTransient<IMaximoMXglcompService, MaximoMXglcompService>()
                .AddTransient<IMaximoMXwoService, MaximoMXwoService>();

            return services;
        }
    }
}
