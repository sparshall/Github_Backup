using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicSections
{
    [Table("Listing", Schema = AcademicSection.SCHEMA)]
    public class SectionListing : BaseModel
    {
        [JsonProperty("SectionListing_id")]
        public string SectionListingId { get; set; }

        [JsonProperty("CourseListing_id")]
        public string CourseListingId { get; set; }

        public string CourseListing { get; set; }
        public string SectionNumber { get; set; }
        public string CourseListingNumber { get; set; }

        [JsonProperty("CourseSubject_id")]
        public string CourseSubjectId { get; set; }
        public string CourseSubject { get; set; }
    }
}
