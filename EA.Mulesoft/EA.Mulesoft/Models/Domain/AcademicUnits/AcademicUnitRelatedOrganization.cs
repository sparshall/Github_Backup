using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.AcademicUnits
{
    [Table("RelatedOrganization", Schema = AcademicUnit.SCHEMA)]
    public class AcademicUnitRelatedOrganization : RelatedOrganization
    {
        [JsonProperty("SuperiorOrganization_id", NullValueHandling = NullValueHandling.Include)]
        public string SuperiorOrganizationId { get; set; }
    }
}
