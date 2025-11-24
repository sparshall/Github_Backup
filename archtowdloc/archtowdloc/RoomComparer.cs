using archtowdloc.Models;

namespace archtowdloc
{
    public class RoomComparer : IEqualityComparer<MuleRoomToDRARoom>
    {
        public bool Equals(MuleRoomToDRARoom? x1, MuleRoomToDRARoom? x2)
        {
            if (x1 == null && x2 == null) return true;
            if (x1 == null && x2 != null) return false;
            if (x1 != null && x2 == null) return false;

            if (x1 != null && x2 != null)
            {
                if (x1.Building_Id == x2.Building_Id &&
                    x1.Floor_Id == x2.Floor_Id &&
                    x1.Room_Id == x2.Room_Id &&
                    x1.RoomStatus == x2.RoomStatus &&
                    x1.RoomName == x2.RoomName &&
                    x1.RoomType == x2.RoomType &&
                    x1.RoomTypeDesc == x2.RoomTypeDesc &&
                    x1.RoomCategory == x2.RoomCategory &&
                    x1.RoomCategoryDesc == x2.RoomCategoryDesc &&
                    x1.OccupiableIndicator == x2.OccupiableIndicator &&
                    x1.Capacity == x2.Capacity &&
                    x1.AcademicUnit_Id == x2.AcademicUnit_Id &&
                    x1.UsageType == x2.UsageType)
                {
                    return true;
                }
            }
            return false;
        }

        public int GetHashCode(MuleRoomToDRARoom obj)
        {
            return obj.Id.GetHashCode();
        }
    }
}
