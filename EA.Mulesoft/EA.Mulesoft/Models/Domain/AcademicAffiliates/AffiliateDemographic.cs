using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Demographic", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateDemographic : Demographic
    {
        public new IList<AffiliateCitizenship> Citizenships { get; set; }

        public new AffiliateEthnicCategory EthnicCategory { get; set; }

        public new IList<AffiliateEthnicity> Ethnicities { get; set; }

        public new AffiliateMaritalStatus MaritalStatus { get; set; }

        public new IList<AffiliateMilitaryService> MilitaryService { get; set; }

        public new AffiliateNationality Nationality { get; set; }

        [JsonProperty("USCitizenship")]
        public new AffiliateUsCitizenship UsCitizenship { get; set; }

        public new IList<AffiliateVeteranStatus> VeteranStatus { get; set; }
    }
}
