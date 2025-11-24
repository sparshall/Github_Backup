using archtopmwloc.Data;
using archtopmwloc.Models;
using archtopmwloc.Options;
using EA.Email.Validation;
using EA.Mulesoft.Models.Domain.Locations;
using EA.Mulesoft.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace archtopmwloc
{
    public interface ILocationManager
    {
        Task<int> GetAllLocationAsync();
        List<MuleBuildingToDRABulding> GetAllBuilding(List<ValidationError> validationError);
        List<MuleFloorToDRAFloor> GetAllFloors(List<ValidationError> validationError);
        string CorrelationId { get; set; }
    }
    public class LocationManager : ILocationManager
    {
        private readonly ILocationProvider _locationProvider;
        private readonly IntegrationContext _intDBContext;
        private readonly ILogger _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private string correlationId;

        public LocationManager(ILocationProvider locationProvider,
            IntegrationContext intDBContext,
            ILogger<MuleBuildingToDRABulding> logger,
            DRATaskOptions draTaskOptions
            )
        {
            _locationProvider = locationProvider;
            _intDBContext = intDBContext;
            _logger = logger;
            _draTaskOptions = draTaskOptions;
        }

        public string CorrelationId
        {
            get { return correlationId; }
            set
            {
                correlationId = value;
                _locationProvider.SetCorrelationId(value);
            }
        }
        public async Task<int> GetAllLocationAsync()
        {
            var responseValue = 0;
            responseValue = await _locationProvider.GetBuildingsAsync(_intDBContext, true);
            return responseValue;
        }

        #region [ ======== Building Logic =========]
        public List<MuleBuildingToDRABulding> GetAllBuilding(List<ValidationError> validationError)
        {
            var DRAId = _draTaskOptions.TaskID;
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

                List<MuleBuildingToDRABulding> list = DraBuildingDataMap(mulesoftBuildingData);

                foreach (var Building in list)
                {
                    if (!Building.IsValid(ValidationSeverity.Information))
                    {
                        Building.Status = MulsoftLocationToPMWebStatusEnum.ValidationFailed.ToString();
                        Building.Message = "Building Error: ObjectIdentifier=" + Building.ObjectIdentifier + "Error Messages: " + string.Join(",", Building.Errors.Select(t => t.Message));
                        validationError.AddRange(Building.Errors);
                    }
                    else
                    {
                        muleBuildingToDRABulding.Add(Building);
                    }
                }
            }

            return muleBuildingToDRABulding;
        }

        private List<MuleBuildingToDRABulding> DraBuildingDataMap(List<Building> mulesoftBuildingData)
        {
            List<MuleBuildingToDRABulding> muleBuildingToDRABulding = new List<MuleBuildingToDRABulding>();
            try
            {
                muleBuildingToDRABulding = mulesoftBuildingData.Select(
                    x =>
                  new MuleBuildingToDRABulding
                  {
                      Building_id = x.BuildingId,
                      BuildingStatus = x.BuildingStatus,
                      BuildingName = x.BuildingName,
                      Site = LocationTypeMapping(x.Site),
                      AddressLine1 = x.Contact.AddressLine1,
                      AddressLine2 = x.Contact.AddressLine2,
                      City = x.Contact.City,
                      StateProvinceCode = x.Contact.StateProvinceCode,
                      PostalCode = x.Contact.PostalCode,
                      AreaInteriorGross = x.AreaExteriorGross,
                      AreaOccupiable = x.AreaOccupiable
                  }
              ).ToList();

                return muleBuildingToDRABulding;
            }
            catch (Exception ex)
            {
                var message = ex.ToString();
                var DRAId = _draTaskOptions.TaskID;
                _logger.LogError($"{DRAId}, {CorrelationId}, Error mapping Building to MuleBuilding " + message); 
                List<MuleBuildingToDRABulding> list = new List<MuleBuildingToDRABulding>();
                return list;
            }
        }
        #endregion
        #region [ ======== Floor Logic =========] 
        public List<MuleFloorToDRAFloor> GetAllFloors(List<ValidationError> validationError)
        {
            var DRAId = _draTaskOptions.TaskID;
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

                var floorperpagelist = (DraFloorDataMap(mulesoftFloorData));

                foreach (var floor in floorperpagelist)
                {
                    if (!floor.IsValid(ValidationSeverity.Information))
                    {
                        floor.Status = MulsoftLocationToPMWebStatusEnum.ValidationFailed.ToString();
                        floor.Message = "Floor Error: ObjectIdentifier=" + floor.ObjectIdentifier + "Error Messages: " + string.Join(",", floor.Errors.Select(t => t.Message));
                        validationError.AddRange(floor.Errors);
                    }
                    else
                    {
                        muleFloorToDRAFloor.Add(floor);
                    }
                }
            }

            return muleFloorToDRAFloor;
        }

        private List<MuleFloorToDRAFloor> DraFloorDataMap(List<BuildingFloor> mulesoftFloorData)
        {
            List<MuleFloorToDRAFloor> muleFloorToDRAFloor = new List<MuleFloorToDRAFloor>();
            try
            {
                muleFloorToDRAFloor = mulesoftFloorData.Select(
                   x =>
                       new MuleFloorToDRAFloor
                       {
                           Building_Id = x.BuildingId,
                           Floor_Id = x.BuildingId + '-' + x.FloorId,
                           FloorStatus = x.FloorStatus,
                           FloorName = x.FloorStatus.ToLowerInvariant() != "active" ? x.FloorName + " (Deleted)" : x.FloorName,
                           LocationID = LocationTypeMapping(GetBuildingById(x.BuildingId)?.Site)
                       }
                   ).ToList();
            }
            catch (Exception ex)
            {
                var message = ex.ToString();
                var DRAId = _draTaskOptions.TaskID;
                _logger.LogError($"{DRAId}, {CorrelationId}, Error mapping Floor to MuleFloor." + message); 
                List<MuleFloorToDRAFloor> list = new List<MuleFloorToDRAFloor>();
                return list;
            }
            return muleFloorToDRAFloor;
        }

        public Building GetBuildingById(string buildingId)
        {
            var building
                = _intDBContext.Buildings
                    .Where(x => x.BuildingId == buildingId)
                    .AsNoTracking()
                    .FirstOrDefault();

            return building;
        }

        #endregion Floor 

        public string LocationTypeMapping(string type)
        {
            var typeVal = string.Empty;

            switch (type)
            {
                case "Medical Exterior":
                    typeVal = "E";
                    break;
                case "Medical Offsite":
                    typeVal = "F";
                    break;
                case "Danforth":
                    typeVal = "H";
                    break;
                case "Medical":
                    typeVal = "M";
                    break;
                case "North Campus":
                    typeVal = "N";
                    break;
                case "Other":
                    typeVal = "O";
                    break;
                case "South Forty":
                    typeVal = "S";
                    break;
                case "Tyson":
                    typeVal = "T";
                    break;
                case "South Campus":
                    typeVal = "U";
                    break;
                case "West Campus":
                    typeVal = "W";
                    break;
                default:
                    typeVal = string.Empty;
                    break;
            }
            return typeVal;
        }
    }
}



