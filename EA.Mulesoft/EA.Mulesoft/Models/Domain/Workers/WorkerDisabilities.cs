using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Disabilities", Schema = Worker.SCHEMA)]
    public class WorkerDisabilities : Disabilities
    {
    }
}
