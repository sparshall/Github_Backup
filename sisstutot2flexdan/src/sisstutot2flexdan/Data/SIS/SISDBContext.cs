using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using sisstutot2flexdan.Models;
using sisstutot2flexdan.Models.T2;

namespace sisstutot2flexdan.Data
{
    public class SISDBContext : DbContext
    {
        public SISDBContext(DbContextOptions<SISDBContext> options, IConfiguration config, ILogger<SISDBContext> logger)
            :base(options)
        {
            // read value(s) from appsettings using _config 
            var timeout = config.GetValue<int>("SISDBContext:CommandTimeout");
            if (timeout > 0)
            {
                logger.LogInformation($"Setting SISDBContext Database.SetCommandTimeout: {timeout}");
                Database.SetCommandTimeout(timeout);
            }
            else
            {
                logger.LogInformation($"Using Default SISDBContext Database CommandTimeout");
            }
        }

        public DbQuery<SISBaseData> sisBaseData { get; set; }

        public List<SISBaseData> GetStudentsFromSIS()
        {
            return sisBaseData.FromSql($"SELECT * FROM [dbo].[atv_parking_t2flex_stdt_info]").AsNoTracking().ToList();
        }
    }
}
