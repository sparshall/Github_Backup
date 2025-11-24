using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("StudentProxyRelationshipTypes", Schema = StudentV2.SCHEMA)]
    public class StudentProxyRelationshipTypes : BaseModel
    {
        [JsonProperty("RelationshipType_id")]
        public string RelationshipTypeId { get; set; }
        public string RelationshipType { get; set; }
    }
}
