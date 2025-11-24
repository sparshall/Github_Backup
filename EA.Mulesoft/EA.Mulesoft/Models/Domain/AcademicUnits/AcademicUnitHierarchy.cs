using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicUnits
{
    [Table("Hierarchy", Schema = AcademicUnit.SCHEMA)]
    public class AcademicUnitHierarchy : BaseModel
    {
        [JsonProperty("SuperiorOrganization_id")]
        public string SuperiorOrganizationId { get; set; }
        public string SuperiorOrganization { get; set;}
    }
}
