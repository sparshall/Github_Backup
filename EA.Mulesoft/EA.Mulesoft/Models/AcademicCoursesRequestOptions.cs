using System;
using System.ComponentModel;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class AcademicCoursesRequestOptions
        : BaseRequestOptions
    {
        /// <summary>
        /// Comma separated list of course IDs from Workday.  Can also accept a single value
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("StudentCourse_id")]
        public string StudentCourseId { get; set; }

        /// <summary>
        /// A single Academic Unit ID from Workday.  
        /// If both Academic Unit and Academic Unit Hierarchy are provided, only the hierarchy value will be used.
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("AcademicUnit_id")]
        public string AcademicUnitId { get; set; }

        /// <summary>
        /// A single Academic Unit Hierarchy ID from Workday.
        /// If both Academic Unit and Academic Unit Hierarchy are provided, only the hierarchy value will be used.
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("AcademicUnitHierarchy_id")]
        public string AcademicUnitHierarchyId { get; set; }

        /// <summary>
        /// This option allows retrieval of only graduate or undergraduate level courses only.
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("AcademicLevel_id")]
        public string AcademicLevelId { get; set; }

        /// <summary>
        /// This fields returns all courses with the same CourseSubject_id
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("CourseSubject_Id")]
        public string CourseSubjectId { get; set; }

    }
}
