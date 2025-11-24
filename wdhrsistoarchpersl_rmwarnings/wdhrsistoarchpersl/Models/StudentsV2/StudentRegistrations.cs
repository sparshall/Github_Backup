using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("Registrations", Schema = StudentV2.SCHEMA)]
    public class Registrations : BaseModel
    {
        [JsonProperty("AcademicPeriodRecord_id")]
        public string AcademicPeriodRecordId { get; set; }
        public string AcademicPeriodRecord { get; set; }
        [JsonProperty("CourseRegistration_id")]
        public string CourseRegistrationId { get; set; }
        public string CourseRegistration { get; set; }
        public string AcademicPeriod_id { get; set; }
        public string AcademicPeriod { get; set; }
        [JsonProperty("CourseListing_id")]
        public string CourseListingId { get; set; }
        public string CourseListing { get; set; }
        public double Units { get; set; }
        public string GradingBasis_id { get; set; }
        public string GradingBasis { get; set; }
        public List<Courses> Courses { get; set; }
    }
}
