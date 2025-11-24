using System;
using System.Net.Http;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain.Locations;

namespace EA.Mulesoft.Factories
{
    public interface ILocationRequestFactory
    {
        /// <summary>
        /// Creates the request message for querying the buildings/floors endpoint.
        /// </summary>
        /// <returns>An <see cref="HttpRequestMessage"/> to be used for an API request.</returns>
        HttpRequestMessage CreateGetBuildingFloorsRequest(string buildingId, string floorId = null);

        /// <summary>
        /// Creates the request message for querying the buildings/floors/rooms endpoint.
        /// </summary>
        /// <returns>An <see cref="HttpRequestMessage"/> to be used for an API request.</returns>
        HttpRequestMessage CreateGetBuildingFloorRoomsRequest(string buildingId, string floorId, string roomId = null);

        /// <summary>
        /// Creates the request message for querying the buildings endpoint.
        /// </summary>
        /// <returns>An <see cref="HttpRequestMessage"/> to be used for an API request.</returns>
        HttpRequestMessage CreateGetBuildingsRequest(string buildingId = null);

        /// <summary>
        /// Creates the request message for querying the all floors endpoint (independent of building).
        /// </summary>
        /// <returns>An <see cref="HttpRequestMessage"/> to be used for an API request.</returns>
        HttpRequestMessage CreateGetFloorsRequest();

        /// <summary>
        /// Creates the request message for querying the all rooms endpoint (independent of building/floor).
        /// </summary>
        /// <returns>An <see cref="HttpRequestMessage"/> to be used for an API request.</returns>
        HttpRequestMessage CreateGetRoomsRequest();

        HttpRequestMessage CreateGetBuildingsRequest(BuildingRequestOptions buildingRequestOptions);
        HttpRequestMessage CreateGetFloorsRequest(FloorRequestOptions floorRequestOptions);
        HttpRequestMessage CreateGetRoomsRequest(RoomRequestOptions roomRequestOptions);
        HttpRequestMessage CreateGetLocationsRequest(LocationRequestOptions locationRequestOptions);
        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }

    public class LocationRequestFactory : BaseRequestFactory, ILocationRequestFactory
    {
        public const string ENDPOINT_NAME = "Location";
        private ILocationsQueryStringHelper _queryStringHelper;

        public LocationRequestFactory(ILocationsQueryStringHelper queryStringHelper, ISecretsProvider secretsProvider, IAuthorizationService authorizationService, IMulesoftConfigurationProvider mulesoftConfigurationProvider)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        /// <inheritdoc />
        public HttpRequestMessage CreateGetBuildingFloorRoomsRequest(string buildingId, string floorId, string roomId = null)
        {
            var path = $"/{API_VERSION}/location/buildings/{buildingId}/floors/{floorId}/rooms";
            if (!string.IsNullOrEmpty(roomId))
            {
                path += $"/{roomId}";
            }

            return CreateRequestForPath(path);
        }

        /// <inheritdoc />
        public HttpRequestMessage CreateGetBuildingFloorsRequest(string buildingId, string floorId = null)
        {
            var path = $"/{API_VERSION}/location/buildings/{buildingId}/floors";
            if (!string.IsNullOrEmpty(floorId))
            {
                path += $"/{floorId}";
            }

            return CreateRequestForPath(path);
        }

        /// <inheritdoc />
        public HttpRequestMessage CreateGetBuildingsRequest(string buildingId = null)
        {
            var path = $"/{API_VERSION}/location/buildings";
            if (!string.IsNullOrEmpty(buildingId))
            {
                path += $"/{buildingId}";
            }

            return CreateRequestForPath(path);
        }        

        public HttpRequestMessage CreateGetBuildingsRequest(BuildingRequestOptions buildingRequestOptions) 
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(buildingRequestOptions);

            var path = $"/{API_VERSION}/location/buildings";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");

        }

        public HttpRequestMessage CreateGetFloorsRequest(FloorRequestOptions floorRequestOptions)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(floorRequestOptions);

            var path = $"/{API_VERSION}/location/floors";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");

        }

        /// <inheritdoc />
        public HttpRequestMessage CreateGetFloorsRequest()
        {
            var path = $"/{API_VERSION}/location/floors";

            return CreateRequestForPath(path);
        }

        /// <inheritdoc />
        public HttpRequestMessage CreateGetRoomsRequest()
        {
            var path = $"/{API_VERSION}/location/rooms";

            return CreateRequestForPath(path);
        }

        public HttpRequestMessage CreateGetRoomsRequest(RoomRequestOptions roomRequestOptions)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(roomRequestOptions);

            var path = $"/{API_VERSION}/location/rooms";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");

        }

        public HttpRequestMessage CreateGetLocationsRequest(LocationRequestOptions locationRequestOptions)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(locationRequestOptions);

            var param = string.IsNullOrEmpty(locationRequestOptions.LocationId) ? string.Empty : $"/{locationRequestOptions.LocationId}";
            var path = $"/{API_VERSION}/location/locations{param}";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");

        }
    }
}
