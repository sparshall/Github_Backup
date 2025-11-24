using EA.Email.Validation;
using EA.FileIO;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace archtopmwloc.Models
{
    public class MuleFloorToDRAFloor : Validated
    {
        public MuleFloorToDRAFloor()
        {
            AddValidationRule(() => string.IsNullOrWhiteSpace(Building_Id), "BuildingId is Requried");
            AddValidationRule(() => string.IsNullOrWhiteSpace(Floor_Id), "FloorId Requried");

        }
        [PropertyIgnore]
        public int Id { get; set; }
        public string Building_Id { get; set; }
        public string Floor_Id { get; set; }
        public string FloorName { get; set; }
        public string FloorStatus { get; set; }

        public string LocationID { get; set; }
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
        public override string ObjectIdentifier => $"Floor_Id : {Floor_Id}, FloorName : {FloorName}";
    }
}

