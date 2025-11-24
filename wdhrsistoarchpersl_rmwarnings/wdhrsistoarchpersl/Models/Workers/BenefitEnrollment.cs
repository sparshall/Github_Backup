using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("BenefitEnrollment", Schema = Worker.SCHEMA)]
    public class BenefitEnrollment : BaseModel
    {
        public IList<BenefitProgram> HealthCareData { get; set; } = new List<BenefitProgram>();
    }
}
