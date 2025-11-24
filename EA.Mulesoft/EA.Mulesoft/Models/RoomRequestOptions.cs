using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models
{
    public class RoomRequestOptions
    {
        /// <summary>
        /// Supports up to three comma separated input values. Managed as string to support leading 0 if it occurs
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("RoomType")]
        public string RoomType { get; set; }

        /// <summary>
        /// Supports up to three comma separated input values.  Values are case sensitive.  
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("RoomCategory")]
        public string RoomCategory { get; set; }

        /// <summary>
        /// Only supports a single input value.  Returns all rooms with RoomCapacity >= specified value
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("minRoomCapacity")]
        public int? MinRoomCapacity { get; set; }

        /// <summary>
        /// Value must be 1.  If 1 it returns all rooms with non-null AcademicUnit_id assigned.  Any other value is ignored, as so few rooms have a value assigned it is faster to return them all and let the client filter as needed.
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("isAcademic")]
        public int? IsAcademic { get; set; }

        /// <summary>
        /// Supports up to five comma separated input values. Values are case sensitive.
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("AcademicUnit_id")]
        public string AcademicUnitId { get; set; }

        /// <summary>
        /// Provides records changed on or since this date/time.  
        /// </summary>
        [JsonProperty("delta_from")]
        public DateTimeOffset? DeltaFrom { get; set; }
    }
}
