using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EA.PMWeb.Core.Models.Companies.svc;
using EA.PMWeb.Core.Models.CostCode.svc;
using EA.PMWeb.Core.ViewModels;
using EA.PMWeb.Core.ViewModels.Commitments.svc;
using EA.PMWeb.Core.ViewModels.CostCode.svc;
using EA.PMWeb.ViewModels.MiscellaneousInvoices.svc;
using EA.PMWeb.ViewModels.ProgressInvoices.svc;
using Moq;
using Xunit;

namespace EA.PMWeb.Core.Tests
{
    public class PMWebProviderTests
    {
        private readonly PMWebProvider _testObject;
        private readonly Mock<IPMWebService> _mockPmWebService;
        private Mock<IPMWebRequestValidator> _mockValidator;

        public PMWebProviderTests()
        {
            _mockPmWebService = new Mock<IPMWebService>();
            _mockValidator = new Mock<IPMWebRequestValidator>();
            _testObject = new PMWebProvider(_mockPmWebService.Object, _mockValidator.Object);
        }

        #region Company

        [Fact]
        public async Task GetCompanyById_Calls_PmWebService()
        {
            const string companyId = "SU0001";
            var expectedCompanyViewModel = new CompanyViewModel
            {
                CompanyID = companyId
            };

            _mockPmWebService.Setup(x => x.GetCompanyById(companyId)).ReturnsAsync(expectedCompanyViewModel);

            var actualViewModel = await _testObject.GetCompanyById(companyId);

            _mockPmWebService.Verify(x => x.GetCompanyById(companyId), Times.Once);
            _mockPmWebService.Verify(x => x.GetCompanyById(It.IsAny<string>()), Times.Once);

            Assert.Same(expectedCompanyViewModel, actualViewModel);
        }

        [Fact]
        public async Task GetCompanyById_Throws_InvalidArgumentException_When_CompanyId_Validation_Fails()
        {
            var companyId = String.Empty;
            var exceptionMessage = "CompanyId cannot be null or empty";
            _mockValidator.Setup(x => x.ValidateCompanyId(companyId)).Throws(new PMWebValidationException(exceptionMessage));

            var actual = await Assert.ThrowsAsync<PMWebValidationException>(() => _testObject.GetCompanyById(companyId));

            _mockValidator.Verify(x => x.ValidateCompanyId(It.IsAny<string>()), Times.Once);
            Assert.Equal(exceptionMessage, actual.Message);
        }

        [Fact]
        public async Task AddCompany_Calls_PmWebService()
        {
            const string companyId = "SU0001";
            var companyvm = new CompanyViewModel
            {
                CompanyID = companyId
            };

            var resultInfoVM = new ResultInfoViewModel[1];

            _mockPmWebService.Setup(x => x.AddCompanyAsync(companyvm)).ReturnsAsync(resultInfoVM);

            var actualViewModel = await _testObject.AddCompanyAsync(companyvm);

            _mockPmWebService.Verify(x => x.AddCompanyAsync(companyvm), Times.Once);
            _mockPmWebService.Verify(x => x.AddCompanyAsync(It.IsAny<CompanyViewModel>()), Times.Once);

            Assert.Same(resultInfoVM, actualViewModel);
        }

        [Fact]
        public async Task AddCompany_Returns_ResultInfoViewModel()
        {
            //Arrange
            const string companyId = "SU0001";
            var companyvm = new CompanyViewModel
            {
                CompanyID = companyId
            };
            var resultInfoVM = new ResultInfoViewModel[1];
            _mockPmWebService.Setup(x => x.AddCompanyAsync(companyvm)).ReturnsAsync(resultInfoVM);
            //Act
            var actualViewModel = await _testObject.AddCompanyAsync(companyvm);
            //Assert
            Assert.Same(actualViewModel, resultInfoVM);
            _mockPmWebService.Verify(x => x.AddCompanyAsync(companyvm), Times.Once);
            _mockPmWebService.Verify(x => x.AddCompanyAsync(It.IsAny<CompanyViewModel>()), Times.Once);
        }

        [Fact]
        public async Task AddCompany_Throws_PMWebValidationException_When_Validation_Fails()
        {
            var viewModel = new CompanyViewModel();
            const string exceptionMessage = "this is some validation message";
            _mockValidator.Setup(x => x.ValidateAddCompanyViewModel(viewModel)).Throws(new PMWebValidationException(exceptionMessage));

            var actual = await Assert.ThrowsAsync<PMWebValidationException>(() => _testObject.AddCompanyAsync(viewModel));

            _mockValidator.Verify(x => x.ValidateAddCompanyViewModel(viewModel), Times.Once);
            _mockValidator.Verify(x => x.ValidateAddCompanyViewModel(It.IsAny<CompanyViewModel>()), Times.Once);

            _mockPmWebService.Verify(x => x.AddCompanyAsync(It.IsAny<CompanyViewModel>()), Times.Never);
            Assert.Equal(exceptionMessage, actual.Message);
        }

        [Fact]
        public async Task UpdateCompany_Returns_List_Of_ResultInfoViewModel_FromService()
        {
            var companyViewModel = new CompanyViewModel();
            var expectedResultViewModel = new List<ResultInfoViewModel>();
            _mockPmWebService.Setup(x => x.UpdateCompany(companyViewModel)).ReturnsAsync(expectedResultViewModel);

            var result = await _testObject.UpdateCompany(companyViewModel);

            _mockPmWebService.Verify(x => x.UpdateCompany(companyViewModel), Times.Once);
            _mockPmWebService.Verify(x => x.UpdateCompany(It.IsAny<CompanyViewModel>()), Times.Once);
            Assert.Same(expectedResultViewModel, result);
        }

        [Fact]
        public async Task UpdateCompany_Throws_PMWebValidationException_When_Validation_Fails()
        {
            var viewModel = new CompanyViewModel();
            const string exceptionMessage = "this is some validation message";
            _mockValidator.Setup(x => x.ValidateUpdateCompanyViewModel(viewModel)).Throws(new PMWebValidationException(exceptionMessage));

            var actual = await Assert.ThrowsAsync<PMWebValidationException>(() => _testObject.UpdateCompany(viewModel));

            _mockValidator.Verify(x => x.ValidateUpdateCompanyViewModel(viewModel), Times.Once);
            _mockValidator.Verify(x => x.ValidateUpdateCompanyViewModel(It.IsAny<CompanyViewModel>()), Times.Once);

            _mockPmWebService.Verify(x => x.UpdateCompany(It.IsAny<CompanyViewModel>()), Times.Never);
            Assert.Equal(exceptionMessage, actual.Message);
        }

        [Fact]
        public async Task DeleteCompany_Calls_Service()
        {
            const string companyId = "CompanyId";

            await _testObject.DeleteCompanyAsync(companyId);

            _mockPmWebService.Verify(x => x.DeleteCompany(companyId), Times.Once);
            _mockPmWebService.Verify(x => x.DeleteCompany(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task DeleteCompany_Returns_ResultInfoViewModel_FromService()
        {
            const string companyId = "CompanyId";
            var expectedResultViewModel = new List<ResultInfoViewModel>();
            _mockPmWebService.Setup(x => x.DeleteCompany(companyId)).ReturnsAsync(expectedResultViewModel);

            var result = await _testObject.DeleteCompanyAsync(companyId);

            _mockPmWebService.Verify(x => x.DeleteCompany(companyId), Times.Once);
            _mockPmWebService.Verify(x => x.DeleteCompany(It.IsAny<string>()), Times.Once);
            Assert.Same(expectedResultViewModel, result);
        }

        #endregion Company

        #region Committments

        [Fact]
        public async Task GetCommitmentsByLastUpdateDateAsync_Calls_PMWebService()
        {
            var commitmentId = "001";
            var companyvm = new CommitmentInfoViewModel
            {
                CommitmentID = commitmentId
            };
            var lastUpdateDate = DateTime.Parse("07-04-2019");

            var resultInfoVM = new List<CommitmentInfoViewModel>();

            _mockPmWebService.Setup(x => x.GetCommitmentsByLastUpdateDateAsync(lastUpdateDate)).ReturnsAsync(resultInfoVM);

            var actualViewModel = await _testObject.GetCommitmentsByLastUpdateDateAsync(lastUpdateDate);

            _mockPmWebService.Verify(x => x.GetCommitmentsByLastUpdateDateAsync(lastUpdateDate), Times.Once);
            _mockPmWebService.Verify(x => x.GetCommitmentsByLastUpdateDateAsync(It.IsAny<DateTime>()), Times.Once);

            Assert.Same(resultInfoVM, actualViewModel);
        }

        [Fact]
        public async Task GetCommitmentsByLastUpdateDateAndStatusAsync_Calls_PMWebService()
        {
            var commitmentId = "001";
            var companyvm = new CommitmentInfoViewModel
            {
                CommitmentID = commitmentId
            };
            var lastUpdateDate = DateTime.Parse("07-04-2019");
            var status = "Approved";

            var resultInfoVM = new List<CommitmentInfoViewModel>();

            _mockPmWebService.Setup(x => x.GetCommitmentsByLastUpdateDateAndStatusAsync(lastUpdateDate, status)).ReturnsAsync(resultInfoVM);

            var actualViewModel = await _testObject.GetCommitmentsByLastUpdateDateAndStatusAsync(lastUpdateDate, status);

            _mockPmWebService.Verify(x => x.GetCommitmentsByLastUpdateDateAndStatusAsync(lastUpdateDate, status), Times.Once);
            _mockPmWebService.Verify(x => x.GetCommitmentsByLastUpdateDateAndStatusAsync(It.IsAny<DateTime>(), It.IsAny<string>()), Times.Once);

            Assert.Same(resultInfoVM, actualViewModel);
        }

        #endregion Committments

        #region Change Orders

        [Fact]
        public async Task GetCommitmentCOsByLastUpdateDateAsync_Calls_PMWebService()
        {
            var commitmentId = 1;
            var companyvm = new CommitmentCOInfoViewModel
            {
                CommitmentId = commitmentId
            };
            var lastUpdateDate = DateTime.Parse("07-04-2019");

            var resultInfoVM = new List<CommitmentCOInfoViewModel>();

            _mockPmWebService.Setup(x => x.GetCommitmentCOsByLastUpdateDateAsync(lastUpdateDate)).ReturnsAsync(resultInfoVM);

            var actualViewModel = await _testObject.GetCommitmentCOsByLastUpdateDateAsync(lastUpdateDate);

            _mockPmWebService.Verify(x => x.GetCommitmentCOsByLastUpdateDateAsync(lastUpdateDate), Times.Once);
            _mockPmWebService.Verify(x => x.GetCommitmentCOsByLastUpdateDateAsync(It.IsAny<DateTime>()), Times.Once);

            Assert.Same(resultInfoVM, actualViewModel);
        }

        [Fact]
        public async Task GetCommitmentCOsByLastUpdateDateAndStatusAsync_Calls_PMWebService()
        {
            var commitmentId = 1;
            var companyvm = new CommitmentCOInfoViewModel
            {
                CommitmentId = commitmentId
            };
            var lastUpdateDate = DateTime.Parse("07-04-2019");
            var status = "Approved";

            var resultInfoVM = new List<CommitmentCOInfoViewModel>();

            _mockPmWebService.Setup(x => x.GetCommitmentCOsByLastUpdateDateAndStatusAsync(lastUpdateDate, status)).ReturnsAsync(resultInfoVM);

            var actualViewModel = await _testObject.GetCommitmentCOsByLastUpdateDateAndStatusAsync(lastUpdateDate, status);

            _mockPmWebService.Verify(x => x.GetCommitmentCOsByLastUpdateDateAndStatusAsync(lastUpdateDate, status), Times.Once);
            _mockPmWebService.Verify(x => x.GetCommitmentCOsByLastUpdateDateAndStatusAsync(It.IsAny<DateTime>(), It.IsAny<string>()), Times.Once);

            Assert.Same(resultInfoVM, actualViewModel);
        }

        #endregion Change Orders

        #region Cost Codes

        [Fact]
        public async Task GetCostCodeDetailFullInfoAsync_Calls_PMWebService()
        {
            var costCode = "1";
            var projectNumber = "1";
            var costCodeModel = new CostCodeDetailFullInfo()
            {
                CostCode = costCode
            };

            var result = new CostCodeDetailFullInfoViewModel()
            {
                CostCode = costCode
            };


            _mockPmWebService.Setup(x => x.GetCostCodeDetailFullInfoAsync(projectNumber, costCode)).ReturnsAsync(result);

            var actualViewModel = await _testObject.GetCostCodeDetailFullInfoAsync(projectNumber, costCode);

            _mockPmWebService.Verify(x => x.GetCostCodeDetailFullInfoAsync(projectNumber, costCode), Times.Once);
            _mockPmWebService.Verify(x => x.GetCostCodeDetailFullInfoAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);

            Assert.Same(result, actualViewModel);
        }

        [Fact]
        public async Task GetCostCodeByProjectNumberAsync_Calls_PMWebService()
        {

            var projectNumber = "1";
            var costCodeModel = new CostCodeInfo()
            {
                ProjectNumber = projectNumber
            };

            var result = new CostCodeInfoViewModel()
            {
                ProjectNumber = projectNumber
            };


            _mockPmWebService.Setup(x => x.GetCostCodeByProjectNumberAsync(projectNumber)).ReturnsAsync(result);

            var actualViewModel = await _testObject.GetCostCodeByProjectNumberAsync(projectNumber);

            _mockPmWebService.Verify(x => x.GetCostCodeByProjectNumberAsync(projectNumber), Times.Once);
            _mockPmWebService.Verify(x => x.GetCostCodeByProjectNumberAsync(It.IsAny<string>()), Times.Once);

            Assert.Same(result, actualViewModel);
        }

        #endregion Cost Codes

        #region MiscInvoice

        [Fact]
        public async Task GetMiscellaneousInvoicesByLastUpdateDateAsync_Calls_PMWebService()
        {
            var miscInvoiceNumber = "001";
            var miscInvoiceVM = new MiscellaneousInvoiceViewModel()
            {
                MiscInvoiceNumber = miscInvoiceNumber
            };
            var lastUpdateDate = DateTime.Parse("07-04-2019");

            var resultInfoVM = new List<MiscellaneousInvoiceViewModel>();

            _mockPmWebService.Setup(x => x.GetMiscellaneousInvoicesByLastUpdateDateAsync(lastUpdateDate)).ReturnsAsync(resultInfoVM);

            var actualViewModel = await _testObject.GetMiscellaneousInvoicesByLastUpdateDateAsync(lastUpdateDate);

            _mockPmWebService.Verify(x => x.GetMiscellaneousInvoicesByLastUpdateDateAsync(lastUpdateDate), Times.Once);
            _mockPmWebService.Verify(x => x.GetMiscellaneousInvoicesByLastUpdateDateAsync(It.IsAny<DateTime>()), Times.Once);

            Assert.Same(resultInfoVM, actualViewModel);
        }

        [Fact]
        public async Task GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync_Calls_PMWebService()
        {
            var approvedStatus = "Approved";
            var miscInvoiceNumber = "001";
            var miscInvoiceVM = new MiscellaneousInvoiceViewModel()
            {
                MiscInvoiceNumber = miscInvoiceNumber
            };
            var lastUpdateDate = DateTime.Parse("07-04-2019");

            var resultInfoVM = new List<MiscellaneousInvoiceViewModel>();

            _mockPmWebService.Setup(x => x.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, approvedStatus)).ReturnsAsync(resultInfoVM);

            var actualViewModel = await _testObject.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, approvedStatus);

            _mockPmWebService.Verify(x => x.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, approvedStatus), Times.Once);
            _mockPmWebService.Verify(x => x.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(It.IsAny<DateTime>(), It.IsAny<string>()), Times.Once);

            Assert.Same(resultInfoVM, actualViewModel);
        }

        #endregion MiscInvoice

        #region ProgressInvoice

        [Fact]
        public async Task GetProgressInvoicesByLastUpdateDateAsync_Calls_PMWebService()
        {
            var recordNumber = "001";
            var progressInvoiceVM = new ProgressInvoiceViewModel()
            {
                RecordNumber = recordNumber
            };
            var lastUpdateDate = DateTime.Parse("07-04-2019");

            var resultInfoVM = new List<ProgressInvoiceViewModel>();

            _mockPmWebService.Setup(x => x.GetProgressInvoicesByLastUpdateDateAsync(lastUpdateDate)).ReturnsAsync(resultInfoVM);

            var actualViewModel = await _testObject.GetProgressInvoicesByLastUpdateDateAsync(lastUpdateDate);

            _mockPmWebService.Verify(x => x.GetProgressInvoicesByLastUpdateDateAsync(lastUpdateDate), Times.Once);
            _mockPmWebService.Verify(x => x.GetProgressInvoicesByLastUpdateDateAsync(It.IsAny<DateTime>()), Times.Once);

            Assert.Same(resultInfoVM, actualViewModel);
        }

        [Fact]
        public async Task GetProgressInvoicesByLastUpdateDateAndStatusAsync_Calls_PMWebService()
        {
            var approvedStatus = "Approved";
            var recordNumber = "001";
            var progressInvoiceVM = new ProgressInvoiceViewModel()
            {
                RecordNumber = recordNumber
            };
            var lastUpdateDate = DateTime.Parse("07-04-2019");

            var resultInfoVM = new List<ProgressInvoiceViewModel>();

            _mockPmWebService.Setup(x => x.GetProgressInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, approvedStatus)).ReturnsAsync(resultInfoVM);

            var actualViewModel = await _testObject.GetProgressInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, approvedStatus);

            _mockPmWebService.Verify(x => x.GetProgressInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, approvedStatus), Times.Once);
            _mockPmWebService.Verify(x => x.GetProgressInvoicesByLastUpdateDateAndStatusAsync(It.IsAny<DateTime>(), It.IsAny<string>()), Times.Once);

            Assert.Same(resultInfoVM, actualViewModel);
        }

        #endregion ProgressInvoice

        #region APPayment

        [Theory]
        [InlineData("SU0001", "ABC123")]
        [InlineData("SU0001", null)]
        public async Task GetAPPaymentById_Calls_PmWebService(string aPPaymentId, string referenceId)
        {
            var expectedAPPaymentViewModel = new APPaymentViewModel
            {
                ID = aPPaymentId,
                Reference = referenceId
            };

            _mockPmWebService.Setup(x => x.GetAPPaymentById(aPPaymentId, referenceId)).ReturnsAsync(expectedAPPaymentViewModel);

            var actualViewModel = await _testObject.GetAPPaymentById(aPPaymentId, referenceId);

            _mockPmWebService.Verify(x => x.GetAPPaymentById(aPPaymentId, referenceId), Times.Once);
            _mockPmWebService.Verify(x => x.GetAPPaymentById(It.IsAny<string>(), It.IsAny<string>()), Times.Once);

            Assert.Same(expectedAPPaymentViewModel, actualViewModel);
        }

        [Fact]
        public async Task AddAPPayment_Calls_PmWebService()
        {
            const string aPPaymentId = "SU0001";
            var aPPaymentvm = new APPaymentViewModel
            {
                ID = aPPaymentId
            };

            var resultInfoVM = new ResultInfoViewModel[1];

            _mockPmWebService.Setup(x => x.AddAPPaymentAsync(aPPaymentvm)).ReturnsAsync(resultInfoVM);

            var actualViewModel = await _testObject.AddAPPaymentAsync(aPPaymentvm);

            _mockPmWebService.Verify(x => x.AddAPPaymentAsync(aPPaymentvm), Times.Once);
            _mockPmWebService.Verify(x => x.AddAPPaymentAsync(It.IsAny<APPaymentViewModel>()), Times.Once);

            Assert.Same(resultInfoVM, actualViewModel);
        }

        [Fact]
        public async Task UpdateAPPayment_Returns_List_Of_ResultInfoViewModel_FromService()
        {
            var aPPaymentViewModel = new APPaymentViewModel();
            var expectedResultViewModel = new List<ResultInfoViewModel>();
            _mockPmWebService.Setup(x => x.UpdateAPPaymentAsync(aPPaymentViewModel)).ReturnsAsync(expectedResultViewModel);

            var result = await _testObject.UpdateAPPaymentAsync(aPPaymentViewModel);

            _mockPmWebService.Verify(x => x.UpdateAPPaymentAsync(aPPaymentViewModel), Times.Once);
            _mockPmWebService.Verify(x => x.UpdateAPPaymentAsync(It.IsAny<APPaymentViewModel>()), Times.Once);
            Assert.Same(expectedResultViewModel, result);
        }

        #endregion

        #region Journal Entry

        [Fact]
        public async Task GetJournalEntryById_Calls_PmWebService()
        {
            var journalEntryId = 123456;
            var expectedJournalViewModel = new JournalEntryViewModel
            {
                SystemId = journalEntryId
            };

            _mockPmWebService.Setup(x => x.GetJournalEntryById(journalEntryId.ToString())).ReturnsAsync(expectedJournalViewModel);

            var actualViewModel = await _testObject.GetJournalEntryById(journalEntryId.ToString());

            _mockPmWebService.Verify(x => x.GetJournalEntryById(journalEntryId.ToString()), Times.Once);
            _mockPmWebService.Verify(x => x.GetJournalEntryById(It.IsAny<string>()), Times.Once);

            Assert.Same(expectedJournalViewModel, actualViewModel);
        }

        [Fact]
        public async Task AddJournalEntries_Calls_PmWebService()
        {
            var journalEntryId = 123456;
            var journaldata = new JournalEntryViewModel
            {
                SystemId = journalEntryId
            };

            var resultInfoVM = new ResultInfoViewModel[1];

            _mockPmWebService.Setup(x => x.AddJournalEntriesAsync(journaldata)).ReturnsAsync(resultInfoVM);

            var actualViewModel = await _testObject.AddJournalEntriesAsync(journaldata);

            _mockPmWebService.Verify(x => x.AddJournalEntriesAsync(journaldata), Times.Once);
            _mockPmWebService.Verify(x => x.AddJournalEntriesAsync(It.IsAny<JournalEntryViewModel>()), Times.Once);

            Assert.Same(resultInfoVM, actualViewModel);
        }

        [Fact]
        public async Task UpdateJournalEntries_Returns_List_Of_ResultInfoViewModel_FromService()
        {
            var journalViewModel = new JournalEntryViewModel();
            var expectedResultViewModel = new List<ResultInfoViewModel>();
            _mockPmWebService.Setup(x => x.UpdateJournalEntriesAsync(journalViewModel)).ReturnsAsync(expectedResultViewModel);

            var result = await _testObject.UpdateJournalEntriesAsync(journalViewModel);

            _mockPmWebService.Verify(x => x.UpdateJournalEntriesAsync(journalViewModel), Times.Once);
            _mockPmWebService.Verify(x => x.UpdateJournalEntriesAsync(It.IsAny<JournalEntryViewModel>()), Times.Once);
            Assert.Same(expectedResultViewModel, result);
        }

        #endregion
    }
}
