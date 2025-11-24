namespace EA.Mulesoft.Models.Domain.Locations
{
    internal class BuildingRoomKey
    {
        public BuildingRoomKey(string buildingId, string floorId)
        {
            BuildingId = buildingId;
            FloorId = floorId;
        }

        public override bool Equals(object obj)
        {
            if (obj == null || obj.GetType() != typeof(BuildingRoomKey))
            {
                return false;
            }
            var value = obj as BuildingRoomKey;

            return string.Equals(BuildingId, value.BuildingId, System.StringComparison.OrdinalIgnoreCase)
                && string.Equals(FloorId, value.FloorId, System.StringComparison.OrdinalIgnoreCase);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return $"{nameof(BuildingId)}: {BuildingId}, {nameof(FloorId)}: {FloorId}";
        }

        public string BuildingId { get; set; }

        public string FloorId { get; set; }
    }
}
