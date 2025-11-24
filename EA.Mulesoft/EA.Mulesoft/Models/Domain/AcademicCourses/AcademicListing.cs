using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicCourses
{
    [Table("Listing", Schema = AcademicCourse.SCHEMA)]
    public class AcademicListing : BaseModel
    {
        [JsonProperty("CourseSubject_id")]
        public string CourseSubjectId { get; set; }
        public string CourseSubject { get; set; }
        public string CourseNumber { get; set; }
    }

}
