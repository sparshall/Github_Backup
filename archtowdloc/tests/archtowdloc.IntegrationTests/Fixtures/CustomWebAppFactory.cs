using archtowdloc.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Data.Common;

namespace archtowdloc.IntegrationTests.Fixtures
{
    public class CustomWebAppFactory<TStartup> : WebApplicationFactory<TStartup>
        where TStartup : class
    {
        public IServiceScope serviceScope;

        protected override TestServer CreateServer(IWebHostBuilder webHostBuilder)
        {
            webHostBuilder
                .ConfigureTestServices(
                services =>
                {

                    //var keyFile = File.ReadAllText("./tempkey.rsa");
                    //var tempKey = JsonConvert.DeserializeObject<TemporaryRsaKey>(keyFile, new JsonSerializerSettings { ContractResolver = new RsaKeyContractResolver() });
                    // This is required to initialize the StaticRolling singleton
                    //Log.Logger = new LoggerConfiguration()
                    //    .WriteTo.StaticRolling()
                    //    .CreateLogger();
                });

            var testServer = base.CreateServer(webHostBuilder);



            return testServer;
        }

        //protected override void ConfigureWebHost(IWebHostBuilder webHostBuilder)
        //{
        //    webHostBuilder
        //        .ConfigureServices(
        //        services =>
        //        {
        //            var dbContextDescriptor = services.SingleOrDefault(
        //                d => d.ServiceType ==
        //                    typeof(DbContextOptions<IntDbContext>));

        //            services.Remove(dbContextDescriptor);

        //            var dbConnectionDescriptor = services.SingleOrDefault(
        //                d => d.ServiceType ==
        //                    typeof(DbConnection));

        //            services.Remove(dbConnectionDescriptor);

        //            // Create open SqliteConnection so EF won't automatically close it.
        //            services.AddSingleton<DbConnection>(container =>
        //            {
        //                var connection = new SqliteConnection("DataSource=:memory:");
        //                connection.Open();

        //                return connection;
        //            });

        //            services.AddDbContext<IntDbContext>((container, options) =>
        //            {
        //                var connection = container.GetRequiredService<DbConnection>();
        //                options.UseSqlite(connection);
        //            });
        //        });

        //    webHostBuilder.UseEnvironment("Development");

        //}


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