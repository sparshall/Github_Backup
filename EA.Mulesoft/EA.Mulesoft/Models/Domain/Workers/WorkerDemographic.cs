using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Demographic", Schema = Worker.SCHEMA)]
    public class WorkerDemographic : Demographic
    {
        public new IList<WorkerCitizenship> Citizenships { get; set; }

        public new WorkerEthnicCategory EthnicCategory { get; set; }

        public new IList<WorkerEthnicity> Ethnicities { get; set; }

        public new WorkerMaritalStatus MaritalStatus { get; set; }

        public new IList<WorkerMilitaryService> MilitaryService { get; set; }

        public new WorkerNationality Nationality { get; set; }

        [JsonProperty("USCitizenship")]
        public new WorkerUsCitizenship UsCitizenship { get; set; }

        public new IList<WorkerVeteranStatus> VeteranStatus { get; set; }
    }
}
