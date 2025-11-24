using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class PersonIdRequestOptions
        : BaseRequestOptions
    {
        /// <summary>
        /// A comma separated list of filter conditions: IsActive or IsInactive(cannot send in both on the same request), IsEmployee, IsStudent, IsAlumni (restricted by scope), and IsGuest.
        /// Once filter option is provided, only the records meeting the filter criteria are returned.
        /// </summary>
        public IList<string> Filters { get; set; }

        /// <summary>
        /// A comma separated list of email addresses to provide the ability to look up people by email address for third party systems which do not use Universal ID or worker ID.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// List of Universal IDs will be passed as a comma separated list.
        /// </summary>
        [JsonProperty("Universal_id")]
        public List<string> UniversalIds { get; set; }
    }
}
