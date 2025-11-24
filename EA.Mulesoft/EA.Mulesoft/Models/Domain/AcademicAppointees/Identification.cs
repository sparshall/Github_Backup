using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.AcademicAppointees
{
    [Table("Identification", Schema = AcademicAppointee.SCHEMA)]
    public class Identification : BaseModel
    {
        [JsonProperty("National")]
        public IList<NationalIdentification> NationalIds { get; set; } = new List<NationalIdentification>();

        public IList<Visa> Visas { get; set; } = new List<Visa>();
    }
}
