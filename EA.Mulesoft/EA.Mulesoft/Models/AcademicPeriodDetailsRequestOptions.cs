using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models
{
    public class AcademicPeriodDetailsRequestOptions : BaseRequestOptions
    {
        /// <summary>
        /// Comma separated list of academic period ID's from Workday
        /// </summary>
        [JsonProperty("AcademicPeriod_id")]
        public string AcademicPeriodId { get; set; }

        /// <summary>
        /// Comma separated list of academic period ID's from Workday
        /// </summary>
        [JsonProperty("StandardAcademicPeriod_id")]
        public string StandardAcademicPeriodId { get; set; }
    }
}
