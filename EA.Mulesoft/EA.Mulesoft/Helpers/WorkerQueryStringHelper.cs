using System;
using System.Collections.Generic;
using System.Linq;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft
{
    public interface IWorkerQueryStringHelper
    {
        string ConvertOptionsToQueryString(WorkerIdsRequestOptions options);

        /// <summary>
        /// Converts a <see cref="WorkerRequestOptions"/> instance to a URL query string to be used as an API request.
        /// </summary>
        /// <param name="options">The <see cref="WorkerRequestOptions"/> instance to be converted.</param>
        /// <param name="listSkip">(Optional) The number of IDs list items to skip, as the starting point for the parameter value.</param>
        /// <param name="listTake">(Optional) The number of IDs list items to take, as the "page size" of the workers response.</param>
        /// <returns>A <see cref="string"/> value containing the converted values.</returns>
        string ConvertOptionsToQueryString(WorkerRequestOptions options, int listSkip = 0, int listTake = 0);
    }

    public class WorkerQueryStringHelper : IWorkerQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public WorkerQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(WorkerIdsRequestOptions options)
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(string.Empty)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicUnitHierarchyId),
                    options.NameFromJsonProperty(nameof(options.AcademicUnitHierarchyId)),
                    options.AcademicUnitHierarchyId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicUnitId),
                    options.NameFromJsonProperty(nameof(options.AcademicUnitId)),
                    options.AcademicUnitId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.ContingentWorkerType),
                    options.NameFromJsonProperty(nameof(options.ContingentWorkerType)),
                    options.ContingentWorkerType)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.CostCenterHierarchyId),
                    options.NameFromJsonProperty(nameof(options.CostCenterHierarchyId)),
                    options.CostCenterHierarchyId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.CostCenterHierarchyRollup),
                    options.NameFromJsonProperty(nameof(options.CostCenterHierarchyRollup)),
                    options.CostCenterHierarchyRollup)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.CostCenterId),
                    options.NameFromJsonProperty(nameof(options.CostCenterId)),
                    options.CostCenterId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.EmployeeType),
                    options.NameFromJsonProperty(nameof(options.EmployeeType)),
                    options.EmployeeType)
                .AppendParameter(options.NameFromJsonProperty(nameof(options.IncludeTerminatedWorkers)),
                    options.IncludeTerminatedWorkers.ToString().ToLowerInvariant())
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.SupervisoryOrganizationId),
                    options.NameFromJsonProperty(nameof(options.SupervisoryOrganizationId)),
                    options.SupervisoryOrganizationId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.WorkerType),
                    options.NameFromJsonProperty(nameof(options.WorkerType)),
                    options.WorkerType);

            return queryString.ToString();
        }

        /// <inheritdoc/>
        public string ConvertOptionsToQueryString(WorkerRequestOptions options, int listSkip = 0, int listTake = 0)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameterIfCondition(() => options.DeltaFrom != null,
                    "delta_from",
                    options.DeltaFrom?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => options.DeltaTo != null,
                    "delta_through",
                    options.DeltaTo?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => options.ExcludeContingentWorkers,
                    "exclude_contingent_workers",
                    bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => options.IDs?.Any() == true,
                    "ids",
                    string.Join(',', options.IDs?.Skip(listSkip)?.Take(listTake) ?? new string[] { }))
                .AppendParameterIfCondition(() => options.IDType != WorkerIdType.UniversalId,
                    "idtype",
                    options.IDType.FromEnumMember())
                .AppendParameterIfCondition(() => options.IncludeDeleted,
                    "include_deleted",
                    bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => options.IncludeTerminationData,
                    "include_terminationdata",
                    bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => (options.UseBulkEndPoint && options.MaxRecord > 0),
                    "max_record",
                    options.MaxRecord)
                .AppendParameterIfCondition(() => !string.IsNullOrWhiteSpace(options.QueryString),
                    "query",
                    options.QueryString)
                .AppendParameterIfCondition(() => !string.IsNullOrWhiteSpace(options.OrganizationId),
                    "OrganizationId",
                    options.OrganizationId)
                .AppendParameterIfCondition(() => options.Status != Models.Domain.Workers.WorkerStatus.All,
                    "status",
                    options.Status.FromEnumMember().ToLowerInvariant())
                .AppendParameterIfCondition(() => options.Type != null,
                    "type",
                    options.Type?.FromEnumMember().ToLowerInvariant())
                // kondisn  Adding FutureHireDateDays parameter
                .AppendParameterIfCondition(() => options.UseFutureHireDate,
                    "future_hire_date", DateTime.Now.AddDays(
                    options.FutureHireDateDays).ToUniversalTime().ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                // willisj: The requirement for this endpoint is that the "sections" param will always appear even if it's empty.
                .AppendParameterIfCondition(() => true,
                    "sections",
                    string.Join(',', options.Sections?.Select(s => s.FromEnumMember().ToLowerInvariant()) ?? new List<string>()));

            return queryString.ToString();
        }
    }
}
