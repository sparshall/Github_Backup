using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using atrpaydedctowdpay.Models;
using Microsoft.Extensions.Configuration;

namespace atrpaydedctowdpay.Data
{

    public class SisDBContext : DbContext
    {

        public SisDBContext(DbContextOptions<SisDBContext> options)
            : base(options)
        {
        }

        public SisDBContext(DbContextOptions<SisDBContext> options, IConfiguration config)
            : base(options)
        {
            var timeout = config.GetValue<int>("SisDbContextOptions:CommandTimeout");
            if (timeout > 0)
            {
                Database.SetCommandTimeout(timeout);
            }
        }


        /// <summary>
        /// dataset of atrium people
        /// </summary>
        public DbSet<SISPerson> AtriumPeopleDelta { get; set; }


    }

}