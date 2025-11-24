using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("Demographic", Schema = StudentV2.SCHEMA)]
    public class StudentDemographicV2 : BaseModel
    {
        public EthnicityCategory EthnicCategory { get; set; }
        public List<Ethnicities> Ethnicities { get; set; }
        public string MaritalStatus { get; set; }
        public List<Citizenship> Citizenships { get; set; }
        public List<StudentMilitaryService> MilitaryService { get; set; }
    }
}
