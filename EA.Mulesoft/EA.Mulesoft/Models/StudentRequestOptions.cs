using System;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class StudentRequestOptions
        : BaseRequestOptions
    {
        /// <summary>
        /// The start date of the date range in which to retrieve records.
        /// </summary>
        [JsonProperty("delta_from")]
        public DateTimeOffset? DeltaFrom { get; set; }

        /// <summary>
        /// The end date of the date range in which to retrieve records.
        /// </summary>
        [JsonProperty("delta_through")]
        public DateTimeOffset? DeltaTo { get; set; }

        /// <summary>
        /// The enrollment status of student to return.
        /// Ex. Full-Time,Half-Time,Less than Half-Time.Three-Quarters-Time,Approved Leave of Absence
        /// </summary>
        public string EnrollmentStatus { get; set; }

        /// <summary>
        /// Allows searching by Student_id instead of the default Universal_id values
        /// Ex. studentid
        /// </summary>
        [JsonProperty("idtype")]
        public string IdType { get; set; }

        /// <summary>
        /// Determines type of response data to return.
        /// Ex. true, false
        /// </summary>
        /// <remarks>By default, this value is <see cref="true"/> in order to maintain backward-compatibility with the "flat" student data structure.</remarks>
        [JsonProperty("Include_SimpleStudentData")]
        public bool? IncludeSimpleStudentData { get; set; } = true;

        /// <summary>
        /// The last name of the student.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// The Prime Division code for the student.
        /// </summary>
        public string PrimeDiv { get; set; }

        [JsonProperty("Student_id")]
        public string StudentId { get; set; }

        /// <summary>
        /// The type of student to return; undergraduate or graduate.
        /// </summary>
        public string StudentType { get; set; }
    }
}
