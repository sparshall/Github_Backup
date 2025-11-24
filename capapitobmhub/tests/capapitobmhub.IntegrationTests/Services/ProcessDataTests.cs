using capapitobmhub.Models;
using capapitobmhub.Options;
using capapitobmhub.Services;
using capapitobmhub.Data;
using EA.Email;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace capapitobmhub.IntegrationTests.Services
{
    public class ProcessDataTests
    {
        Mock<ILogger<ProcessData>> _logger = new Mock<ILogger<ProcessData>>();
        IOptions<DRATaskOptions> TaskOptions => Microsoft.Extensions.Options.Options.Create(new DRATaskOptions());
        IOptions<DRAFileIOOptions> FileOptions => Microsoft.Extensions.Options.Options.Create(new DRAFileIOOptions());

        PhysOpsHubDbContext _physOpsHubDbContext = new PhysOpsHubDbContext(new DbContextOptionsBuilder<PhysOpsHubDbContext>().UseInMemoryDatabase("ProcessDataTests").Options);

        Mock<ICAPApiService> _capApi = new Mock<ICAPApiService>();

        Mock<ICustomEmailObjects<WarningMessage>> _emailService = new Mock<ICustomEmailObjects<WarningMessage>>();

        ProcessData _processData;

        public ProcessDataTests()
        {
            _processData = new ProcessData(_logger.Object, TaskOptions, FileOptions, _physOpsHubDbContext, _capApi.Object, _emailService.Object);
        }

        [Fact]
        public void Extract_ClearsExistingAcademicPeriods()
        {
            _physOpsHubDbContext.AddRange(new List<PhysOpsAcademicPeriodRow> {
                new PhysOpsAcademicPeriodRow() { AcademicPeriodId = "Spring"},
                new PhysOpsAcademicPeriodRow() { AcademicPeriodId = "Summer"}
            });
            _physOpsHubDbContext.SaveChanges();


            _processData.Extract("Some Correlation ID");


            Assert.Empty(_physOpsHubDbContext.pdht_academic_period);
        }

        [Fact]
        public void Extract_SavesAcademicPeriodsFromCapApi()
        {
            _capApi.Setup(x => x.GetIntKeyAcademicPeriods("Some Correlation ID", "CCLC", null)).ReturnsAsync(new IntKeyAcademicPeriodResult()
            {
                Results = new List<IntKeyAcademicPeriod>()
                {
                    new IntKeyAcademicPeriod() { IntegrationKeyId = "CCLC", AcademicPeriodId = "Spring", Start_Date = new DateOnly(2022, 1, 1), End_Date = new DateOnly(2022, 5, 1) },
                    new IntKeyAcademicPeriod() { IntegrationKeyId = "CCLC", AcademicPeriodId = "Summer", Start_Date = new DateOnly(2022, 5, 2), End_Date = new DateOnly(2022, 8, 1) }
                }
            });


            _processData.Extract("Some Correlation ID");


            Assert.Equal(2, _physOpsHubDbContext.pdht_academic_period.Count());
            
            var spring = _physOpsHubDbContext.pdht_academic_period.First(x => x.AcademicPeriodId == "Spring");
            Assert.Equal("CCLC", spring.IntegrationKeyId);
            Assert.Equal(new DateTimeOffset(new DateTime(2022, 1, 1).Date), spring.StartDate.Value.Date);
            Assert.Equal(new DateTimeOffset(new DateTime(2022, 5, 1).Date), spring.EndDate.Value.Date);

            var summer = _physOpsHubDbContext.pdht_academic_period.First(x => x.AcademicPeriodId == "Summer");
            Assert.Equal("CCLC", summer.IntegrationKeyId);
            Assert.Equal(new DateTimeOffset(new DateTime(2022, 5, 2).Date), summer.StartDate.Value.Date);
            Assert.Equal(new DateTimeOffset(new DateTime(2022, 8, 1).Date), summer.EndDate.Value.Date);
        }
    }
}
