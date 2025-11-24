using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EA.Mulesoft.Models.Domain.Financial;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class ISPResponse : MulesoftResponse<ISP>
    {
        //[JsonProperty("errors", NullValueHandling = NullValueHandling.Ignore)]
        //public IList<Error> Errors { get; set; }

        public const string SCHEMA = "eamisp";

        [JsonProperty("isps")]
        public override IList<ISP> Data { get; set; } = new List<ISP>();

    }
}
