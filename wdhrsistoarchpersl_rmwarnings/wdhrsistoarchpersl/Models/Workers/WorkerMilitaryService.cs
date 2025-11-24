using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("MilitaryService", Schema = Worker.SCHEMA)]
    public class WorkerMilitaryService : MilitaryService
    {
    }
}
