using System;
using System.ComponentModel;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class StudentRequestOptionsV2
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
        [DefaultValue("")]
        public string EnrollmentStatus { get; set; }


        /// <summary>
        /// The Student ID of the student(s) to retrieve.  If multiples are requested, this should be a comma separated list.    IDS will use both Student_id and Universal_id at the same time.
        ///Using either Student_id and/or Universal_id will cause all other filtering query parameters to be ignored, such as IsActive, IsCurrent, AcademicUnit_id, etc. 
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("Student_id")]
        public string StudentId { get; set; }

        /// <summary>
        ///Retrieve students by one or more comma separated Academic Person ID (Integration ID field). This field will work with Student_id and Universal_id
        /// </summary>
        [DefaultValue("")]
        public string AcademicPerson_id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [DefaultValue("")]
        public string Universal_Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [DefaultValue("")]
        public string AcademicUnit_id { get; set; }

        /// <summary>
        /// U (Undergraduate) or G (Graduate)
        /// </summary>
        [DefaultValue("")]
        public string AcademicLevel_id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [DefaultValue("")]
        public string ProgramOfStudy_id { get; set; }

        /// <summary>
        /// The POS_AU query parameter on v2/person/students supports a comma separated list of Academic Unit ID values.  It filters students based on academic unit on the Position of Study record only, and only looks at active PoS records when running.
        /// </summary>
        [DefaultValue("")]
        public string POS_AU { get; set; }

        /// <summary>
        /// Retrieve students by one or more comma separated Academic Unit IDs. Filters students by StudentProfile>PrimarySchool_id value which will match the PrimaryAcademicUnit_id value if it was at the school level, otherwise will be the parent if Primary AU is the department level. 
        /// This field will be ignored if Student_id,AcademicPerson_id, or Universal_id fields are supplied.
        /// </summary>
        [DefaultValue("")]
        public string School_id { get; set; }

        /// <summary>
        /// Retrieve students by campus, expects values (Danforth) or (Med_School). Filters students by StudentProfile>Campus value. 
        /// This field will be ignored if Student_id,AcademicPerson_id, or Universal_id fields are supplied.
        /// </summary>
        [DefaultValue("")]
        public string Campus { get; set; }

        /// <summary>
        /// Retrieve active(isActive=true) or inactive(isActive=false) students based on the status of their primary academic record. Filters students by StudentProfile>isActive value. 
        /// This field will be ignored if Student_id,AcademicPerson_id, or Universal_id fields are supplied.
        /// </summary>
        [DefaultValue("")]
        public bool? isActive { get; set; }

        /// <summary>
        /// Retrieve current(isCurrent=true) or not-current(isCurrent=false) students based on the status of their primary academic record. Filters students by StudentProfile>isCurrent value. 
        /// This field will be ignored if Student_id,AcademicPerson_id, or Universal_id fields are supplied.
        /// </summary>
        [DefaultValue("")]
        public bool? isCurrent { get; set; }

        /// <summary>
        /// Filters students by legal last name value. This parameter will be ignored if the client does not have tier3 access granted.
        /// </summary>
        [DefaultValue("")]
        public string LastName { get; set; }

        /// <summary>
        /// Filters students by preferred last name value.
        /// </summary>
        [DefaultValue("")]
        public string PrefLastName { get; set; }

        /// <summary>
        /// Filters students by their date of birth value. This parameter will be ignored if the client does not have tier3 access granted.
        /// </summary>
        [DefaultValue("")]
        public string BirthDate { get; set; }

        /// <summary>
        /// Ex. Workday, Azure
        /// </summary>
        [DefaultValue("")]
        public string api_datasource { get; set; }
    }
}
