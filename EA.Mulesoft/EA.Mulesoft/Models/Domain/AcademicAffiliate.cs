using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using EA.Mulesoft.Models.Domain.AcademicAffiliates;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    /// <summary>
    /// Mulesoft Academic Affiliate definition 
    /// </summary>
    [Table("AcademicAffiliates", Schema = SCHEMA)]
    public class AcademicAffiliate : Person
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamaffiliate";

        public string AppointmentStatus { get; set; }

        public string IsStudent { get; set; }

        public IList<AffiliateAppointment> Appointment { get; set; }

        #region Property Overrides

        public new AffiliateBiographic Biographic { get; set; }

        public new AffiliateContact Contact { get; set; }

        public new AffiliateDemographic Demographic { get; set; }

        public new IList<AffiliateEducation> Education { get; set; }

        [JsonProperty("GovernmentIDs")]
        public new IList<AffiliateGovernmentId> GovernmentIds { get; set; }

        public new AffiliateName Name { get; set; }

        public new IList<AffiliateVisa> Visas { get; set; }

        #endregion
    }
}
