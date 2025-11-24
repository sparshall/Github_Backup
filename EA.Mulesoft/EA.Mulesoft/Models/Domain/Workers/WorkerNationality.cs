using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Nationality", Schema = Worker.SCHEMA)]
    public class WorkerNationality : Nationality
    {
    }
}
