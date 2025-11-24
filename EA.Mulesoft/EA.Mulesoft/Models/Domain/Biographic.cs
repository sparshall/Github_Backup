using System.Collections.Generic;

namespace EA.Mulesoft.Models.Domain
{
    public class Biographic : BaseModel
    {
        public virtual LifeEvents LifeEvents { get; set; }

        public virtual IList<Gender> Genders { get; set; }

        public virtual IList<Disabilities> Disabilities { get; set; }
    }
}
