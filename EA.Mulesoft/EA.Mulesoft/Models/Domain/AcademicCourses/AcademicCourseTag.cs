using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicCourses
{
    [Table("CourseTag", Schema = AcademicCourse.SCHEMA)]
    public class CourseTag : BaseModel
    {
        [JsonProperty("CourseTag_id")]
        public string CourseTagId { get; set; }
    }
}
