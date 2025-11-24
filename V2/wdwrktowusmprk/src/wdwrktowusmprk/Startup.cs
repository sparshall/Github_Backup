using Boxed.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CorrelationId;
using wdwrktowusmprk.Data;
using Microsoft.EntityFrameworkCore;
using wdwrktowusmprk.Options;
using System.Reflection;

namespace wdwrktowusmprk
{
    public class Startup
    {
        private readonly IConfiguration configuration;
        private readonly IHostingEnvironment hostingEnvironment;
        public readonly Assembly mainAssembly;

        public Startup(IConfiguration configuration, IHostingEnvironment hostingEnvironment)
        {
            this.configuration = configuration;
            this.hostingEnvironment = hostingEnvironment;
            this.mainAssembly = typeof(Startup).GetTypeInfo().Assembly;
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCustomOptions(configuration);

            #region DBContext

            // TODO: If you don't use a database then remove 
            // This is used if you have an integrations database. If you do not use an integrations database then you can remove this an supporting details
            services.AddDbContext<IntDBContext>(options =>
                {
                    options.UseSqlServer(configuration.GetConnectionString("IntegrationConnectionString"));
                });


            #endregion DBContext

            var authOptions = GetAuthOptionsFromConfiguration(services.BuildServiceProvider());

            if (hostingEnvironment.IsDevelopment())
            {
                services
                    .AddCustomIdentityServer(authOptions.ProtectedResourceName);
            }

            services
                .AddCustomIdentityServerAuthentication(authOptions.Authority, authOptions.ProtectedResourceName);

            services
                .AddCorrelationIdFluent()
//                .AddCustomHealthChecks()
                .AddCustomSwagger(authOptions.Authority, authOptions.ProtectedResourceName, mainAssembly)
                .AddCustomVersioning()
                .AddMvcCore()
                    .AddApiExplorer()
                    .AddAuthorization()
                    .AddDataAnnotations()
                    .AddJsonFormatters()
                    .AddCustomJsonOptions(this.hostingEnvironment)
                    .AddCustomCors()
                    .SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

            services.AddMvcCore().AddVersionedApiExplorer();  //https://github.com/Microsoft/aspnet-api-versioning/issues/330
            services
                .AddCustomAuthorizationAndPolicies(authOptions.ProtectedResourceName)
                .AddProjectServices();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder application, IntDBContext _intDBContext)
        {

            #region DBContext-CodeFirstMigrations
            _intDBContext.Database.EnsureCreated();
            #endregion DBContext-CodeFirstMigrations

            var authOptions = GetAuthOptionsFromConfiguration(application.ApplicationServices);

            application
                // Pass a GUID in a X-Correlation-ID HTTP header to set the HttpContext.TraceIdentifier.
                // UpdateTraceIdentifier must be false due to a bug. See https://github.com/aspnet/AspNetCore/issues/5144
                .UseCorrelationId(new CorrelationIdOptions()
                {
                    UseGuidForCorrelationId = true,
                    UpdateTraceIdentifier = false
                })
                .UseIf(
                    this.hostingEnvironment.IsDevelopment(),
                    x => x.UseDeveloperErrorPages())

                .UseIf(
                    this.hostingEnvironment.IsDevelopment(),
                    x => x.UseIdentityServer())
                .UseAuthentication()
                .UseMvc()
                .UseSwagger(
                    options =>
                    {
                        options.PreSerializeFilters.Add((swaggerDoc, httpReq) => swaggerDoc.Host = httpReq.Host.Value);
                    })

                // Architecture Notes:
                // New middleware from the Serilog team to be released in Serilog version 3.0.x
                // The middleware filters out all the normal Microsoft logging noise during a request and response
                // This cuts down on verbostiy quite a bit.
                // Uncomment when avalible.
                // .UseSerilogRequestLogging()
                .UseCustomSwaggerUI(hostingEnvironment, authOptions.ProtectedResourceName, mainAssembly);
        }

        private AuthOptions GetAuthOptionsFromConfiguration(System.IServiceProvider services)
        {
           return services.GetRequiredService<AuthOptions>();
        }
    }
}
