using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Locations
{
    [Table("Contact", Schema = Location.SCHEMA)]
    public class LocationContact : BaseModel
    {
        public LocationAddress Address { get; set; }
    }
}
