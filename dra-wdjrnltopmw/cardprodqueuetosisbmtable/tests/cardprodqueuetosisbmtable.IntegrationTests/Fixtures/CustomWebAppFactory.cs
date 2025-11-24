using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace cardprodqueuetosisbmtable.IntegrationTests.Fixtures
{
    public class CustomWebAppFactory<TStartup> : WebApplicationFactory<TStartup>
        where TStartup : class
    {
        public IServiceScope? serviceScope;

        protected override TestServer CreateServer(IWebHostBuilder webHostBuilder)
        {
            webHostBuilder
                .ConfigureTestServices(
                services =>
                {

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