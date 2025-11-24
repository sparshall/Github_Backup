using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Citizenship", Schema = Worker.SCHEMA)]
    public class WorkerCitizenship : Citizenship
    {
    }
}
