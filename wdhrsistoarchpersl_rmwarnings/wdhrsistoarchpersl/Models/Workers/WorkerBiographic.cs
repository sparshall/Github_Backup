using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Biographic", Schema = Worker.SCHEMA)]
    public class WorkerBiographic : Biographic
    {
        public new IList<WorkerDisabilities> Disabilities { get; set; }

        public new IList<WorkerGender> Genders { get; set; }

        public new WorkerLifeEvents LifeEvents { get; set; }
    }
}
