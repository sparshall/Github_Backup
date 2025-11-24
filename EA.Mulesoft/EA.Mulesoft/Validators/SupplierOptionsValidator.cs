using System.Collections.Generic;
using EA.Mulesoft.Models;

namespace EA.Mulesoft
{
    public interface ISupplierOptionsValidator : IBaseOptionsValidator
    {
        IList<string> ValidateSupplierRequestOptions(SupplierRequestOptions options);

        bool IsSupplierIdValid(string supplierId);
    }

    public class SupplierOptionsValidator : BaseOptionsValidator, ISupplierOptionsValidator
    {
        public const string DUNSNUMBER_MISSING = "DUNSNumber must be a non-empty string";
        public const string SUPPLIER_CATEGORY_MISSING = "SupplierCategory must be a non-empty string";
        public const string SUPPLIER_GROUP_MISSING = "SupplierGroup must be a non-empty string";
        public const string SUPPLIER_STATUS_MISSING = "SupplierStatus must be a non-empty string";

        public IList<string> ValidateSupplierRequestOptions(SupplierRequestOptions options)
        {
            //_baseOptionsValidator.ValidateBaseOptions(options);
            var errors = ValidateBaseOptions(options);

            CheckCondition(() => IsInvalidString(options.StatusCode), SUPPLIER_STATUS_MISSING);
            CheckCondition(() => IsInvalidString(options.SupplierCategory), SUPPLIER_CATEGORY_MISSING);
            CheckCondition(() => IsInvalidString(options.SupplierGroup), SUPPLIER_GROUP_MISSING);
            if (IsInvalidString(options.DUNSNumber))
            {
                errors.Add(DUNSNUMBER_MISSING);
            }
            return errors;
        }

        public bool IsSupplierIdValid(string supplierId)
        {
            return !string.IsNullOrWhiteSpace(supplierId);
        }
    }
}