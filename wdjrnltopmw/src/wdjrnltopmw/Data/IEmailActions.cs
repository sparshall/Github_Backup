using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace wdjrnltopmw.Data
{
    public interface IEmailActions
    {
        string GetAction(string key);
    }

    public class EmailActions : IEmailActions
    {
        public EmailActions(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public string GetAction(string key)
        {
            string index = "EmailActionsLookup:" + key;
            string ret = Configuration[index] ?? "";
            return ret;
        }
    }
}
