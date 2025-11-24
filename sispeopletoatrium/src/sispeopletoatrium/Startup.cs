using System.Reflection;
using Boxed.AspNetCore;
using CorrelationId;
using sispeopletoatrium.Data;
using sispeopletoatrium.Options;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace sispeopletoatrium
{
    public class Startup
    {
        private readonly IConfiguration _configuration;
        private readonly IHostingEnvironment _hostingEnvironment;
        public readonly Assembly _mainAssembly;

        public Startup(IConfiguration configuration, IHostingEnvironment hostingEnvironment)
        {
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _mainAssembly = typeof(Startup).GetTypeInfo().Assembly;
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCustomOptions(_configuration);

            #region DBContext

            // TODO: If you don't use a database then remove 
            // This is used if you have an integrations database. If you do not use an integrations database then you can remove this an supporting details
            services.AddDbContext<IntDBContext>(options =>
            {
                options.UseSqlServer(_configuration.GetConnectionString("IntegrationConnectionString"));
            });

            services.AddDbContext<SisDBContext>(options =>
            {
                options.UseSqlServer(_configuration.GetConnectionString("StudentInformationConnectionString"));
            });


            #endregion

            var authOptions = GetAuthOptionsFromConfiguration(services.BuildServiceProvider());

            if (_hostingEnvironment.IsDevelopment())
            {
                services
                    .AddCustomIdentityServer(authOptions.ProtectedResourceName);
            }

            services
                .AddCustomIdentityServerAuthentication(authOptions.Authority, authOptions.ProtectedResourceName);

            services
                .AddCorrelationIdFluent()
                //.AddCustomHealthChecks()
                .AddCustomSwagger(authOptions.Authority, authOptions.ProtectedResourceName, _mainAssembly)
                .AddCustomVersioning()
                .AddMvcCore()
                    .AddApiExplorer()
                    .AddAuthorization()
                    .AddDataAnnotations()
                    .AddJsonFormatters()
                    .AddCustomJsonOptions(_hostingEnvironment)
                    .AddCustomCors()
                    .SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

            services.AddMvcCore().AddVersionedApiExplorer();  //https://github.com/Microsoft/aspnet-api-versioning/issues/330
            services
                .AddCustomAuthorizationAndPolicies(authOptions.ProtectedResourceName)
                .AddProjectServices();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder application, IntDBContext dbContext)
        {
            #region DBContext-CodeFirstMigrations

            dbContext.Database.EnsureCreated();

            #endregion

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
                    _hostingEnvironment.IsDevelopment(),
                    x => x.UseDeveloperErrorPages())

                .UseIf(
                    _hostingEnvironment.IsDevelopment(),
                    x => x.UseIdentityServer())
                .UseAuthentication()
                .UseMvc()
                .UseSwagger(
                    options =>
                    {
                        options.PreSerializeFilters.Add((swaggerDoc, httpReq) => swaggerDoc.Host = httpReq.Host.Value);
                    })

                // Architecture Notes:
                // New middleware from the SeriLog team to be released in SeriLog version 3.0.x
                // The middleware filters out all the normal Microsoft logging noise during a request and response
                // This cuts down on verbosity quite a bit.
                // Uncomment when available.
                // .UseSerilogRequestLogging()
                .UseCustomSwaggerUI(_hostingEnvironment, authOptions.ProtectedResourceName, _mainAssembly);
        }

        private AuthOptions GetAuthOptionsFromConfiguration(System.IServiceProvider services)
        {
            return services.GetRequiredService<AuthOptions>();
        }
    }
}
