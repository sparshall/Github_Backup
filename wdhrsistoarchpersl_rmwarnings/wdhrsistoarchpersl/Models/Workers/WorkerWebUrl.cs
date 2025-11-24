using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("WebUrl", Schema = Worker.SCHEMA)]
    public class WorkerWebUrl : WebUrl
    {
    }
}
