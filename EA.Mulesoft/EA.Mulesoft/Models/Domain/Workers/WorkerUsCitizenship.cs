using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("UsCitizenship", Schema = Worker.SCHEMA)]
    public class WorkerUsCitizenship : UsCitizenship
    {
    }
}
