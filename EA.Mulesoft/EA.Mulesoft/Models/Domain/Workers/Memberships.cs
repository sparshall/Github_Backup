using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Memberships", Schema = Worker.SCHEMA)]
    public class Memberships : BaseModel
    {
        public IList<Affiliation> Affiliations { get; set; }
    }
}
