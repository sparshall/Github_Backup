using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicSections
{
    [Table("GradingBasis", Schema = AcademicSection.SCHEMA)]
    public class GradingBasis : BaseModel
    {
        [JsonProperty("StudentGradingBasis_id")]
        public string StudentGradingBasisId { get; set; }
    }
}
