using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain.Locations;
using EA.Mulesoft.Providers;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly ILocationProvider _locationProvider;

        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public LocationController(ILocationProvider locationProvider, IntDbContext sampleContext)
        {
            _locationProvider = locationProvider;
            _locationProvider.SetCorrelationId(Guid.NewGuid().ToString());
            _sampleContext = sampleContext;
        }

        [HttpGet("building/{buildingId}")]
        public async Task<IActionResult> GetBuilding(string buildingId)
        {
            var result = await _locationProvider.GetBuildingByIdAsync(buildingId);
            if (result?.Errors != null && result.Errors.Any())
            {
                var messages = result.Errors.Select(e => e.Detail).ToList();
                return NotFound(string.Join('\n', messages));
            }

            return Ok($"Successfully retrieved building {result.Building.BuildingId}.");
        }

        [HttpGet("buildings")]
        public async Task<IActionResult> GetBuildings([FromQuery] bool includeHierarchy = false)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetBuildings() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _locationProvider.GetBuildingsAsync(_sampleContext, includeHierarchy, LocationProviderCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var buildingId = _sampleContext.Buildings.First().BuildingId;
            _resultsBuilder.AppendLine($"Get floors for building {buildingId}: /Location/building/{buildingId}/floors");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpGet("buildings/options")]
        public async Task<IActionResult> GetBuildings([FromQuery] string? site, string? spaceOffice,
            string? buildingStatus, bool resetSchema = true, bool includeHierarchy = false)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetBuildings() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var option = new BuildingRequestOptions()
            {
                Site = site,
                SpaceOffice = spaceOffice,
                BuildingStatus = buildingStatus
            };
            var result = await _locationProvider.GetBuildingsAsync(option, _sampleContext, includeHierarchy, resetSchema: resetSchema);
            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");
            return Ok(_resultsBuilder.ToString());
        }

        [HttpGet("building/{buildingId}/floors")]
        public async Task<IActionResult> GetBuildingFloors(string buildingId)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetBuildingFloors() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _locationProvider.GetFloorsByBuildingIdAsync(buildingId);

            _resultsBuilder.AppendLine($"Total records processed: {result.Count()}.");

            var firstFloor = result.First();
            _resultsBuilder.AppendLine($"Get rooms for floor {firstFloor.BuildingId}/{firstFloor.FloorId}: /Location/building/{firstFloor.BuildingId}/floors/{firstFloor.FloorId}/rooms");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpGet("floors")]
        public async Task<IActionResult> GetFloors()
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetFloors() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _locationProvider.GetFloorsAsync(_sampleContext, LocationProviderCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var firstFloor = _sampleContext.Floors.First();
            _resultsBuilder.AppendLine($"Get rooms for floor {firstFloor.BuildingId}/{firstFloor.FloorId}: /Location/building/{firstFloor.BuildingId}/floors/{firstFloor.FloorId}/rooms");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpGet("floors/options")]
        public async Task<IActionResult> GetFloors([FromQuery] string deltaFrom = "2023-10-19T17:16:14Z")
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetFloors() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var option = new FloorRequestOptions()
            {
                DeltaFrom = DateTimeOffset.Parse(deltaFrom)
            };
            var result = await _locationProvider.GetFloorsAsync(option, _sampleContext);
            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpGet("building/{buildingId}/floors/{floorId}/rooms")]
        public async Task<IActionResult> GetFloorRooms(string buildingId, string floorId)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetFloorRooms() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _locationProvider.GetRoomsByBuildingFloorIdAsync(buildingId, floorId);

            _resultsBuilder.AppendLine($"Total records processed: {result.Count()}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpGet("rooms")]
        public async Task<IActionResult> GetRooms()
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetRooms() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _locationProvider.GetRoomsAsync(_sampleContext, LocationProviderCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpGet("rooms/options")]
        public async Task<IActionResult> GetRooms([FromQuery] string? roomType, string? roomCategory, int? minRoomCapacity, int? isAcademic, string? academicUnitId)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetRooms() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");
            var option = new RoomRequestOptions()
            {
                RoomType = roomType,
                RoomCategory = roomCategory,
                MinRoomCapacity = minRoomCapacity,
                IsAcademic = isAcademic,
                AcademicUnitId = academicUnitId
            };
            var result = await _locationProvider.GetRoomsAsync(option, _sampleContext);
            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpGet("locations")]
        public async Task<IActionResult> GetLocations([FromQuery] LocationRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetBuildings() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");


            var result = await _locationProvider.GetLocationsAsync(options, _sampleContext, LocationProviderCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var location = GetSomeLocations().First();
            _resultsBuilder.AppendLine($"Get locations returned locationId: {location.LocationId}");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        private void LocationProviderCallback()
        {
            var callbackTime = DateTime.Now;

            _resultsBuilder.AppendLine($"Callback invoked. Execution time: {Math.Round(callbackTime.Subtract(_startTime).TotalMinutes, 1)} minutes, ({Math.Round(callbackTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");
            _resultsBuilder.AppendLine($"\tCurrent Memory: {GC.GetTotalMemory(false) / 1024}KB. GCs Gen0:{GC.CollectionCount(0)} Gen1:{GC.CollectionCount(1)} Gen2:{GC.CollectionCount(2)}");
        }

        private int GetSomeBuildings()
        {
            var buildings = _sampleContext.Buildings
                .Include(b => b.Contact)
                .Include(b => b.Floors)
                .ThenInclude(f => f.Rooms)
                .Take(500)
                .AsNoTracking()
                .ToList();

            return buildings.Count;
        }

        private List<Location> GetSomeLocations()
        {
            return _sampleContext.Locations
                .Include(l => l.Contact)
                .ThenInclude(c => c.Address)
                .Include(l => l.LocationTypes)
                .Take(500)
                .AsNoTracking()
                .ToList();
        }
    }
}