using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class Education : BaseModel
    {
        [JsonProperty("Education_Data")]
        public virtual IList<EducationData> EducationData { get; set; }
    }
}