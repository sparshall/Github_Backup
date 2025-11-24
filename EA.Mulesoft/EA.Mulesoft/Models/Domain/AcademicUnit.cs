using System;
using System.ComponentModel.DataAnnotations.Schema;
using EA.Mulesoft.Models.Domain.AcademicUnits;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    [Table("AcademicUnits", Schema = SCHEMA)]
    public class AcademicUnit : BaseModel
    {
        public const string SCHEMA = "eamunit";

        [JsonProperty("Organization_Id")]
        public string OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public string OrganizationCode { get; set; }
        public string OrganizationStatus { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? EffectiveDate { get; set; }
        [JsonProperty("OrganizationSubType_id")]
        public string OrganizationSubTypeId { get; set; }
        public string OrganizationSubType { get; set; }
        public AcademicUnitHierarchy Hierarchy { get; set; }
    }
}
