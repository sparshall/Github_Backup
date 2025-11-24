using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("VeteranStatus", Schema = Worker.SCHEMA)]
    public class WorkerVeteranStatus : VeteranStatus
    {
    }
}
