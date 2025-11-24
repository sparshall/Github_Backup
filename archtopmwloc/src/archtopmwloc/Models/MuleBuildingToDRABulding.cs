using EA.Email.Validation;
using EA.FileIO;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;


namespace archtopmwloc.Models
{
    public class MuleBuildingToDRABulding : Validated
    {
        public MuleBuildingToDRABulding()
        {
            AddValidationRule(() => string.IsNullOrWhiteSpace(Building_id), "BuildingId is Requried");
            AddValidationRule(() => string.IsNullOrWhiteSpace(BuildingName.ToString()), "BuildingName Requried");
            AddValidationRule(() => string.IsNullOrWhiteSpace(Site), "Site Requried");
        }

        public int Id { get; set; }
        public string Building_id { get; set; }
        public string BuildingStatus { get; set; }
        public string BuildingName { get; set; }
        public string Site { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string StateProvinceCode { get; set; }
        public string PostalCode { get; set; }
        public string AreaInteriorGross { get; set; }
        public string AreaOccupiable { get; set; }
        [PropertyIgnore]
        [NotMapped]
        public string Status { get; set; }
        [PropertyIgnore]
        [NotMapped]
        public string Message { get; set; }
        [PropertyIgnore]
        [NotMapped]
        public new IList<ValidationError> Errors
        {
            get { return base.Errors; }
        }
        [PropertyIgnore]
        public override string ObjectIdentifier => $"Building_id : {Building_id}, BuildingName : {BuildingName}";
    }
}

