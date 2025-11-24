using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("EthnicCategory", Schema = Worker.SCHEMA)]
    public class WorkerEthnicCategory : EthnicCategory
    {
    }
}
