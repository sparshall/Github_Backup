using EA.PMWeb.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;

namespace EA.PMWeb.Sample
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            var configBuilder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true);
            var config = configBuilder.Build();


            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

            services.AddPMWebClient();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            //app.UseMvc(routes =>
            //    {
            //        routes.MapRoute(template: "CostCode/Get/{projectNumber:string}/{costCode:string}");
            //        //"CostCode", "api/CostCode/{projectNumber}/{costCode}", defaults: new { controller = "Company", action = "Get", projectNumber="", costCode="" });
            //        //routes.MapRoute("default", "api/Commitment/{id}", defaults: new { controller = "Company", action = "Get", id="" });
            //    }
            //    );

            app.UseMvcWithDefaultRoute();
        }
    }
}
