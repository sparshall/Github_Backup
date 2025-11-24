using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.CustomExceptions;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Locations;
using EA.Mulesoft.Services;
using EA.Mulesoft.Validators;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.Providers
{
    public interface ILocationProvider : IBaseProvider
    {
        Task<BuildingResponse> GetBuildingByIdAsync(string buildingId);

        Task<int> GetBuildingsAsync(DbContext dbContext, bool includeHierarchy = false, Action callback = null, bool resetSchema = true);
        Task<int> GetBuildingsAsync(BuildingRequestOptions buildingOptions, DbContext dbContext, bool includeHierarchy = false, Action callback = null, bool resetSchema = true);

        Task<int> GetFloorsAsync(DbContext dbContext, Action callback = null, bool resetSchema = true);
        Task<int> GetFloorsAsync(FloorRequestOptions floorOptions, DbContext dbContext, Action callback = null, bool resetSchema = true);

        Task<IList<BuildingFloor>> GetFloorsByBuildingIdAsync(string buildingId);

        Task<int> GetRoomsAsync(DbContext dbContext, Action callback = null, bool resetSchema = true);
        Task<int> GetRoomsAsync(RoomRequestOptions roomOptions, DbContext dbContext, Action callback = null, bool resetSchema = true);

        Task<IList<BuildingRoom>> GetRoomsByBuildingFloorIdAsync(string buildingId, string floorId);
        /// <summary>
        /// This endpoints returns all location details configured in Workday.  Please keep in mind that Archibus is still the System of Record (SOR) 
        /// for location data, and that Workday does not receive all details in the regular push from Archibus to Workday.
        /// The primary use of this endpoint is to resolve LocationId values received from other Workday-sourced endpoints.
        /// </summary>
        Task<int> GetLocationsAsync(LocationRequestOptions locationOptions, DbContext dbContext, Action callback = null, bool resetSchema = true);

    }

    public class LocationProvider : BaseProvider, ILocationProvider
    {
        private readonly ILocationService _locationService;
        private readonly ILocationOptionsValidator _locationOptionsValidator;

        public LocationProvider(ILocationService locationService, ICorrelationIdManager correlationIdManager, ILocationOptionsValidator locationsOptionsValidator)
            : base(correlationIdManager)
        {
            _locationService = locationService;
            _locationOptionsValidator = locationsOptionsValidator;
        }

        public async Task<BuildingResponse> GetBuildingByIdAsync(string buildingId)
        {
            return await _locationService.GetBuildingByIdAsync(buildingId);
        }

        public async Task<int> GetBuildingsAsync(DbContext dbContext, bool includeHierarchy = false, Action callback = null, bool resetSchema = true)
        {
            var result = await _locationService.GetBuildingsAsync(dbContext, null, includeHierarchy, callback, resetSchema);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetBuildingsAsync(BuildingRequestOptions buildingOptions,
            DbContext dbContext, bool includeHierarchy = false, Action callback = null, bool resetSchema = true)
        {
            var errors = _locationOptionsValidator.ValidateBuildingRequestOptions(buildingOptions);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _locationService.GetBuildingsAsync(dbContext, buildingOptions, includeHierarchy, callback, resetSchema);

            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetFloorsAsync(DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            var result = await _locationService.GetFloorsAsync(dbContext, null, callback, resetSchema);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetFloorsAsync(FloorRequestOptions floorOptions, DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            var errors = _locationOptionsValidator.ValidateFloorRequestOptions(floorOptions);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _locationService.GetFloorsAsync(dbContext, floorOptions, callback, resetSchema);

            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<IList<BuildingFloor>> GetFloorsByBuildingIdAsync(string buildingId)
        {
            var result = await _locationService.GetFloorsByBuildingIdAsync(buildingId);

            return result;
        }

        public async Task<int> GetRoomsAsync(DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            var result = await _locationService.GetRoomsAsync(dbContext, null, callback, resetSchema);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<IList<BuildingRoom>> GetRoomsByBuildingFloorIdAsync(string buildingId, string floorId)
        {
            var result = await _locationService.GetRoomsByBuildingFloorIdAsync(buildingId, floorId);

            return result;
        }

        public async Task<int> GetRoomsAsync(RoomRequestOptions roomOptions, DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            var errors = _locationOptionsValidator.ValidateRoomRequestOptions(roomOptions);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _locationService.GetRoomsAsync(dbContext, roomOptions, callback, resetSchema);

            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetLocationsAsync(LocationRequestOptions locationOptions, DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            var errors = _locationOptionsValidator.ValidateLocationRequestOptions(locationOptions);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _locationService.GetLocationsAsync(locationOptions, dbContext, callback, resetSchema);

            return result;
        }

    }
}
