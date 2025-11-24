using System;
using System.Collections.Generic;
using System.ComponentModel;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class AcademicSectionsRequestOptions
        : BaseRequestOptions
    {
        ///// <summary>
        ///// Comma separated list of course section IDs from Workday
        ///// </summary>
        [DefaultValue("")]
        [JsonProperty("StudentCourseSection_id")]
        public string StudentCourseSectionId { get; set; }

        /// <summary>
        ///A single course ID from Workday  
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("StudentCourse_id")]
        public string StudentCourseId { get; set; }

        /// <summary>
        /// A single Academic Unit Hierarchy ID from Workday.
        /// If both Academic Unit and Academic Unit Hierarchy are provided, only the hierarchy value will be used.
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("SectionListing_id")]
        public string SectionListingId { get; set; }

        /// <summary>
        /// Comma seperated list of course section status IDs from Workday
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("OfferingStatus_id")]
        public string OfferingStatusId { get; set; }

        /// <summary>
        /// Comma seperated list of location IDs from Workday
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("Location_id")]
        public string LocationId { get; set; }

        /// <summary>
        /// A single start date for a course section.
        /// In order to use this request criteria to filter results, EndDate query parameter must also be included.
        /// </summary>
        [DefaultValue(null)]
        [JsonProperty("StartDate")]
        public DateTimeOffset? StartDate { get; set; }

        /// <summary>
        /// A single enddate for a course section.
        /// In order to use this request criteria to filter results, StartDate query parameter must also be included.
        /// </summary>
        [DefaultValue(null)]
        [JsonProperty("EndDate")]
        public DateTimeOffset? EndDate { get; set; }

        /// <summary>
        /// Comma seperated list of course academic period IDs from Workday
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("AcademicPeriod_id")]
        public string AcademicPeriodId { get; set; }

    }
}
