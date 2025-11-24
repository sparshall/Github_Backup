using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Affiliation", Schema = Worker.SCHEMA)]
    public class Affiliation : BaseModel
    {
        public string Association { get; set; }

        public string Participation { get; set; }
    }
}
