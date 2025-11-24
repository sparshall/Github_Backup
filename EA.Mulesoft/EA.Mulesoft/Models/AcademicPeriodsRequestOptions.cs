using System;
using System.ComponentModel;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class AcademicPeriodsRequestOptions
        : BaseRequestOptions
    {
        /// <summary>
        /// Comma separated list of academic period ID's from Workday
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("academicPeriod_id")]
        public string AcademicPeriodId { get; set; }

    }
}
