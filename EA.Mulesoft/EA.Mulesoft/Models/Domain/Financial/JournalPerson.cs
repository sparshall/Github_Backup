using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("JournalPerson", Schema = BaseFinancial.SCHEMA)]
    public class JournalPerson : BaseModel
    {
        public string Name { get; set; }
    }
}
