using System.Collections.Generic;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Validators
{
    public interface ILocationOptionsValidator : IBaseOptionsValidator
    {
        IList<string> ValidateBuildingRequestOptions(BuildingRequestOptions options);
        IList<string> ValidateFloorRequestOptions(FloorRequestOptions options);
        IList<string> ValidateRoomRequestOptions(RoomRequestOptions options);
        IList<string> ValidateLocationRequestOptions(LocationRequestOptions options);

    }

    public class LocationOptionsValidator : BaseOptionsValidator, ILocationOptionsValidator
    {
        public const string DELTA_FROM_INVALID = @"DeltaFrom cannot be greater than Today's date";

        public IList<string> ValidateBuildingRequestOptions(BuildingRequestOptions options)
        {
            var errors = new List<string>();
            CheckCondition(() => IsDateAfterToday(options.DeltaFrom), DELTA_FROM_INVALID, errors);

            return errors;
        }

        public IList<string> ValidateFloorRequestOptions(FloorRequestOptions options)
        {
            var errors = new List<string>();
            CheckCondition(() => IsDateAfterToday(options.DeltaFrom), DELTA_FROM_INVALID, errors);

            return errors;
        }

        public IList<string> ValidateRoomRequestOptions(RoomRequestOptions options)
        {
            var errors = new List<string>();
            CheckCondition(() => IsDateAfterToday(options.DeltaFrom), DELTA_FROM_INVALID, errors);

            return errors;
        }

        public IList<string> ValidateLocationRequestOptions(LocationRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);
            return errors;
        }

    }
}
