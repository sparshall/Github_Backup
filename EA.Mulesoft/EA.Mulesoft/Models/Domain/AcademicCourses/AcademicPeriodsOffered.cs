using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicCourses
{
    [Table("PeriodsOffered", Schema = AcademicCourse.SCHEMA)]
    public class AcademicPeriodsOffered : BaseModel
    {
        [JsonProperty("AcademicPeriodsOfferedType_id")]
        public string AcademicPeriodsOfferedTypeId { get; set; }
    }
}
