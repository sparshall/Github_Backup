using EA.FileIO;
using EA.FileIO.Attributes;

namespace archtowdloc.Models
{
    public class MuleFloorToDRAFloor
    {
        [PropertyIgnore]
        public int Id { get; set; }
        public string Building_Id { get; set; } = string.Empty;
        public string Floor_Id { get; set; } = string.Empty;
        public string FloorStatus { get; set; } = string.Empty;
        public string FloorName { get; set; } = string.Empty;
    }
}
