using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPrograms
{
    [Table("AllowedLocations", Schema = AcademicProgram.SCHEMA)]
    public class AllowedLocation : BaseModel
    {
        [JsonProperty("Location_id")]
        public string LocationId { get; set; }
    }
}
