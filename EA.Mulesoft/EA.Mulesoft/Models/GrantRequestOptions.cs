using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models
{
    public class GrantRequestOptions : BaseRequestOptions
    {
        [JsonProperty("Grant_id")]
        public string GrantId { get; set; }
    }
}
