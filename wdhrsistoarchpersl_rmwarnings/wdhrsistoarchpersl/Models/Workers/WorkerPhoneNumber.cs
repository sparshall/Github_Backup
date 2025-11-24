using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("PhoneNumber", Schema = Worker.SCHEMA)]
    public class WorkerPhoneNumber : PhoneNumber
    {
    }
}
