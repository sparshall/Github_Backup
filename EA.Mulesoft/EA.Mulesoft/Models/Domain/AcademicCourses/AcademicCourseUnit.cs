using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicCourses
{
    [Table("CourseUnit", Schema = AcademicCourse.SCHEMA)]
    public class AcademicCourseUnit : BaseModel
    {
        [JsonProperty("AcademicUnit_id")]
        public string AcademicUnitId { get; set; }

        public string AcademicUnit { get; set; }
        public bool CourseInventoryOwner { get; set; }
        public bool AllowedToOffer { get; set; }
        public int DefaultOfferingPercent { get; set; }
    }
}
