using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft.Services
{
    public interface ILocationHttpService : IHttpService
    {
        Task<BuildingsResponse> GetBuildingsAsync(BuildingRequestOptions options);
        Task<BuildingFloorsResponse> GetFloorsAsync(FloorRequestOptions options);
        Task<BuildingRoomsResponse> GetRoomsAsync(RoomRequestOptions options);

        /// <summary>
        /// Calls the location/buildings API endpoint to fetch all buildings.
        /// </summary>
        /// <returns>A <see cref="BuildingsResponse"/> instance containing the API response.</returns>
        Task<BuildingsResponse> GetAllBuildingsAsync();

        Task<BuildingFloorsResponse> GetAllFloorsAsync();

        Task<BuildingRoomsResponse> GetAllRoomsAsync();

        /// <summary>
        /// Calls the location/buildings/{id} API endpoint to fetch a single building.
        /// </summary>
        /// <param name="buildingId">A <see cref="string"/> value containing the building ID.</param>
        /// <returns>A <see cref="BuildingResponse"/> instance containing the building, if it exists.</returns>
        Task<BuildingResponse> GetBuildingByIdAsync(string buildingId);

        Task<BuildingFloorsResponse> GetFloorsByBuildingIdAsync(string buildingId);

        Task<BuildingRoomsResponse> GetRoomsByBuildingFloorIdAsync(string buildingId, string floorId);
        Task<LocationsResponse> GetLocationsAsync(LocationRequestOptions options);
        Task<LocationsResponse> GetLocationsFromUrlAsync(string url);
    }

    public class LocationHttpService : BaseHttpService, ILocationHttpService
    {
        private readonly ILocationRequestFactory _requestFactory;

        public LocationHttpService(ILocationRequestFactory requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        /// <inheritdoc />
        public async Task<BuildingsResponse> GetAllBuildingsAsync()
        {
            var request = _requestFactory.CreateGetBuildingsRequest();

            var response = await CallEndpointWithRequest<BuildingsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<BuildingsResponse> GetBuildingsAsync(BuildingRequestOptions options)
        {
            var request = _requestFactory.CreateGetBuildingsRequest(options);

            var response = await CallEndpointWithRequest<BuildingsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<BuildingFloorsResponse> GetAllFloorsAsync()
        {
            var request = _requestFactory.CreateGetFloorsRequest();

            var response = await CallEndpointWithRequest<BuildingFloorsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<BuildingRoomsResponse> GetAllRoomsAsync()
        {
            var request = _requestFactory.CreateGetRoomsRequest();

            var response = await CallEndpointWithRequest<BuildingRoomsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        /// <inheritdoc />
        public async Task<BuildingResponse> GetBuildingByIdAsync(string buildingId)
        {
            var request = _requestFactory.CreateGetBuildingsRequest(buildingId);

            var response = await CallEndpointWithRequest<BuildingResponse>(request);

            return response;
        }

        public async Task<BuildingFloorsResponse> GetFloorsByBuildingIdAsync(string buildingId)
        {
            var request = _requestFactory.CreateGetBuildingFloorsRequest(buildingId);

            var response = await CallEndpointWithRequest<BuildingFloorsResponse>(request);

            return response;
        }

        public async Task<BuildingRoomsResponse> GetRoomsByBuildingFloorIdAsync(string buildingId, string floorId)
        {
            var request = _requestFactory.CreateGetBuildingFloorRoomsRequest(buildingId, floorId);

            var response = await CallEndpointWithRequest<BuildingRoomsResponse>(request);

            return response;
        }

        public async Task<BuildingFloorsResponse> GetFloorsAsync(FloorRequestOptions options)
        {
            var request = _requestFactory.CreateGetFloorsRequest(options);

            var response = await CallEndpointWithRequest<BuildingFloorsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<BuildingRoomsResponse> GetRoomsAsync(RoomRequestOptions options)
        {
            var request = _requestFactory.CreateGetRoomsRequest(options);

            var response = await CallEndpointWithRequest<BuildingRoomsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<LocationsResponse> GetLocationsAsync(LocationRequestOptions options)
        {
            var request = _requestFactory.CreateGetLocationsRequest(options);
            LogInformation($"PeriodsHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<LocationsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<LocationsResponse> GetLocationsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"PeriodsHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<LocationsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

    }
}
