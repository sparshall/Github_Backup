using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using wdstutopncdemog.Data;
using wdstutopncdemog.Options;
using wdstutopncdemog.Services;

namespace wdstutopncdemog.UnitTests.Services
{
    public class DataRetrieverTests
    {
        const int BATCH_SIZE = 10;

        Mock<ILogger<DataRetriever>> _logger = new Mock<ILogger<DataRetriever>>();

        Mock<IIntDbContext> _intDbContext = new Mock<IIntDbContext>();

        Mock<IStudentProviderV2> _studentProviderV2 = new Mock<IStudentProviderV2>();
        Mock<IAcademicPeriodsProvider> _academicPeriodsProvider = new Mock<IAcademicPeriodsProvider>();
        Mock<IAcademicProgramProvider> _academicProgramProvider = new Mock<IAcademicProgramProvider>();
        Mock<IAthleticTeamProvider> _athleticTeamProvider = new Mock<IAthleticTeamProvider>();

        Mock<ICAPApiService> _capApiService = new Mock<ICAPApiService>();

        IOptions<DRATaskOptions> _taskOptions => Microsoft.Extensions.Options.Options.Create(new DRATaskOptions { });
        IOptions<StudentFilterOptions> _filterOptions => Microsoft.Extensions.Options.Options.Create(new StudentFilterOptions { BatchSize = BATCH_SIZE });

        public DataRetriever _dataRetriever;

        public DataRetrieverTests()
        {
            SetDefaultProviderResponses();

            _dataRetriever = new DataRetriever(
                _logger.Object,
                _intDbContext.Object,
                _studentProviderV2.Object,
                _academicPeriodsProvider.Object,
                _academicProgramProvider.Object,
                _athleticTeamProvider.Object,
                _taskOptions,
                _filterOptions,
                _capApiService.Object);
        }

        void SetDefaultProviderResponses()
        {
            _capApiService.Setup(x => x.GetIntKeyAcademicPeriods(It.IsAny<string>(), "WDStutoPnCDemog", DateTime.Now.ToString("yyyy-MM-dd")))
                .ReturnsAsync(new IntKeyAcademicPeriodResult { Results = new List<IntKeyAcademicPeriod>() { new IntKeyAcademicPeriod() { AcademicPeriodId = "Default Academic Period" } } });

            _studentProviderV2.Setup(x => x.GetStudentsAsync(It.IsAny<StudentRequestOptionsV2>(), It.IsAny<IntDbContext>(), null, false, true)).ReturnsAsync(1);
            _studentProviderV2.Setup(x => x.GetStudentHousingAsync(It.IsAny<StudentHousingRequestOptions>(), It.IsAny<IntDbContext>(), null)).ReturnsAsync(1);

            _academicPeriodsProvider.Setup(x => x.GetAcademicPeriodsAsync(It.IsAny<AcademicPeriodsRequestOptions>(), It.IsAny<IntDbContext>(), null)).ReturnsAsync(1);
            _academicPeriodsProvider.Setup(x => x.GetAcademicPeriodDetailsAsync(It.IsAny<AcademicPeriodDetailsRequestOptions>(), It.IsAny<IntDbContext>(), null)).ReturnsAsync(1);

            _academicProgramProvider.Setup(x => x.GetAcademicProgramsAsync(It.IsAny<AcademicProgramRequestOptions>(), It.IsAny<IntDbContext>(), null)).ReturnsAsync(1);

            _athleticTeamProvider.Setup(x => x.GetAthleticTeamMembershipsAsync(It.IsAny<AthleticTeamMembershipRequestOptions>(), It.IsAny<IntDbContext>(), null)).ReturnsAsync(1);
        }

        #region DataRetrieval

        [Fact]
        public void SetsCorrelationIds()
        {
            var correlationId = "Some Correlation Id";


            _dataRetriever.PopulateAllData(correlationId);


            _studentProviderV2.Verify(x => x.SetCorrelationId(correlationId), Times.Once);
            _academicPeriodsProvider.Verify(x => x.SetCorrelationId(correlationId), Times.Once);
            _academicProgramProvider.Verify(x => x.SetCorrelationId(correlationId), Times.Once);
            _athleticTeamProvider.Verify(x => x.SetCorrelationId(correlationId), Times.Once);
        }

        [Fact]
        public void RetrievesCurrentAcademicPeriod()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _capApiService.Verify(x => x.GetIntKeyAcademicPeriods(It.IsAny<string>(), "WDStutoPnCDemog", DateTime.Now.ToString("yyyy-MM-dd")), Times.Once);
        }

        [Fact]
        public void LogsLastRunDatePerMethod()
        {
            var correlationId = "Some Correlation Id";


            _dataRetriever.PopulateAllData(correlationId);


            _intDbContext.Verify(x => x.AddLastRunDate(correlationId, "GetStudentsV2Async", It.Is<DateTime>(d => AreClose(d, DateTime.Now))), Times.Once);
            _intDbContext.Verify(x => x.AddLastRunDate(correlationId, "GetStudentHousingV2Async", It.Is<DateTime>(d => AreClose(d, DateTime.Now))), Times.Once);
            _intDbContext.Verify(x => x.AddLastRunDate(correlationId, "GetAcademicPeriodsAsync", It.Is<DateTime>(d => AreClose(d, DateTime.Now))), Times.Once);
            _intDbContext.Verify(x => x.AddLastRunDate(correlationId, "GetAcademicPeriodDetailsAsync", It.Is<DateTime>(d => AreClose(d, DateTime.Now))), Times.Once);
            _intDbContext.Verify(x => x.AddLastRunDate(correlationId, "GetAthleticServiceV2Async", It.Is<DateTime>(d => AreClose(d, DateTime.Now))), Times.Once);
            _intDbContext.Verify(x => x.AddLastRunDate(correlationId, "GetAcademicProgramsAsync", It.Is<DateTime>(d => AreClose(d, DateTime.Now))), Times.Once);
        }

        [Fact]
        public void RetrievesStudentsWithIntDbContext()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _studentProviderV2.Verify(x => x.GetStudentsAsync(It.IsAny<StudentRequestOptionsV2>(), _intDbContext as object as IntDbContext, null, false, true), Times.Once);
        }

        [Fact]
        public void RetrievesStudentsWithCorrectRequestOptions()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _studentProviderV2.Verify(x => x.GetStudentsAsync(
                It.Is<StudentRequestOptionsV2>(x =>
                    x.Count == BATCH_SIZE
                    && x.api_datasource == "Azure"),
                It.IsAny<IntDbContext>(),
                null,
                false,
                true)
            , Times.Once);
        }

        [Fact]
        public void ThrowsIfStudentsReturnNoRecords()
        {
            _studentProviderV2.Setup(x => x.GetStudentsAsync(It.IsAny<StudentRequestOptionsV2>(), It.IsAny<IntDbContext>(), null, false, true)).ReturnsAsync(0);


            Assert.Throws<Exception>(() => _dataRetriever.PopulateAllData("correlationId"));
        }

        [Fact]
        public void RetrievesStudentHousingWithOptionsAndIntDbContext()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _studentProviderV2.Verify(x => x.GetStudentHousingAsync(It.Is<StudentHousingRequestOptions>(x => x.Count == BATCH_SIZE), _intDbContext as object as IntDbContext, null), Times.Once);
        }

        [Fact]
        public void ThrowsIfStudentHousingReturnNoRecords()
        {
            _studentProviderV2.Setup(x => x.GetStudentHousingAsync(It.IsAny<StudentHousingRequestOptions>(), It.IsAny<IntDbContext>(), null)).ReturnsAsync(0);


            Assert.Throws<Exception>(() => _dataRetriever.PopulateAllData("correlationId"));
        }

        [Fact]
        public void RetrievesAthleticTeamMebershipsWithOptionsAndIntDbContext()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _athleticTeamProvider.Verify(x => x.GetAthleticTeamMembershipsAsync(It.Is<AthleticTeamMembershipRequestOptions>(x => x.Count == BATCH_SIZE), _intDbContext as object as IntDbContext, null), Times.Once);
        }

        [Fact]
        public void ThrowsIfAthleticTeamMembershipReturnNoRecords()
        {
            _athleticTeamProvider.Setup(x => x.GetAthleticTeamMembershipsAsync(It.IsAny<AthleticTeamMembershipRequestOptions>(), It.IsAny<IntDbContext>(), null)).ReturnsAsync(0);


            Assert.Throws<Exception>(() => _dataRetriever.PopulateAllData("correlationId"));
        }

        [Fact]
        public void RetrievesAcademicProgramsWithOptionsAndIntDbContext()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _academicProgramProvider.Verify(x => x.GetAcademicProgramsAsync(It.Is<AcademicProgramRequestOptions>(x => x.Count == BATCH_SIZE), _intDbContext as object as IntDbContext, null), Times.Once);
        }

        [Fact]
        public void ThrowsIfAcademicProgramsReturnNoRecords()
        {
            _academicProgramProvider.Setup(x => x.GetAcademicProgramsAsync(It.IsAny<AcademicProgramRequestOptions>(), It.IsAny<IntDbContext>(), null)).ReturnsAsync(0);


            Assert.Throws<Exception>(() => _dataRetriever.PopulateAllData("correlationId"));
        }

        [Fact]
        public void RetrievesAcademicPeriodsWithOptionsAndIntDbContext()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _academicPeriodsProvider.Verify(x => x.GetAcademicPeriodsAsync(It.Is<AcademicPeriodsRequestOptions>(x => x.Count == BATCH_SIZE), _intDbContext as object as IntDbContext, null), Times.Once);
        }

        [Fact]
        public void ThrowsIfAcademicPeriodsReturnNoRecords()
        {
            _academicPeriodsProvider.Setup(x => x.GetAcademicPeriodsAsync(It.IsAny<AcademicPeriodsRequestOptions>(), It.IsAny<IntDbContext>(), null)).ReturnsAsync(0);


            Assert.Throws<Exception>(() => _dataRetriever.PopulateAllData("correlationId"));
        }

        [Fact]
        public void RetrievesAcademicPeriodDetailsWithOptionsAndIntDbContext()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _academicPeriodsProvider.Verify(x => x.GetAcademicPeriodDetailsAsync(It.Is<AcademicPeriodDetailsRequestOptions>(x => x.Count == BATCH_SIZE), _intDbContext as object as IntDbContext, null), Times.Once);
        }

        [Fact]
        public void ThrowsIfAcademicPeriodDetailsReturnNoRecords()
        {
            _academicPeriodsProvider.Setup(x => x.GetAcademicPeriodDetailsAsync(It.IsAny<AcademicPeriodDetailsRequestOptions>(), It.IsAny<IntDbContext>(), null)).ReturnsAsync(0);


            Assert.Throws<Exception>(() => _dataRetriever.PopulateAllData("correlationId"));
        }

        #endregion DataRetrieval

        #region ScriptExecution

        [Fact]
        public void Runs_GetPopulationFilteringCriteriaScript()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _intDbContext.Verify(x => x.ExecuteSqlRaw(_dataRetriever.GetPopulationFilteringCriteriaScript(), nameof(_dataRetriever.GetPopulationFilteringCriteriaScript)), Times.Once);
        }

        [Fact]
        public void Runs_GetFirstAttendenceCriteriaScript()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _intDbContext.Verify(x => x.ExecuteSqlRaw(_dataRetriever.GetFirstAttendenceCriteriaScript(), nameof(_dataRetriever.GetFirstAttendenceCriteriaScript)), Times.Once);
        }

        [Fact]
        public void Runs_GetHousingScript()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _intDbContext.Verify(x => x.ExecuteSqlRaw(_dataRetriever.GetHousingScript(), nameof(_dataRetriever.GetHousingScript)), Times.Once);
        }

        [Fact]
        public void Runs_GetCreditHoursScript()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _intDbContext.Verify(x => x.ExecuteSqlRaw(_dataRetriever.GetCreditHoursScript(), nameof(_dataRetriever.GetCreditHoursScript)), Times.Once);
        }

        [Fact]
        public void Runs_GetAthleticsCriteriaScript()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _intDbContext.Verify(x => x.ExecuteSqlRaw(_dataRetriever.GetAthleticsCriteriaScript(), nameof(_dataRetriever.GetAthleticsCriteriaScript)), Times.Once);
        }

        [Fact]
        public void Runs_GetAcademicStatusScript()
        {
            _dataRetriever.PopulateAllData("correlationId");


            _intDbContext.Verify(x => x.ExecuteSqlRaw(_dataRetriever.GetAcademicStatusScript(), nameof(_dataRetriever.GetAcademicStatusScript)), Times.Once);
        }

        [Fact]
        public void PopulationFilteringCriteriaScriptUsesAcademicPeriod()
        {
            var correlationId = "Some Correlation Id";
            var expectedAcademicPeriod = "Expected Academic Period";

            _capApiService.Setup(x => x.GetIntKeyAcademicPeriods(correlationId, "WDStutoPnCDemog", DateTime.Now.ToString("yyyy-MM-dd")))
                .ReturnsAsync(new IntKeyAcademicPeriodResult { Results = new List<IntKeyAcademicPeriod>() { new IntKeyAcademicPeriod() { AcademicPeriodId = expectedAcademicPeriod } } });


            _dataRetriever.PopulateAllData(correlationId);


            _intDbContext.Verify(x => x.ExecuteSqlRaw(It.Is<string>(s => s.Contains(expectedAcademicPeriod)), nameof(_dataRetriever.GetPopulationFilteringCriteriaScript)), Times.Once);
        }

        [Fact]
        public void AthleticsCriteriaScriptUsesAcademicPeriod()
        {
            var correlationId = "Some Correlation Id";
            var expectedAcademicPeriod = "Expected Academic Period";

            _capApiService.Setup(x => x.GetIntKeyAcademicPeriods(correlationId, "WDStutoPnCDemog", DateTime.Now.ToString("yyyy-MM-dd")))
                .ReturnsAsync(new IntKeyAcademicPeriodResult { Results = new List<IntKeyAcademicPeriod>() { new IntKeyAcademicPeriod() { AcademicPeriodId = expectedAcademicPeriod } } });
        
        
            _dataRetriever.PopulateAllData(correlationId);


            _intDbContext.Verify(x => x.ExecuteSqlRaw(It.Is<string>(s => s.Contains(expectedAcademicPeriod)), nameof(_dataRetriever.GetAthleticsCriteriaScript)), Times.Once);
        }

        [Fact]
        public void HousingScriptUsesAcademicPeriod()
        {
            var correlationId = "Some Correlation Id";
            var expectedAcademicPeriod = "Expected Academic Period";

            _capApiService.Setup(x => x.GetIntKeyAcademicPeriods(correlationId, "WDStutoPnCDemog", DateTime.Now.ToString("yyyy-MM-dd")))
                .ReturnsAsync(new IntKeyAcademicPeriodResult { Results = new List<IntKeyAcademicPeriod>() { new IntKeyAcademicPeriod() { AcademicPeriodId = expectedAcademicPeriod } } });


            _dataRetriever.PopulateAllData(correlationId);


            _intDbContext.Verify(x => x.ExecuteSqlRaw(It.Is<string>(s => s.Contains(expectedAcademicPeriod)), nameof(_dataRetriever.GetHousingScript)), Times.Once);
        }

        [Fact]
        public void AcademicStatusScriptUsesAcademicPeriod()
        {
            var correlationId = "Some Correlation Id";
            var expectedAcademicPeriod = "Expected Academic Period";

            _capApiService.Setup(x => x.GetIntKeyAcademicPeriods(correlationId, "WDStutoPnCDemog", DateTime.Now.ToString("yyyy-MM-dd")))
                .ReturnsAsync(new IntKeyAcademicPeriodResult { Results = new List<IntKeyAcademicPeriod>() { new IntKeyAcademicPeriod() { AcademicPeriodId = expectedAcademicPeriod } } });


            _dataRetriever.PopulateAllData(correlationId);


            _intDbContext.Verify(x => x.ExecuteSqlRaw(It.Is<string>(s => s.Contains(expectedAcademicPeriod)), nameof(_dataRetriever.GetAcademicStatusScript)), Times.Once);
        }

        [Fact]
        public void CreditHoursScriptUsesAcademicPeriod()
        {
            var correlationId = "Some Correlation Id";
            var expectedAcademicPeriod = "Expected Academic Period";

            _capApiService.Setup(x => x.GetIntKeyAcademicPeriods(correlationId, "WDStutoPnCDemog", DateTime.Now.ToString("yyyy-MM-dd")))
                .ReturnsAsync(new IntKeyAcademicPeriodResult { Results = new List<IntKeyAcademicPeriod>() { new IntKeyAcademicPeriod() { AcademicPeriodId = expectedAcademicPeriod } } });


            _dataRetriever.PopulateAllData(correlationId);


            _intDbContext.Verify(x => x.ExecuteSqlRaw(It.Is<string>(s => s.Contains(expectedAcademicPeriod)), nameof(_dataRetriever.GetCreditHoursScript)), Times.Once);
        }




        #endregion ScriptExecution

        bool AreClose(DateTimeOffset? actual, DateTimeOffset expected) =>
            actual.HasValue && Math.Abs((actual.Value - expected).TotalSeconds) < 10;
    }
}
