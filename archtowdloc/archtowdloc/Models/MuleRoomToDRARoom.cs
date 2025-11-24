using EA.FileIO;
using EA.FileIO.Attributes;

namespace archtowdloc.Models
{
    public class MuleRoomToDRARoom
    {
        [PropertyIgnore]
        public int Id { get; set; }
        public string Building_Id { get; set; } = string.Empty;
        public string Floor_Id { get; set; } = string.Empty;
        public string Room_Id { get; set; } = string.Empty;
        public string RoomStatus { get; set; } = string.Empty;
        public string RoomName { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public string RoomTypeDesc { get; set; } = string.Empty;
        public string RoomCategory { get; set; } = string.Empty;
        public string RoomCategoryDesc { get; set; } = string.Empty;
        public int OccupiableIndicator { get; set; }
        public string? Capacity { get; set; } = null;
        public string? AcademicUnit_Id { get; set; } = null;
        public string? UsageType { get; set; } = null;
    }
}
