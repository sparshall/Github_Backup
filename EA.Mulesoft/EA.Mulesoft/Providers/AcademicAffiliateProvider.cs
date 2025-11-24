using System;
using System.Threading.Tasks;
using EA.Mulesoft.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft
{
    public interface IAcademicAffiliateProvider : IBaseProvider
    {
        Task<AcademicAffiliatesResponse> GetAcademicAffiliatesAsync();

        Task<int> GetAcademicAffiliatesAsync(DbContext dbContext, Action callback = null);
    }

    public class AcademicAffiliateProvider : BaseProvider, IAcademicAffiliateProvider
    {
        private readonly IAcademicAffiliateService _academicAffiliateService;

        public AcademicAffiliateProvider(IAcademicAffiliateService AcademicAffiliateService, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _academicAffiliateService = AcademicAffiliateService;
        }

        [Obsolete("This method is deprecated. Use GetAcademicAffiliatesAsync(DbContext) instead.")]
        public async Task<AcademicAffiliatesResponse> GetAcademicAffiliatesAsync()
        {
            return await _academicAffiliateService.GetAcademicAffiliatesAsync();
        }

        public async Task<int> GetAcademicAffiliatesAsync(DbContext dbContext, Action callback = null)
        {
            var result = await _academicAffiliateService.GetAcademicAffiliatesAsync(dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }
    }
}
