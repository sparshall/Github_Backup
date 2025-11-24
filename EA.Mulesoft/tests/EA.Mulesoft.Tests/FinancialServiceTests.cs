using System;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain.Financial;
using EA.Mulesoft.Services;
using EA.Mulesoft.Validators;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class FinancialServiceTests : BaseTestSetup<Journal>
    {
        private readonly IFinancialService _testObject;
        private readonly Mock<IFinancialHttpService> _mockHttpService;
        private readonly Mock<ILoggerWrapper<IFinancialService>> _mockLoggerWrapper;

        public FinancialServiceTests()
        {
            _mockHttpService = new Mock<IFinancialHttpService>();
            _mockLoggerWrapper = new Mock<ILoggerWrapper<IFinancialService>>();

            _testObject = new FinancialService(_mockLoggerWrapper.Object, _mockHttpService.Object);
        }

        [Fact]
        public async Task GetAllJournals_Succeeds_With_Empty_Options()
        {
            var context = SetupDbContext<Journal>();

            var result = await _testObject.GetJournalsAsync(new JournalRequestOptions(), context);

            Assert.True(result >= 0);
        }

        [Fact]
        public void ValidateJournalRequestOptions_Fails_With_Both_Dates()
        {
            var options = new JournalRequestOptions
            {
                AccountingDateFrom = DateTime.UtcNow.AddDays(-1),
                AccountingDateTo = DateTime.UtcNow,
                DeltaFrom = DateTime.UtcNow.AddDays(-1),
                DeltaTo = DateTime.UtcNow
            };

            var errors = new FinancialOptionsValidator().ValidateJournalRequestOptions(options);
            Assert.NotEmpty(errors);
            Assert.Contains(FinancialOptionsValidator.ACCT_DELTA_EXCLUSIVE, errors);
        }

        [Fact]
        public void ValidateJournalRequestOptions_Succeeds_With_Valid_Dates()
        {
            var options = new JournalRequestOptions
            {
                AccountingDateFrom = DateTime.UtcNow.AddDays(-1),
                AccountingDateTo = DateTime.UtcNow
            };

            var errors = new FinancialOptionsValidator().ValidateJournalRequestOptions(options);
            Assert.Empty(errors);
        }
    }
}
