using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdhrsistoarchpersl.Models.StudentsV2
{
    [Table("Biographic", Schema = StudentV2.SCHEMA)]
    public class StudentBiographicV2 : BaseModel
    {
        public IList<StudentGenderV2> Genders { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SexualOrientation { get; set; }

        public StudentLifeEventsV2 LifeEvents { get; set; }
        public IList<StudentFluentLanguages> FluentLanguages { get; set; }
    }
}
