using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Locations
{
    public class BaseLocation : BaseModel
    {
        [NotMapped]
        public const string SCHEMA = "eamlocation";
    }
}
