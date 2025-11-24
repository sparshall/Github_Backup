using System;
using System.ComponentModel;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class StudentHousingRequestOptions
        : BaseRequestOptions
    {
        /// <summary>
        /// Comma Separated list of Student Housing ID’s from Workday
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("StudentHousing_id")]
        public string StudentHousingId { get; set; }

        /// <summary>
        /// This API will only filter results using a single one of these three parameters at a time.  
        /// In the case that all three are provided, precedence will be set using the order in which 
        /// they are listed: (Universal_id, Student_id, AcademicPerson_id)
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("Universal_id")]
        public string UniversalId { get; set; }

        /// <summary>
        /// This API will only filter results using a single one of these three parameters at a time.  
        /// In the case that all three are provided, precedence will be set using the order in which 
        /// they are listed: (Universal_id, Student_id, AcademicPerson_id)
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("Student_id")]
        public string StudentId { get; set; }

        /// <summary>
        /// This API will only filter results using a single one of these three parameters at a time.  
        /// In the case that all three are provided, precedence will be set using the order in which 
        /// they are listed: (Universal_id, Student_id, AcademicPerson_id)
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("AcademicPerson_id")]
        public string AcademicPersonId { get; set; }
    }
}
