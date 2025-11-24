using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models
{
    public class BadgeMasterRequestOptions : BaseRequestOptions
    {
        [JsonProperty("delta_from")]
        public DateTimeOffset? DeltaFrom { get; set; }
    }
}
