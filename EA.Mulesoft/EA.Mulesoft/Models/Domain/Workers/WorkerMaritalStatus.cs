using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("MaritalStatus", Schema = Worker.SCHEMA)]
    public class WorkerMaritalStatus : MaritalStatus
    {
    }
}
