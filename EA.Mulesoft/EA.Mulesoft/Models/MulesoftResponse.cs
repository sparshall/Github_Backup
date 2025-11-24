using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    /// <summary>
    /// Generic base class for responses from the Mulesoft APIs containing a standard [metadata, list] schema.
    /// </summary>
    /// <typeparam name="T">A class type param defining the members of the <see cref="Data"/> collection.</typeparam>
    public abstract class MulesoftResponse<T>
        where T : class
    {
        public virtual IList<T> Data { get; set; } = new List<T>();

        [JsonProperty("errors", NullValueHandling = NullValueHandling.Ignore)]
        public IList<Error> Errors { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Links Links { get; set; }

        public Meta Meta { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Statistics Statistics { get; set; }
    }
}
