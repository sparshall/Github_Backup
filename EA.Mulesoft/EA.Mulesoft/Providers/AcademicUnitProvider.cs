using System;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Services;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.Providers
{
    public interface IAcademicUnitProvider : IBaseProvider
    {
        /// <summary>
        /// Gets <see cref="AcademicUnit"/> results from the Mulesoft API and saves them to a database using the specified <see cref="DbContext"/> instance,
        /// invoking the optional callback <see cref="Action"/> after saving each page.
        /// </summary>
        /// <param name="options">A <see cref="AcademicUnitRequestOptions"/> instance containing the paging and processing instructions for the results.</param>
        /// <param name="dbContext">A <see cref="DbContext"/> instance through which database operations will be performed.</param>
        /// <param name="callback">An optional <see cref="Action"/> delegate to be executed after each page of results is saved.</param>
        /// <returns>An <see cref="int"/> value containing the total number of records processed.</returns>
        Task<int> GetAcademicUnitsAsync(AcademicUnitRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class AcademicUnitProvider : BaseProvider, IAcademicUnitProvider
    {
        private readonly IAcademicUnitService _academicUnitService;

        public AcademicUnitProvider(IAcademicUnitService academicUnitService, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _academicUnitService = academicUnitService;
        }

        public async Task<int> GetAcademicUnitsAsync(AcademicUnitRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var result = await _academicUnitService.GetAcademicUnitsAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Return a different response/exception?
            }
            return result;
        }
    }
}
