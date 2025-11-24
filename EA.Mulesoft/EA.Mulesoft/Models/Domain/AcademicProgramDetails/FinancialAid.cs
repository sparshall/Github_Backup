using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicProgramDetails
{
    [Table("FinancialAid", Schema = AcademicProgramDetail.SCHEMA)]
    public class FinancialAid : BaseModel
    {
        [JsonProperty("TermType_id")]
        public string TermTypeId { get; set; }
        public string TermType { get; set; }
        [JsonProperty("ProgramCredentialLevel_id")]
        public string ProgramCredentialLevelId { get; set; }
        public string ProgramCredentialLevel { get; set; }
        [JsonProperty("SpecialProgramIndicator_id")]
        public string SpecialProgramIndicatorId { get; set; }
        public string SpecialProgramIndicator { get; set; }
        [JsonProperty("CurrentAwardYear_id")]
        public string CurrentAwardYearId { get; set; }
        public string CurrentAwardYear { get; set; }
    }
}
