using archtowdloc.Data;
using archtowdloc.Models;
using EA.Mulesoft.Models.Domain.Locations;
using EA.Mulesoft.Providers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;			 

namespace archtowdloc.Services
{
    public interface ILocationManager
    {
        Task<List<MuleBuildingToDRABulding>> GetAllBuildingsAsync();
        Task<List<MuleFloorToDRAFloor>> GetAllFloorsAsync();
        Task<List<MuleRoomToDRARoom>> GetAllRoomsAsync();
        List<MuleRoomToDRARoom> GetAllLastRunRooms();
        string CorrelationId { set; }
        void TruncateLastRunRoomData();
        void OverwriteLastRunRoomData(List<MuleRoomToDRARoom> mulesoftRoomData);
		//List<MuleBuildingToDRABulding> DraBuildingDataMap(List<Building> mulesoftBuildingData);																					   
    }

    public class LocationManager : ILocationManager
    {
        private readonly ILocationProvider _locationProvider;
        private readonly IntDbContext _intDBContext;
        public string CorrelationId
        {
            set
            {
                _locationProvider.SetCorrelationId(value);
            }
        }


        public LocationManager(ILocationProvider locationProvider,
            IntDbContext intDBContext
            )
        {
            _locationProvider = locationProvider;
            _intDBContext = intDBContext;

        }

        #region [Building]
        public async Task<List<MuleBuildingToDRABulding>> GetAllBuildingsAsync()
        {
            var responseValue = await _locationProvider.GetBuildingsAsync(_intDBContext);

            if (responseValue == 0)
            {
                return new List<MuleBuildingToDRABulding>();
            }

            var muleBuildingToDRABulding = new List<MuleBuildingToDRABulding>();
            var buildingCount = 0;

            const int PAGE_SIZE = 100;

            buildingCount = _intDBContext.Buildings.Count();
            if (buildingCount <= 0)
            {
                return muleBuildingToDRABulding;
            }

            var totalPages = Math.Floor((buildingCount + PAGE_SIZE - 1f) / PAGE_SIZE);
            for (var page = 0; page < totalPages; page++)
            {
                var mulesoftBuildingData = _intDBContext.Buildings
                    .Skip(page * PAGE_SIZE)
                    .Take(PAGE_SIZE)
                    .Include(n => n.Contact)
                    .AsNoTracking()
                    .ToList();

                muleBuildingToDRABulding.AddRange(DraBuildingDataMap(mulesoftBuildingData));
            }

            muleBuildingToDRABulding.ForEach(x => x.Id = 0);

            return muleBuildingToDRABulding;
        }
        private List<MuleBuildingToDRABulding> DraBuildingDataMap(List<Building> mulesoftBuildingData)
        {
            List<MuleBuildingToDRABulding> muleBuildingToDRABulding = new List<MuleBuildingToDRABulding>();

            muleBuildingToDRABulding = mulesoftBuildingData.Select(
               x =>
                   new MuleBuildingToDRABulding
                   {
                       Building_id = x.BuildingId,
                       BuildingStatus = x.BuildingStatus,
                       BuildingName = x.BuildingName,
                       BuildingShortName = x.BuildingShortName,
                       Site = x.Site,
                       Ownership = x.Ownership,
                       OwnerOther = x.OwnerOther,
                       AddressLine1 = x.Contact.AddressLine1,
                       AddressLine2 = x.Contact.AddressLine2,
                       City = x.Contact.City,
                       StateProvinceCode = x.Contact.StateProvinceCode,
                       PostalCode = x.Contact.PostalCode,
                       AcademicUnit_id = x.AcademicUnitId,
                       PrimaryUsageType = x.PrimaryUsageType,
                       SecondaryUsageType = x.SecondaryUsageType
                   }
               ).ToList();

            return muleBuildingToDRABulding;
        }
        #endregion

        #region Floor 
        public async Task<List<MuleFloorToDRAFloor>> GetAllFloorsAsync()
        {
            var responseValue = await _locationProvider.GetFloorsAsync(_intDBContext);

            if(responseValue == 0)
            { 
                return new List<MuleFloorToDRAFloor>(); 
            }

            var muleFloorToDRAFloor = new List<MuleFloorToDRAFloor>();
            var floorCount = 0;

            const int PAGE_SIZE = 100;

            floorCount = _intDBContext.Floors.Count();
            if (floorCount <= 0)
            {
                return muleFloorToDRAFloor;
            }

            var totalPages = Math.Floor((floorCount + PAGE_SIZE - 1f) / PAGE_SIZE);
            for (var page = 0; page < totalPages; page++)
            {
                var mulesoftFloorData = _intDBContext.Floors
                    .Skip(page * PAGE_SIZE)
                    .Take(PAGE_SIZE)
                    .AsNoTracking()
                    .ToList();

                muleFloorToDRAFloor.AddRange(DraFloorDataMap(mulesoftFloorData));

            }

            muleFloorToDRAFloor.ForEach(x => x.Id = 0);

            return muleFloorToDRAFloor;
        }
        private List<MuleFloorToDRAFloor> DraFloorDataMap(List<BuildingFloor> mulesoftFloorData)
        {
            List<MuleFloorToDRAFloor> muleFloorToDRAFloor = new List<MuleFloorToDRAFloor>();

            muleFloorToDRAFloor = mulesoftFloorData.Select(
               x =>
                   new MuleFloorToDRAFloor
                   {
                       Building_Id = x.BuildingId,
                       Floor_Id = x.FloorId,
                       FloorStatus = x.FloorStatus,
                       FloorName = x.FloorName,
                   }
               ).ToList();

            return muleFloorToDRAFloor;
        }

        #endregion Floor 

        #region Room 
        public async Task<List<MuleRoomToDRARoom>> GetAllRoomsAsync()
        {

            var responseValue = await _locationProvider.GetRoomsAsync(_intDBContext);

            if (responseValue == 0)
            {
                return new List<MuleRoomToDRARoom>();
            }

            var muleRoomToDRARoom = new List<MuleRoomToDRARoom>();
            var roomCount = 0;

            const int PAGE_SIZE = 100;

            roomCount = _intDBContext.Rooms.Count();
            if (roomCount <= 0)
            {
                return muleRoomToDRARoom;
            }

            var totalPages = Math.Floor((roomCount + PAGE_SIZE - 1f) / PAGE_SIZE);
            for (var page = 0; page < totalPages; page++)
            {
                var mulesoftRoomData = _intDBContext.Rooms
                    .Skip(page * PAGE_SIZE)
                    .Take(PAGE_SIZE)
                    .AsNoTracking()
                    .ToList();

                muleRoomToDRARoom.AddRange(DraRoomDataMap(mulesoftRoomData));
            }

            return muleRoomToDRARoom;
        }
        private List<MuleRoomToDRARoom> DraRoomDataMap(List<BuildingRoom> mulesoftRoomData)
        {
            List<MuleRoomToDRARoom> muleRoomToDRARoom = new List<MuleRoomToDRARoom>();

            muleRoomToDRARoom = mulesoftRoomData.Select(
               x =>
                   new MuleRoomToDRARoom
                   {
                       Building_Id = x.BuildingId,
                       Floor_Id = x.FloorId,
                       Room_Id = x.RoomId,
                       RoomStatus = x.RoomStatus,
                       RoomName = x.RoomName,
                       RoomType = x.RoomType,
                       RoomTypeDesc = x.RoomTypeDesc,
                       RoomCategory = x.RoomCategory,
                       RoomCategoryDesc = x.RoomCategoryDesc,
                       OccupiableIndicator = x.OccupiableIndicator,
					   Capacity = x.Capacity,
                       AcademicUnit_Id = x.AcademicUnitID,
                       UsageType = x.UsageType
                   }
               ).ToList();

            return muleRoomToDRARoom;
        }

        public List<MuleRoomToDRARoom> GetAllLastRunRooms()
        {

            var muleRoomToDRARoom = new List<MuleRoomToDRARoom>();
            var roomCount = 0;

            const int PAGE_SIZE = 100;

            roomCount = _intDBContext.LastRunRooms.Count();
            if (roomCount <= 0)
            {
                return muleRoomToDRARoom;
            }

            var totalPages = Math.Floor((roomCount + PAGE_SIZE - 1f) / PAGE_SIZE);
            for (var page = 0; page < totalPages; page++)
            {
                var mulesoftRoomData = _intDBContext.LastRunRooms
                    .Skip(page * PAGE_SIZE)
                    .Take(PAGE_SIZE)
                    .AsNoTracking()
                    .ToList();

                muleRoomToDRARoom.AddRange((mulesoftRoomData));
            }
            muleRoomToDRARoom.ForEach(x => x.Id = 0);
            return muleRoomToDRARoom;
        }

        public void TruncateLastRunRoomData()
        {
            FormattableString query = $"TRUNCATE TABLE LastRunRooms";
            _intDBContext.Database.ExecuteSqlInterpolated(query);
        }
        public void OverwriteLastRunRoomData(List<MuleRoomToDRARoom> mulesoftRoomData)
        {
            ExecuteInEFCoreTransaction(() => _intDBContext.LastRunRooms.AddRange(mulesoftRoomData));
        }

        private void ExecuteInEFCoreTransaction(Action action)
        {
            using (var transaction = _intDBContext.Database.BeginTransaction())
            {
                try
                {
                    action();
                    _intDBContext.SaveChanges();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
        #endregion Room 
    }
}
