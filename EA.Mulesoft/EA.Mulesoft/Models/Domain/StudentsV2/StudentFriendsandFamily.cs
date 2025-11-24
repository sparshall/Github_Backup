using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("StudentFriendsandFamily", Schema = StudentV2.SCHEMA)]
    public class StudentFriendsandFamilyData : BaseModel
    {
        [JsonProperty("StudentProxy_id")]
        public string StudentProxyId { get; set; }
        public string StudentProxy { get; set; }
        [JsonProperty("StudentProxyRelationship_id")]
        public string StudentProxyRelationshipId { get; set; }
        public string StudentProxyRelationship { get; set; }
        public IList<StudentProxyRelationshipTypes> StudentProxyRelationshipTypes { get; set; }
        [JsonProperty("Name")]
        public StudentNameFriendsAndFamily NameFriendsAndFamily { get; set; }
        public StudentContactV2 Contact { get; set; }
    }
}

