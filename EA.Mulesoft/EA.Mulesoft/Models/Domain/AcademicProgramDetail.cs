using EA.Mulesoft.Models.Domain.AcademicProgramDetails;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    [Table("AcademicProgramDetails", Schema = SCHEMA)]
    public class AcademicProgramDetail : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamprgrmdetail";

        [JsonProperty("ProgramOfStudy_id")]
        public string ProgramOfStudyId { get; set; }
        public string ProgramOfStudy { get; set; }
        public bool SubjectToGainfulEmployment { get; set; }
        public int AcademicYearPeriods { get; set; }
        public int AcademicYearWeeksOfInstruction { get; set; }
        public bool HealthProfessionalAdditionalUnsubsidizedLoan { get; set; }
        public bool? ConfiguredForFinancialAid { get; set; }
        public FinancialAid FinancialAid { get; set; }
    }
}
