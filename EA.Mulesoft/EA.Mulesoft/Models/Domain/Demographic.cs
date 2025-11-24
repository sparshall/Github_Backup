using System.Collections.Generic;

namespace EA.Mulesoft.Models.Domain
{
    public class Demographic : BaseModel
    {
        public virtual IList<Citizenship> Citizenships { get; set; }

        public virtual EthnicCategory EthnicCategory { get; set; }

        public virtual IList<Ethnicity> Ethnicities { get; set; }

        public virtual MaritalStatus MaritalStatus { get; set; }

        public virtual IList<MilitaryService> MilitaryService { get; set; }

        public virtual Nationality Nationality { get; set; }

        public virtual UsCitizenship UsCitizenship { get; set; }

        public virtual IList<VeteranStatus> VeteranStatus { get; set; }
    }
}
