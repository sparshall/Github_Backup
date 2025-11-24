using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Locations;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.Services
{
    public interface ILocationService
    {
        Task<BuildingResponse> GetBuildingByIdAsync(string buildingId);

        /// <summary>
        /// Gets <see cref="Building"/> results from the Mulesoft API and saves them to a database using the specified <see cref="DbContext"/> instance,
        /// invoking the optional callback <see cref="Action"/> after saving each page.
        /// </summary>
        /// <param name="dbContext">A <see cref="DbContext"/> instance through which database operations will be performed.</param>
        /// <param name="callback">An optional <see cref="Action"/> delegate to be executed after each page of results is saved.</param>
        /// <returns>An <see cref="int"/> value containing the total number of records processed.</returns>
        Task<int> GetBuildingsAsync(DbContext dbContext, BuildingRequestOptions buildingRequestOptions, bool includeHierarchy = false, Action callback = null, bool resetSchema = true);
        Task<int> GetFloorsAsync(DbContext dbContext, FloorRequestOptions floorOptions, Action callback = null, bool resetSchema = true);

        Task<IList<BuildingFloor>> GetFloorsByBuildingIdAsync(string buildingId);

        Task<int> GetRoomsAsync(DbContext dbContext, RoomRequestOptions roomOptions, Action callback = null, bool resetSchema = true);

        Task<IList<BuildingRoom>> GetRoomsByBuildingFloorIdAsync(string buildingId, string floorId);
        Task<int> GetLocationsAsync(LocationRequestOptions locationOptions, DbContext dbContext, Action callback = null, bool resetSchema = true);
    }

    public class LocationService : BaseService<ILocationService>, ILocationService
    {
        public const string LOCATION_FAIL = "Failed to get Location Information";
        public const string LOCATION_SUCCESS = "Successfully fetched Location information from Mulesoft";
        public const string INVALID_COMBINATION = "EA.Mulesoft: Invalid parameters: if includeHierarchy = true, resetSchema must also = true";

        private readonly ILocationHttpService _httpService;
        private readonly ICorrelationIdManager _correlationIdManager;

        public LocationService(ILoggerWrapper<ILocationService> logger, ILocationHttpService httpService, ICorrelationIdManager correlationIdManager)
            : base(logger)
        {
            _httpService = httpService;
            _correlationIdManager = correlationIdManager;
        }

        private async Task<IList<BuildingFloor>> GetAllFloorsAsync()
        {
            var response = await _httpService.GetAllFloorsAsync();

            return response.Data;
        }

        private async Task<IList<BuildingRoom>> GetAllRoomsAsync()
        {
            var response = await _httpService.GetAllRoomsAsync();

            return response.Data;
        }

        /// <inheritdoc />
        public async Task<BuildingResponse> GetBuildingByIdAsync(string buildingId)
        {
            return await _httpService.GetBuildingByIdAsync(buildingId);
        }

        /// <inheritdoc />
        public async Task<int> GetBuildingsAsync(DbContext dbContext, BuildingRequestOptions buildingOptions, 
            bool includeHierarchy = false, Action callback = null, bool resetSchema = true)
        {
            if (includeHierarchy && !resetSchema)
                throw new ArgumentException(INVALID_COMBINATION);

            try
            {
                if (resetSchema) 
                    await InitializeDatabaseSchemaAsync<Building>(dbContext, BaseLocation.SCHEMA);

                BuildingsResponse response = buildingOptions == null
                    ? await _httpService.GetAllBuildingsAsync()
                    : await _httpService.GetBuildingsAsync(buildingOptions);

                var recordsProcessed = response?.Data?.Count() ?? 0;

                if (response.Errors != null && response.Errors.Any())
                {
                    foreach (var e in response.Errors)
                    {
                        LogWarning($"{e.Title}/{e.Status}:{e.Detail}");
                    }
                }
                else
                {
                    IList<IGrouping<string, BuildingFloor>> floorsByBuilding = null;
                    IList<IGrouping<BuildingRoomKey, BuildingRoom>> roomsByBuildingFloor = null;
                    if (includeHierarchy)
                    {
                        /**
                         * Because there's no filtering on buildings and we always get the entire set,
                         * including the hierarchy is easiest when we have all of the results available
                         * and can correlate them by IDs in groups. Fetch all floors and all rooms here
                         * and add them in a nested loop that can be managed as a single pass over
                         * multiple result sets. I think this is more efficient (willisj).
                         * 
                         * Even with filtering, its more efficent to get the entire floor/room set unless the number of buildings is very small (DanR)
                         */
                        // Group floors in numerical order by building.
                        floorsByBuilding = (await GetAllFloorsAsync())?.OrderBy(f => f.FloorId)?.GroupBy(f => f.BuildingId)?.ToList();
                        // Group rooms in numerical order by building & floor (composite key).
                        roomsByBuildingFloor = (await GetAllRoomsAsync()).OrderBy(r => r.RoomId).GroupBy(r => new BuildingRoomKey(r.BuildingId, r.FloorId)).ToList();
                    }

                    // Page through results so callback can be invoked over a potentially long-running process.
                    const int PAGE_SIZE = 100; // Current result set is about 709 buildings, so not gigantic.

                    var totalPages = Math.Floor((response.Data.Count() + PAGE_SIZE - 1f) / PAGE_SIZE);
                    for (var page = 0; page < totalPages; page++)
                    {
                        var buildings = response.Data
                            .OrderBy(b => b.BuildingId)
                            .Skip(page * PAGE_SIZE)
                            .Take(PAGE_SIZE)
                            .ToList();

                        /**
                         * If the hierarchy doesn't need to be included, all of this will be skipped and the paging strategy will
                         * simply ensure that the data is saved in chunks and the callback is fired for reporting/logging purposes.
                         */
                        if (includeHierarchy)
                        {
                            foreach (var building in buildings)
                            {
                                // Add floors to building.
                                building.Floors.AddRange(floorsByBuilding
                                                            .Where(g => string.Equals(g.Key, building.BuildingId, StringComparison.OrdinalIgnoreCase))?
                                                            .SelectMany(g => g)?
                                                            .ToList()
                                                        );
                                foreach (var floor in building.Floors)
                                {
                                    var key = new BuildingRoomKey(floor.BuildingId, floor.FloorId);
                                    // Add rooms to floor.
                                    floor.Rooms.AddRange(roomsByBuildingFloor
                                                            .Where(g => g.Key.Equals(key))?
                                                            .SelectMany(g => g)?
                                                            .ToList()
                                                        );
                                }
                            }
                        }

                        using (var contextWrapper = DbContextWrapper<Building>.GetTransientDbContext(dbContext))
                        {
                            await contextWrapper.Set<Building>().AddRangeAsync(buildings);

                            await SaveResultsToDatabaseAsync(contextWrapper);
                        }

                        // If provided, invoke the callback method.
                        callback?.Invoke();
                    }
                }

                LogInformation(LOCATION_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(LOCATION_FAIL, ex);
                return -1;
            }
        }

        public async Task<int> GetFloorsAsync(DbContext dbContext, FloorRequestOptions floorOptions, Action callback = null, bool resetSchema = true)
        {
            try
            {
                // Because Building is the root entity of this schema,always initialize from Building.
                if (resetSchema)
                    await InitializeDatabaseSchemaAsync<Building>(dbContext, BaseLocation.SCHEMA);

                BuildingFloorsResponse response = floorOptions == null
                    ? await _httpService.GetAllFloorsAsync()
                    : await _httpService.GetFloorsAsync(floorOptions);                

                var recordsProcessed = response?.Data?.Count() ?? 0;

                if (response.Errors != null && response.Errors.Any())
                {
                    foreach (var e in response.Errors)
                    {
                        LogInformation($"{e.Title}/{e.Status}:{e.Detail}");
                    }
                }
                else
                {
                    using (var contextWrapper = DbContextWrapper<BuildingFloor>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<BuildingFloor>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();
                }

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(LOCATION_FAIL, ex);
                return -1;
            }
        }

        public async Task<IList<BuildingFloor>> GetFloorsByBuildingIdAsync(string buildingId)
        {
            try
            {
                var response = await _httpService.GetFloorsByBuildingIdAsync(buildingId);

                if (response.Errors != null && response.Errors.Any())
                {
                    foreach (var e in response.Errors)
                    {
                        LogWarning($"{e.Title}/{e.Status}:{e.Detail}");
                    }
                }

                return response.Data;
            }
            catch (Exception ex)
            {
                LogFatal(LOCATION_FAIL, ex);
                throw ex;
            }
        }

        public async Task<int> GetRoomsAsync(DbContext dbContext, RoomRequestOptions roomOptions, Action callback = null, bool resetSchema = true)
        {
            try
            {
                // Because Building is the root entity of this schema,always initialize from Building.
                if (resetSchema)
                    await InitializeDatabaseSchemaAsync<Building>(dbContext, BaseLocation.SCHEMA);

                BuildingRoomsResponse response = roomOptions == null
                    ? await _httpService.GetAllRoomsAsync()
                    : await _httpService.GetRoomsAsync(roomOptions);

                var recordsProcessed = response?.Data?.Count() ?? 0;

                if (response.Errors != null && response.Errors.Any())
                {
                    foreach (var e in response.Errors)
                    {
                        LogInformation($"{e.Title}/{e.Status}:{e.Detail}");
                    }
                }
                else
                {
                    using (var contextWrapper = DbContextWrapper<BuildingRoom>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<BuildingRoom>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();
                }

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(LOCATION_FAIL, ex);
                return -1;
            }
        }

        public async Task<IList<BuildingRoom>> GetRoomsByBuildingFloorIdAsync(string buildingId, string floorId)
        {
            try
            {
                var response = await _httpService.GetRoomsByBuildingFloorIdAsync(buildingId, floorId);

                if (response.Errors != null && response.Errors.Any())
                {
                    foreach (var e in response.Errors)
                    {
                        LogWarning($"{e.Title}/{e.Status}:{e.Detail}");
                    }
                }

                return response.Data;
            }
            catch (Exception ex)
            {
                LogFatal(LOCATION_FAIL, ex);
                throw ex;
            }
        }

        public async Task<int> GetLocationsAsync(LocationRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            try
            {
                if (resetSchema)
                    await InitializeDatabaseSchemaAsync<Location>(dbContext, Location.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                do
                {
                    var response = await (string.IsNullOrEmpty(nextPage)
                        ? _httpService.GetLocationsAsync(options)
                        : _httpService.GetLocationsFromUrlAsync(nextPage));

                    var currentRecords = response?.Data?.Count() ?? 0;
                    recordsProcessed += currentRecords;
                    if (currentRecords == 0)
                    {
                        break;
                    }

                    using (var contextWrapper = DbContextWrapper<Location>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<Location>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }
                    callback?.Invoke();

                    nextPage = response.Links?.Next;
                }
                while (!string.IsNullOrEmpty(nextPage));

                LogInformation(LOCATION_SUCCESS);
                return recordsProcessed;

            }
            catch (Exception ex)
            {
                LogFatal(LOCATION_FAIL, ex);
                return -1;
            }
        }
    }
}
