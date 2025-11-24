using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("EducationData", Schema = Worker.SCHEMA)]
    public class WorkerEducationData : EducationData
    {
    }
}
