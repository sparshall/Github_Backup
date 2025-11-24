using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Certification", Schema = Worker.SCHEMA)]
    public class Certification : BaseModel
    {
        public IList<ExamHistory> ExamHistory { get; set; }

        public IList<CertificationAchievement> CertificationAchievements { get; set; }
    }
}