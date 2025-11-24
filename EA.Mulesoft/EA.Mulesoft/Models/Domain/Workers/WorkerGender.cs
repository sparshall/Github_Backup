using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Gender", Schema = Worker.SCHEMA)]
    public class WorkerGender : Gender
    {
    }
}
