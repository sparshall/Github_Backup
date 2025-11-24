using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using sispeopletoatrium.Options;
using EA.Serilog.Sinks.StaticRolling;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Serilog;

namespace sispeopletoatrium.IntegrationTests.Fixtures
{
    public class CustomWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup>
        where TStartup : class
    {
        public IServiceScope serviceScope;

        protected override void ConfigureClient(HttpClient client) =>
            client.BaseAddress = new Uri("http://localhost");

        protected override TestServer CreateServer(IWebHostBuilder webHostBuilder)
        {
            webHostBuilder
                .ConfigureAppConfiguration(config =>
                    config.Add(new MemoryConfigurationSource()
                    {
                        InitialData = new Dictionary<string, string>
                        {
                            { $"{nameof(AuthOptions)}:{nameof(AuthOptions.Authority)}", "http://localhost" },
                            { $"{nameof(AuthOptions)}:{nameof(AuthOptions.ProtectedResourceName)}", IntegrationTestConstants.IntegrationTestProtectedResourceName },
                        }
                    }));

            webHostBuilder
                .ConfigureServices(
                services =>
                {
                    IdentityModelEventSource.ShowPII = true;
                })
                .ConfigureTestServices(
                services =>
                {
                    var keyFile = File.ReadAllText("./tempkey.rsa");
                    var tempKey = JsonConvert.DeserializeObject<TemporaryRsaKey>(keyFile, new JsonSerializerSettings { ContractResolver = new RsaKeyContractResolver() });

                    var tokenValidationParams = new TokenValidationParameters()
                    {
                        ValidIssuer = "http://localhost",
                        IssuerSigningKey = IdentityServerBuilderExtensionsCrypto.CreateRsaSecurityKey(tempKey.Parameters, tempKey.KeyId),
                        ValidAudience = IntegrationTestConstants.IntegrationTestProtectedResourceName,
                        ValidateLifetime = true
                    };

                    services
                    // Set the new default to Integration for testing.
                    .AddAuthentication(IntegrationTestConstants.IntegrationTestDefaultAuthenticationScheme)
                    // Register a new handler for Integration
                    .AddJwtBearer(IntegrationTestConstants.IntegrationTestDefaultAuthenticationScheme, "Integration Testing Auth Scheme", options =>
                     {
                         options.TokenValidationParameters = tokenValidationParams;
                     });

                    // This is required to initialize the StaticRolling singleton
                    Log.Logger = new LoggerConfiguration()
                        .WriteTo.StaticRolling()
                        .CreateLogger();
                });

            var testServer = base.CreateServer(webHostBuilder);

            return testServer;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                serviceScope?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}