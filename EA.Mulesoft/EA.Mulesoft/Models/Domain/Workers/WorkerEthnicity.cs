using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Ethnicity", Schema = Worker.SCHEMA)]
    public class WorkerEthnicity : Ethnicity
    {
    }
}
