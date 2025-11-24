using EA.FileIO;
using EA.FileIO.Attributes;

namespace archtowdloc.Models
{
    public class MuleBuildingToDRABulding
    {
        [PropertyIgnore]
        public int Id { get; set; }
        public string Building_id { get; set; } = string.Empty;
        public string BuildingStatus { get; set; } = string.Empty;
        public string BuildingName { get; set; } = string.Empty;
        public string BuildingShortName { get; set; } = string.Empty;
        public string Site { get; set; } = string.Empty;
        public string Ownership { get; set; } = string.Empty;
        public string OwnerOther { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string StateProvinceCode { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string AcademicUnit_id { get; set; } = string.Empty;
        public string PrimaryUsageType { get; set; } = string.Empty;
        public string SecondaryUsageType { get; set; } = string.Empty;
    }
}
