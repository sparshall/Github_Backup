using capapitobmhub.Models;
using capapitobmhub.Options;
using capapitobmhub.Data;
using EA.Email;
using EA.FileIO;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace capapitobmhub.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly PhysOpsHubDbContext _physOpsHubDbContext;
        private readonly ICAPApiService _capApi;
        private readonly ICustomEmailObjects<WarningMessage> _emailService;

        public ProcessData(
            ILogger<ProcessData> logger,
            IOptions<DRATaskOptions> dRATaskOptions,
            IOptions<DRAFileIOOptions> draFileIOOptions,
            PhysOpsHubDbContext physOpsHubDbContext,
            ICAPApiService capApi,
            ICustomEmailObjects<WarningMessage> emailService
        )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _physOpsHubDbContext = physOpsHubDbContext;
            _capApi = capApi;
            _emailService = emailService;
        }

        public int Extract(string CorrelationID)
        {
            try
            {
                ClearExistingRows();
                var capApiResult = _capApi.GetIntKeyAcademicPeriods(CorrelationID, "CCLC").Result;

                var physOpsAcademicPeriods = ToPhysOpsAcademicPeriods(capApiResult);

                SavePhysOpsAcademicPeriods(physOpsAcademicPeriods);

                return physOpsAcademicPeriods.Count();
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        void SavePhysOpsAcademicPeriods(IEnumerable<PhysOpsAcademicPeriodRow> physOpsAcademicPeriods)
        {
            _physOpsHubDbContext.pdht_academic_period.AddRange(physOpsAcademicPeriods);
            _physOpsHubDbContext.SaveChanges();
        }

        IEnumerable<PhysOpsAcademicPeriodRow> ToPhysOpsAcademicPeriods(IntKeyAcademicPeriodResult capApiResult)
        {
            if (capApiResult == null || capApiResult.Results.IsNullOrEmpty())
                return Enumerable.Empty<PhysOpsAcademicPeriodRow>();

            return capApiResult.Results.Select(x => new PhysOpsAcademicPeriodRow()
            {
                IntegrationKeyId = x.IntegrationKeyId,
                AcademicPeriodId = x.AcademicPeriodId,
                StartDate = ToDateTimeOffset(x.Start_Date),
                EndDate = ToDateTimeOffset(x.End_Date)
            });
        }

        DateTimeOffset ToDateTimeOffset(DateOnly date) =>
            new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeZoneInfo.Local.GetUtcOffset(date.ToDateTime(TimeOnly.MinValue)));


        void ClearExistingRows()
        {
            _physOpsHubDbContext.pdht_academic_period.RemoveRange(_physOpsHubDbContext.pdht_academic_period);
            _physOpsHubDbContext.SaveChanges();
        }

        public bool SendWarningEmail(string CorrelationID)
        {
            return true; // No warning emails required, we will either pass/fail
        }

        public int TransformData(string CorrelationID)
        {
            // No transformations are required.
            return 1;
        }

        public int WriteData(string CorrelationID)
        {
            // No data to write, the extraction is single step.
            return 1;
        }
    }
}