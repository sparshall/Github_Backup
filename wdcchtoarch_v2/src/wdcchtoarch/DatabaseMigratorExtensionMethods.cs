
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using wdcchtoarch.Data;

namespace wdcchtoarch
{
    public static class DatabaseMigratorExtensionMethods
    {
        public static IWebHost MigrateDatabase(this IWebHost webHost)
        {
            using (var serviceScope = webHost.Services.CreateScope())
            using (var context = serviceScope.ServiceProvider.GetService<IntDBContext>())
            {
                context.Database.Migrate();
            }

            return webHost;
        }
    }
}
