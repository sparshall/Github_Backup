using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Email", Schema = Worker.SCHEMA)]
    public class WorkerEmail : Email
    {
    }
}
