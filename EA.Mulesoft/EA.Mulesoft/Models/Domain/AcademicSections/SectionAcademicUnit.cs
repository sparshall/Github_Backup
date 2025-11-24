using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicSections
{
    [Table("AcademicUnit", Schema = AcademicSection.SCHEMA)]
    public class SectionAcademicUnit : BaseModel
    {
        [JsonProperty("AcademicUnit_id")]
        public string AcademicUnitId { get; set; }
        public string AcademicUnit { get; set; }
        public int AcademicUnitOfferingPercent { get; set; }
    }
}
