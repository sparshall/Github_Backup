using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Helpers
{
    public interface ILocationsQueryStringHelper
    {
        string ConvertOptionsToQueryString(BuildingRequestOptions options);
        string ConvertOptionsToQueryString(FloorRequestOptions options);
        string ConvertOptionsToQueryString(RoomRequestOptions options);
        string ConvertOptionsToQueryString(LocationRequestOptions options);
    }

    public class LocationsQueryStringHelper : ILocationsQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public LocationsQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(BuildingRequestOptions options)
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(string.Empty)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.Site),
                    options.NameFromJsonProperty(nameof(BuildingRequestOptions.Site)),
                    options.Site)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.SpaceOffice),
                    options.NameFromJsonProperty(nameof(BuildingRequestOptions.SpaceOffice)),
                    options.SpaceOffice)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.BuildingStatus),
                    options.NameFromJsonProperty(nameof(BuildingRequestOptions.BuildingStatus)),
                    options.BuildingStatus)

                    .AppendParameterIfCondition(() => options.DeltaFrom != null,
                    options.NameFromJsonProperty(nameof(BuildingRequestOptions.DeltaFrom)),
                    options.DeltaFrom?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT));

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(FloorRequestOptions options)
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(string.Empty)

                .AppendParameterIfCondition(() => options.DeltaFrom != null,
                    options.NameFromJsonProperty(nameof(BuildingRequestOptions.DeltaFrom)),
                    options.DeltaFrom?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT));

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(RoomRequestOptions options)
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(string.Empty)

                 .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.RoomType),
                    options.NameFromJsonProperty(nameof(RoomRequestOptions.RoomType)),
                    options.RoomType)

                  .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.RoomCategory),
                    options.NameFromJsonProperty(nameof(RoomRequestOptions.RoomCategory)),
                    options.RoomCategory)

                   .AppendParameterIfCondition(() => (options.MinRoomCapacity >= 0),
                    options.NameFromJsonProperty(nameof(RoomRequestOptions.MinRoomCapacity)),
                    options.MinRoomCapacity)

                    .AppendParameterIfCondition(() => (options.IsAcademic == 1),
                     options.NameFromJsonProperty(nameof(RoomRequestOptions.IsAcademic)),
                     options.IsAcademic)

                     .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicUnitId),
                    options.NameFromJsonProperty(nameof(RoomRequestOptions.AcademicUnitId)),
                    options.AcademicUnitId)

                    .AppendParameterIfCondition(() => options.DeltaFrom != null,
                    options.NameFromJsonProperty(nameof(BuildingRequestOptions.DeltaFrom)),
                    options.DeltaFrom?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT));


            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(LocationRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString);
            return queryString.ToString();
        }
    }
}
