using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using EA.PMWeb.Core.Models.ApPayments.svc;
using EA.PMWeb.Core.Models.Commitments.svc;
using EA.PMWeb.Core.Models.Companies.svc;
using EA.PMWeb.Core.Models.CostCode.svc;
using EA.PMWeb.Core.ViewModels;
using EA.PMWeb.Core.ViewModels.Commitments.svc;
using EA.PMWeb.Core.ViewModels.CostCode.svc;
using EA.PMWeb.Models.MiscellaneousInvoices.svc;
using EA.PMWeb.Models.ProgressInvoices.svc;
using EA.PMWeb.ViewModels.MiscellaneousInvoices.svc;
using EA.PMWeb.ViewModels.ProgressInvoices.svc;
using Moq;
using Xunit;

namespace EA.PMWeb.Core.Tests
{
    public class PMWebServiceTests
    {
        private readonly PMWebService _testObject;
        private readonly Mock<IPMWebClientWrapper> _mockPmWebClientWrapper;
        private readonly Mock<ILoggerWrapper> _mockLogger;
        private readonly Mock<IMapper> _mockMapper;

        public PMWebServiceTests()
        {
            _mockPmWebClientWrapper = new Mock<IPMWebClientWrapper>();
            _mockLogger = new Mock<ILoggerWrapper>();
            _mockMapper = new Mock<IMapper>();

            _testObject = new PMWebService(_mockLogger.Object, _mockPmWebClientWrapper.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetCompanyId_Maps_Result_To_ViewModel()
        {
            const string companyId = "EX101";
            var company = new Company();
            var wrapperResult = new PMWebCompanyResponse
            {
                Company = new List<Company>
            {
                 company
            }
            };
            var expectedResult = new CompanyViewModel();
            _mockPmWebClientWrapper.Setup(x => x.GetCompanyByIdAsync(companyId)).ReturnsAsync(wrapperResult);
            _mockMapper.Setup(x => x.Map<CompanyViewModel>(company)).Returns(expectedResult);

            var actual = await _testObject.GetCompanyById(companyId);

            Assert.Same(expectedResult, actual);
        }

        [Fact]
        public async Task GetCompanyId_Calls_Client()
        {
            const string companyId = "EX101";
            _mockPmWebClientWrapper.Setup(x => x.GetCompanyByIdAsync(companyId)).ReturnsAsync(new PMWebCompanyResponse());

            await _testObject.GetCompanyById(companyId);

            _mockPmWebClientWrapper.Verify(x => x.GetCompanyByIdAsync(companyId), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetCompanyByIdAsync(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task GetCompanyId_Handles_Exceptions_From_ClientWrapper()
        {
            var exception = new Exception("Something bad happened");
            _mockPmWebClientWrapper.Setup(x => x.GetCompanyByIdAsync(It.IsAny<string>()))
                .ThrowsAsync(exception);

            var actual = await _testObject.GetCompanyById("DoesntMatter");

            _mockLogger.Verify(x => x.Fatal("Failed to get company from PMWeb", exception), Times.Once);
            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);
            Assert.Null(actual);
        }

        [Fact]
        public async Task GetCompanyId_Handles_Exceptions_From_Mapper()
        {
            var exception = new Exception("Something bad happened");
            var company = new Company();
            _mockPmWebClientWrapper.Setup(x => x.GetCompanyByIdAsync(It.IsAny<string>()))
                .ReturnsAsync(new PMWebCompanyResponse
                {
                    Company = new List<Company>
                    {
                        company
                    }
                });
            _mockMapper.Setup(x => x.Map<CompanyViewModel>(company)).Throws(exception);

            var actual = await _testObject.GetCompanyById("DoesntMatter");

            _mockLogger.Verify(x => x.Fatal("Failed to get company from PMWeb", exception), Times.Once);
            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);
            Assert.Null(actual);
        }

        [Fact]
        public async Task GetCompanyId_Logs_Message_After_Mapping()
        {
            var company = new Company();
            _mockPmWebClientWrapper.Setup(x => x.GetCompanyByIdAsync(It.IsAny<string>()))
                .ReturnsAsync(new PMWebCompanyResponse
                {
                    Company = new List<Company>
                    {
                        company
                    }
                });
            await _testObject.GetCompanyById("Anything");

            _mockLogger.Verify(x => x.Information("Successfully retrieved Company From PMWeb"), Times.Once);
            _mockLogger.Verify(x => x.Information(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task AddCompany_Returns_ResultInfoViewModel()
        {
            //Arrange
            const string companyId = "EX101";
            var companyvm = new CompanyViewModel() { CompanyID = companyId };
            var resultInfo = new List<ResultInfoViewModel>()
            {
                new ResultInfoViewModel()
            };
            var company = new Company() { CompanyID = companyId };
            var expectedResult = new List<ResultInfoViewModel>
            {
                new ResultInfoViewModel()
            };
            _mockPmWebClientWrapper.Setup(x => x.AddCompanyAsync(company)).ReturnsAsync(resultInfo);
            _mockMapper.Setup(x => x.Map<Company>(companyvm)).Returns(company);
            _mockMapper.Setup(x => x.Map<IList<ResultInfoViewModel>>(resultInfo)).Returns(expectedResult);

            //Act
            var actual = await _testObject.AddCompanyAsync(companyvm);

            //Assert
            _mockMapper.Verify(x => x.Map<Company>(companyvm), Times.Once);
            _mockMapper.Verify(x => x.Map<Company>(It.IsAny<CompanyViewModel>()), Times.Once);

            _mockPmWebClientWrapper.Verify(x => x.AddCompanyAsync(company), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.AddCompanyAsync(It.IsAny<Company>()), Times.Once);

            _mockMapper.Verify(x => x.Map<IList<ResultInfoViewModel>>(resultInfo), Times.Once);
            _mockMapper.Verify(x => x.Map<IList<ResultInfoViewModel>>(It.IsAny<List<ResultInfoViewModel>>()), Times.Once);
            Assert.Same(expectedResult, actual);
        }

        [Fact]
        public async Task AddCompany_Returns_Null_When_Mapper_Throws()
        {
            //Arrange
            const string companyId = "EX101";
            var companyvm = new CompanyViewModel() { CompanyID = companyId };
            var expectedResult = new Exception();
            var company = new Company() { CompanyID = companyId };

            _mockMapper.Setup(x => x.Map<Company>(It.IsAny<CompanyViewModel>())).Throws(expectedResult);

            //Act
            var actual = await _testObject.AddCompanyAsync(companyvm);

            Assert.Null(actual);

            _mockLogger.Verify(x => x.Fatal("Failed to add company", expectedResult), Times.Once);
            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);
        }

        [Fact]
        public async Task AddCompany_Returns_Null_When_AddCompanyAsync_Throws()
        {
            //Arrange
            const string companyId = "EX101";
            var companyvm = new CompanyViewModel() { CompanyID = companyId };
            var expectedResult = new Exception();
            var company = new Company() { CompanyID = companyId };

            _mockPmWebClientWrapper.Setup(x => x.AddCompanyAsync(It.IsAny<Company>())).Throws(expectedResult);

            //Act
            var actual = await _testObject.AddCompanyAsync(companyvm);

            Assert.Null(actual);

            _mockLogger.Verify(x => x.Fatal("Failed to add company", expectedResult), Times.Once);
            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);
        }

        [Fact]
        public async Task UpdateCompany_GetsResponseFromClientWrapper()
        {
            var companyViewModel = new CompanyViewModel();

            var resultInfoViewModel = new List<ResultInfoViewModel>();
            resultInfoViewModel.Add(new ResultInfoViewModel());
            var companyDomainModel = new Company();
            _mockMapper.Setup(x => x.Map<Company>(companyViewModel)).Returns(companyDomainModel);
            _mockPmWebClientWrapper.Setup(x => x.UpdateCompany(companyDomainModel))
                .ReturnsAsync(resultInfoViewModel);

            var actual = await _testObject.UpdateCompany(companyViewModel);

            _mockPmWebClientWrapper.Verify(x => x.UpdateCompany(companyDomainModel), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.UpdateCompany(It.IsAny<Company>()), Times.Once);
            Assert.Same(resultInfoViewModel, actual);
        }

        [Fact]
        public async Task UpdateCompany_Logs_Call_To_PmWeb()
        {
            await _testObject.UpdateCompany(new CompanyViewModel());

            _mockLogger.Verify(x => x.Information("Successfully sent company update to PMWeb"));
        }

        [Fact]
        public async Task UpdateCompany_Handles_Exceptions_From_ClientWrapper()
        {
            var exception = new Exception("Something bad happened");
            var companyDomainModel = new Company();
            var companyVM = new CompanyViewModel
            {
                CompanyID = "HingleMcCringleberry"
            };
            _mockMapper.Setup(x => x.Map<Company>(companyVM)).Returns(companyDomainModel);
            _mockPmWebClientWrapper.Setup(x => x.UpdateCompany(companyDomainModel)).Throws(exception);
            var actual = await _testObject.UpdateCompany(companyVM);

            _mockLogger.Verify(x => x.Fatal("Update Failed for CompanyId: HingleMcCringleberry", exception), Times.Once);
            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);
            Assert.Null(actual);
        }

        [Fact]
        public async Task UpdateCompany_Maps_ViewModel_To_DomainModel()
        {
            var companyViewModel = new CompanyViewModel();
            var companyDomainModel = new Company();

            _mockMapper.Setup(x => x.Map<Company>(companyViewModel)).Returns(companyDomainModel);

            await _testObject.UpdateCompany(companyViewModel);

            _mockMapper.Verify(x => x.Map<Company>(companyViewModel), Times.Once);
            _mockMapper.Verify(x => x.Map<Company>(It.IsAny<CompanyViewModel>()), Times.Once);
        }

        [Fact]
        public async Task UpdateCompany_Handles_Exceptions_From_ClientMapper()
        {
            var exception = new Exception("Something bad happened");
            _mockMapper.Setup(x => x.Map<Company>(It.IsAny<CompanyViewModel>())).Throws(exception);

            var companyViewModel = new CompanyViewModel { CompanyID = "HingleMcCringleberry" };
            var actual = await _testObject.UpdateCompany(companyViewModel);

            _mockLogger.Verify(x => x.Fatal("Update Failed for CompanyId: HingleMcCringleberry", exception), Times.Once);
            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);
            Assert.Null(actual);
        }

        [Fact]
        public async Task DeleteCompany_Handles_When_Company_Is_Not_Valid()
        {
            var id = "DoesntMatter";
            var exception = new Exception("Something bad happened");
            _mockPmWebClientWrapper.Setup(x => x.GetCompanyByIdAsync(id)).Throws(exception);

            var actual = await _testObject.DeleteCompany(id);

            _mockLogger.Verify(x => x.Fatal("Unknown Company Id", exception), Times.Once);
            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);
            Assert.Null(actual);
        }

        [Fact]
        public async Task DeleteCompany_Updates_Company_With_IsActive_False()
        {
            var companyid = "companyId";
            var expectedCompany = new Company { CompanyID = companyid };
            var pmWebResponse = new PMWebCompanyResponse
            {
                Company = new List<Company>
                {
                    expectedCompany
                }
            };
            var resultInfoViewModel = new List<ResultInfoViewModel>() { new ResultInfoViewModel { ObjectType = "Company", ReferenceId = companyid, StatusCode = "S", SystemId = 123 } };

            _mockPmWebClientWrapper.Setup(x => x.GetCompanyByIdAsync(companyid)).ReturnsAsync(pmWebResponse);
            _mockPmWebClientWrapper.Setup(x => x.UpdateCompany(expectedCompany)).ReturnsAsync(resultInfoViewModel);

            var actual = await _testObject.DeleteCompany(companyid);

            _mockPmWebClientWrapper.Verify(x => x.GetCompanyByIdAsync(companyid), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetCompanyByIdAsync(It.IsAny<string>()), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.UpdateCompany(expectedCompany), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.UpdateCompany(It.IsAny<Company>()), Times.Once);

            Assert.Same(resultInfoViewModel, actual);
        }

        [Fact]
        public async Task UpdateCompanyWithNoAddress_Maps_ViewModel_To_DomainModel()
        {
            var companyid = "companyId";
            var companyViewModel = new CompanyViewModel();
            companyViewModel.Addresses = new List<AddressViewModel>();
            companyViewModel.Addresses.Add(
                new AddressViewModel
                {
                    SystemId = 0
                }
                );
            var companyDomainModel = new Company();
            companyDomainModel.Addresses = new List<Address>();
            companyDomainModel.Addresses.Add(
                new Address
                {
                    SystemId = 0
                }
                );

            var resultInfoViewModel = new List<ResultInfoViewModel>() { new ResultInfoViewModel { ObjectType = "Company", ReferenceId = companyid, StatusCode = "S", SystemId = 123 } };

            _mockMapper.Setup(x => x.Map<Company>(companyViewModel)).Returns(companyDomainModel);
            _mockPmWebClientWrapper.Setup(x => x.UpdateCompany(companyDomainModel)).ReturnsAsync(resultInfoViewModel);

            var actual = await _testObject.UpdateCompany(companyViewModel);


            _mockMapper.Verify(x => x.Map<Company>(companyViewModel), Times.Once);
            _mockMapper.Verify(x => x.Map<Company>(It.IsAny<CompanyViewModel>()), Times.Once);
        }

        [Fact]
        public async Task AddCompanyAddresses_Maps_ViewModel_To_DomainModel()
        {
            var companyid = "companyId";
            var addressViewModel = new AddressViewModel { SystemId = 0 };
            var listOfAddressViewModels = new List<AddressViewModel>();
            listOfAddressViewModels.Add(addressViewModel);

            var addressDomainModel = new Address { SystemId = 0 };
            var listOfAddressDomainModels = new List<Address>();
            listOfAddressDomainModels.Add(addressDomainModel);

            var resultInfoViewModels = new List<ResultInfoViewModel>() { new ResultInfoViewModel { ObjectType = "Address", ReferenceId = companyid, StatusCode = "S", SystemId = 123 } };

            _mockMapper.Setup(x => x.Map<List<Address>>(listOfAddressViewModels)).Returns(listOfAddressDomainModels);
            _mockPmWebClientWrapper.Setup(x => x.AddCompanyAddressesAsync(listOfAddressDomainModels)).ReturnsAsync(resultInfoViewModels);

            var actual = await _testObject.AddCompanyAddressesAsync(listOfAddressViewModels);


            _mockMapper.Verify(x => x.Map<List<Address>>(listOfAddressViewModels), Times.Once);
            _mockMapper.Verify(x => x.Map<List<Address>>(It.IsAny<List<AddressViewModel>>()), Times.Once);
        }

        #region Commitment

        [Fact]
        public async Task GetCommitments_Returns_CommitmentInfoViewModel()
        {
            //Arrange
            var lastUpdateDate = DateTime.Parse("07-04-2019");
            var commitmentId = "001";
            var commitmentvm = new CommitmentInfoViewModel() { CommitmentID = commitmentId };

            var commitments = new List<CommitmentInfo>()
            {
                new CommitmentInfo{ CommitmentID = commitmentId }
            };
            var expectedResult = new List<CommitmentInfoViewModel>
            {
                new CommitmentInfoViewModel()
                { CommitmentID = commitmentId }
            };
            var commitmentVMs = new List<CommitmentInfoViewModel>
            {
                new CommitmentInfoViewModel()
                { CommitmentID = commitmentId }
            };

            _mockPmWebClientWrapper.Setup(x => x.GetCommitmentsByLastUpdateDateAsync(lastUpdateDate)).ReturnsAsync(commitments);
            _mockMapper.Setup(x => x.Map<IList<CommitmentInfoViewModel>>(commitments)).Returns(commitmentVMs);

            //Act
            var actual = await _testObject.GetCommitmentsByLastUpdateDateAsync(lastUpdateDate);

            //Assert
            _mockPmWebClientWrapper.Verify(x => x.GetCommitmentsByLastUpdateDateAsync(lastUpdateDate), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetCommitmentsByLastUpdateDateAsync(It.IsAny<DateTime>()), Times.Once);
            Assert.Same(expectedResult[0].CommitmentID, actual[0].CommitmentID);
        }

        [Fact]
        public async Task GetCommitmentsByLastUpdateDateAndStatus_Returns_CommitmentInfoViewModel()
        {
            //Arrange
            var lastUpdateDate = DateTime.Parse("07-04-2019");
            var status = "Approved";
            var commitmentId = "001";
            var commitmentvm = new CommitmentInfoViewModel() { CommitmentID = commitmentId };

            var commitments = new List<CommitmentInfo>()
            {
                new CommitmentInfo{ CommitmentID = commitmentId }
            };
            var expectedResult = new List<CommitmentInfoViewModel>
            {
                new CommitmentInfoViewModel()
                { CommitmentID = commitmentId }
            };
            var commitmentVMs = new List<CommitmentInfoViewModel>
            {
                new CommitmentInfoViewModel()
                { CommitmentID = commitmentId }
            };

            _mockPmWebClientWrapper.Setup(x => x.GetCommitmentsByLastUpdateDateAndStatusAsync(lastUpdateDate, status)).ReturnsAsync(commitments);
            _mockMapper.Setup(x => x.Map<IList<CommitmentInfoViewModel>>(commitments)).Returns(commitmentVMs);

            //Act
            var actual = await _testObject.GetCommitmentsByLastUpdateDateAndStatusAsync(lastUpdateDate, status);

            //Assert
            _mockPmWebClientWrapper.Verify(x => x.GetCommitmentsByLastUpdateDateAndStatusAsync(lastUpdateDate, status), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetCommitmentsByLastUpdateDateAndStatusAsync(It.IsAny<DateTime>(), It.IsAny<string>()), Times.Once);
            Assert.Same(expectedResult[0].CommitmentID, actual[0].CommitmentID);
        }

        #endregion Commitment


        #region Change Orders

        [Fact]
        public async Task GetCommitmentCOsByLastUpdatedDate_Returns_CommitmentsViewModel()
        {
            //Arrange
            var lastUpdateDate = DateTime.Parse("07-04-2019");
            var commitmentId = 1;
            var commitmentvm = new CommitmentCOInfoViewModel() { CommitmentId = commitmentId };

            var commitments = new List<CommitmentCOInfo>()
            {
                new CommitmentCOInfo{ CommitmentId = commitmentId }
            };
            var expectedResult = new List<CommitmentCOInfoViewModel>
            {
                new CommitmentCOInfoViewModel()
                { CommitmentId = commitmentId }
            };
            var commitmentVMs = new List<CommitmentCOInfoViewModel>
            {
                new CommitmentCOInfoViewModel()
                { CommitmentId = commitmentId }
            };

            _mockPmWebClientWrapper.Setup(x => x.GetCommitmentCOsByLastUpdateDateAsync(lastUpdateDate)).ReturnsAsync(commitments);
            _mockMapper.Setup(x => x.Map<IList<CommitmentCOInfoViewModel>>(commitments)).Returns(commitmentVMs);

            //Act
            var actual = await _testObject.GetCommitmentCOsByLastUpdateDateAsync(lastUpdateDate);

            //Assert
            _mockPmWebClientWrapper.Verify(x => x.GetCommitmentCOsByLastUpdateDateAsync(lastUpdateDate), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetCommitmentCOsByLastUpdateDateAsync(It.IsAny<DateTime>()), Times.Once);
            Assert.Equal(expectedResult[0].CommitmentId, actual[0].CommitmentId);
        }
        [Fact]
        public async Task GetCommitmentCOsByLastUpdatedDateAndStatus_Returns_CommitmentsViewModel()
        {
            //Arrange
            var lastUpdateDate = DateTime.Parse("07-04-2019");
            var status = "Approved";
            var commitmentId = 1;
            var commitmentvm = new CommitmentCOInfoViewModel() { CommitmentId = commitmentId };

            var commitments = new List<CommitmentCOInfo>()
            {
                new CommitmentCOInfo{ CommitmentId = commitmentId }
            };
            var expectedResult = new List<CommitmentCOInfoViewModel>
            {
                new CommitmentCOInfoViewModel()
                { CommitmentId = commitmentId }
            };
            var commitmentVMs = new List<CommitmentCOInfoViewModel>
            {
                new CommitmentCOInfoViewModel()
                { CommitmentId = commitmentId }
            };

            _mockPmWebClientWrapper.Setup(x => x.GetCommitmentCOsByLastUpdateDateAndStatusAsync(lastUpdateDate, status)).ReturnsAsync(commitments);
            _mockMapper.Setup(x => x.Map<IList<CommitmentCOInfoViewModel>>(commitments)).Returns(commitmentVMs);

            //Act
            var actual = await _testObject.GetCommitmentCOsByLastUpdateDateAndStatusAsync(lastUpdateDate, status);

            //Assert
            _mockPmWebClientWrapper.Verify(x => x.GetCommitmentCOsByLastUpdateDateAndStatusAsync(lastUpdateDate, status), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetCommitmentCOsByLastUpdateDateAndStatusAsync(It.IsAny<DateTime>(), It.IsAny<string>()), Times.Once);
            Assert.Equal(expectedResult[0].CommitmentId, actual[0].CommitmentId);
        }

        #endregion Change Orders

        #region Cost Codes

        [Fact]
        public async Task GetCostCodeDetailFullInfoAsync_Returns_CostCodeDetailFullInfoViewModel()
        {
            //Arrange
            var projectNumber = "1";
            var costCode = "1";

            var costCodeDetailFullInfoVM = new CostCodeDetailFullInfoViewModel()
            {
                CostCode = costCode
            };

            var costCodeFullInfo = new CostCodeDetailFullInfo()
            {
                CostCode = costCode
            };
            var expectedResult = new CostCodeDetailFullInfoViewModel
            {
                CostCode = costCode
            };

            _mockPmWebClientWrapper.Setup(x => x.GetCostCodeDetailFullInfoAsync(projectNumber, costCode)).ReturnsAsync(costCodeFullInfo);
            _mockMapper.Setup(x => x.Map<CostCodeDetailFullInfoViewModel>(costCodeFullInfo)).Returns(costCodeDetailFullInfoVM);

            //Act
            var actual = await _testObject.GetCostCodeDetailFullInfoAsync(projectNumber, costCode);

            //Assert
            _mockPmWebClientWrapper.Verify(x => x.GetCostCodeDetailFullInfoAsync(projectNumber, costCode), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetCostCodeDetailFullInfoAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            Assert.Equal(expectedResult.CostCode, actual.CostCode);
        }

        [Fact]
        public async Task GetCostCodeByProjectNumberAsync_Returns_CostCodeInfoViewModel()
        {
            //Arrange
            var projectNumber = "1";

            var costCodeDetailFullInfoVM = new CostCodeInfoViewModel()
            {
                ProjectNumber = projectNumber
            };

            var costCodeInfo = new CostCodeInfo()
            {
                ProjectNumber = projectNumber
            };
            var expectedResult = new CostCodeInfoViewModel
            {
                ProjectNumber = projectNumber
            };

            _mockPmWebClientWrapper.Setup(x => x.GetCostCodeByProjectNumberAsync(projectNumber)).ReturnsAsync(costCodeInfo);
            _mockMapper.Setup(x => x.Map<CostCodeInfoViewModel>(costCodeInfo)).Returns(costCodeDetailFullInfoVM);

            //Act
            var actual = await _testObject.GetCostCodeByProjectNumberAsync(projectNumber);

            //Assert
            _mockPmWebClientWrapper.Verify(x => x.GetCostCodeByProjectNumberAsync(projectNumber), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetCostCodeByProjectNumberAsync(It.IsAny<string>()), Times.Once);
            Assert.Equal(expectedResult.ProjectNumber, actual.ProjectNumber);
        }

        #endregion Cost Codes

        #region MiscInvoice

        [Fact]
        public async Task GetMiscellaneousInvoicesByLastUpdateDate_Returns_MiscellaneousInvoiceViewModel()
        {
            //Arrange
            var lastUpdateDate = DateTime.Parse("07-04-2019");
            var invoiceNumber = "001";
            var miscInvoiceVM = new MiscellaneousInvoiceViewModel() { MiscInvoiceNumber = invoiceNumber };

            var miscInvoices = new List<MiscellaneousInvoice>()
            {
                new MiscellaneousInvoice{ MiscInvoiceNumber = invoiceNumber }
            };
            var expectedResult = new List<MiscellaneousInvoiceViewModel>
            {
                new MiscellaneousInvoiceViewModel()
                { MiscInvoiceNumber = invoiceNumber }
            };
            var miscInvoiceVMs = new List<MiscellaneousInvoiceViewModel>
            {
                new MiscellaneousInvoiceViewModel()
                { MiscInvoiceNumber = invoiceNumber }
            };

            _mockPmWebClientWrapper.Setup(x => x.GetMiscellaneousInvoicesByLastUpdateDateAsync(lastUpdateDate)).ReturnsAsync(miscInvoices);
            _mockMapper.Setup(x => x.Map<IList<MiscellaneousInvoiceViewModel>>(miscInvoices)).Returns(miscInvoiceVMs);

            //Act
            var actual = await _testObject.GetMiscellaneousInvoicesByLastUpdateDateAsync(lastUpdateDate);

            //Assert
            _mockPmWebClientWrapper.Verify(x => x.GetMiscellaneousInvoicesByLastUpdateDateAsync(lastUpdateDate), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetMiscellaneousInvoicesByLastUpdateDateAsync(It.IsAny<DateTime>()), Times.Once);

            Assert.Same(expectedResult[0].MiscInvoiceNumber, actual[0].MiscInvoiceNumber);
        }

        [Fact]
        public async Task GetMiscellaneousInvoicesByLastUpdateDateAndStatus_Returns_List_Of_MiscellaneousInvoiceViewModel()
        {
            //Arrange
            var lastUpdateDate = DateTime.Parse("07-04-2019");
            var invoiceNumber = "001";
            var approvedStatus = "Approved";
            var miscInvoiceVM = new MiscellaneousInvoiceViewModel() { MiscInvoiceNumber = invoiceNumber };

            var miscInvoices = new List<MiscellaneousInvoice>()
            {
                new MiscellaneousInvoice{ MiscInvoiceNumber = invoiceNumber }
            };
            var expectedResult = new List<MiscellaneousInvoiceViewModel>
            {
                new MiscellaneousInvoiceViewModel()
                { MiscInvoiceNumber = invoiceNumber }
            };
            var miscInvoiceVMs = new List<MiscellaneousInvoiceViewModel>
            {
                new MiscellaneousInvoiceViewModel()
                { MiscInvoiceNumber = invoiceNumber }
            };

            _mockPmWebClientWrapper.Setup(x => x.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, approvedStatus)).ReturnsAsync(miscInvoices);
            _mockMapper.Setup(x => x.Map<IList<MiscellaneousInvoiceViewModel>>(miscInvoices)).Returns(miscInvoiceVMs);

            //Act
            var actual = await _testObject.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, approvedStatus);

            //Assert
            _mockPmWebClientWrapper.Verify(x => x.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, approvedStatus), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(It.IsAny<DateTime>(), It.IsAny<string>()), Times.Once);
            Assert.Same(expectedResult[0].MiscInvoiceNumber, actual[0].MiscInvoiceNumber);
            Assert.True(actual.GetType() == typeof(List<MiscellaneousInvoiceViewModel>));
        }

        #endregion MiscInvoice

        #region ProgressInvoice

        [Fact]
        public async Task GetprogressInvoicesByLastUpdateDate_Returns_ProgressInvoiceViewModel()
        {
            //Arrange
            var lastUpdateDate = DateTime.Parse("07-04-2019");
            var recordNumber = "001";
            var progressInvoiceVM = new ProgressInvoiceViewModel() { RecordNumber = recordNumber };

            var progressInvoices = new List<ProgressInvoice>()
            {
                new ProgressInvoice{ RecordNumber = recordNumber }
            };
            var expectedResult = new List<ProgressInvoiceViewModel>
            {
                new ProgressInvoiceViewModel()
                { RecordNumber = recordNumber }
            };
            var progressInvoiceVMs = new List<ProgressInvoiceViewModel>
            {
                new ProgressInvoiceViewModel()
                { RecordNumber = recordNumber }
            };

            _mockPmWebClientWrapper.Setup(x => x.GetProgressInvoicesByLastUpdateDateAsync(lastUpdateDate)).ReturnsAsync(progressInvoices);
            _mockMapper.Setup(x => x.Map<IList<ProgressInvoiceViewModel>>(progressInvoices)).Returns(progressInvoiceVMs);

            //Act
            var actual = await _testObject.GetProgressInvoicesByLastUpdateDateAsync(lastUpdateDate);

            //Assert
            _mockPmWebClientWrapper.Verify(x => x.GetProgressInvoicesByLastUpdateDateAsync(lastUpdateDate), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetProgressInvoicesByLastUpdateDateAsync(It.IsAny<DateTime>()), Times.Once);

            Assert.Same(expectedResult[0].RecordNumber, actual[0].RecordNumber);
        }

        [Fact]
        public async Task GetProgressInvoicesByLastUpdateDateAndStatus_Returns_List_Of_ProgressInvoiceViewModel()
        {
            //Arrange
            var lastUpdateDate = DateTime.Parse("07-04-2019");
            var recordNumber = "001";
            var approvedStatus = "Approved";
            var progressInvoiceVM = new ProgressInvoiceViewModel() { RecordNumber = recordNumber };

            var progressInvoices = new List<ProgressInvoice>()
            {
                new ProgressInvoice{ RecordNumber = recordNumber }
            };
            var expectedResult = new List<ProgressInvoiceViewModel>
            {
                new ProgressInvoiceViewModel()
                { RecordNumber = recordNumber }
            };
            var progressInvoiceVMs = new List<ProgressInvoiceViewModel>
            {
                new ProgressInvoiceViewModel()
                { RecordNumber = recordNumber }
            };

            _mockPmWebClientWrapper.Setup(x => x.GetProgressInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, approvedStatus)).ReturnsAsync(progressInvoices);
            _mockMapper.Setup(x => x.Map<IList<ProgressInvoiceViewModel>>(progressInvoices)).Returns(progressInvoiceVMs);

            //Act
            var actual = await _testObject.GetProgressInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, approvedStatus);

            //Assert
            _mockPmWebClientWrapper.Verify(x => x.GetProgressInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, approvedStatus), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetProgressInvoicesByLastUpdateDateAndStatusAsync(It.IsAny<DateTime>(), It.IsAny<string>()), Times.Once);
            Assert.Same(expectedResult[0].RecordNumber, actual[0].RecordNumber);
            Assert.True(actual.GetType() == typeof(List<ProgressInvoiceViewModel>));
        }

        #endregion ProgressInvoice

        #region APPayment

        [Theory]
        [InlineData("EX101", "ABC123")]
        [InlineData("EX101", null)]
        public async Task GetAPPayment_Calls_Client(string aPPaymentId, string referenceId)
        {
            _mockPmWebClientWrapper.Setup(x => x.GetAPPaymentByIdAsync(aPPaymentId, referenceId)).ReturnsAsync(new PMWebAPPaymentResponse());

            await _testObject.GetAPPaymentById(aPPaymentId, referenceId);

            _mockPmWebClientWrapper.Verify(x => x.GetAPPaymentByIdAsync(aPPaymentId, referenceId), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.GetAPPaymentByIdAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task GetAPPAyment_Handles_Exceptions_From_ClientWrapper()
        {
            var exception = new Exception("Something bad happened");
            _mockPmWebClientWrapper.Setup(x => x.GetAPPaymentByIdAsync(It.IsAny<string>(), null))
                .ThrowsAsync(exception);

            var actual = await _testObject.GetAPPaymentById("DoesntMatter", null);

            _mockLogger.Verify(x => x.Information($"Failed to get APPayment from PMWeb: {exception.Message}"), Times.Once);
            _mockLogger.Verify(x => x.Information(It.IsAny<string>()), Times.Once);
            Assert.Null(actual);
        }

        [Theory]
        [InlineData("EX101", "ABC123")]
        public async Task GetAPPayment_Logs_Message_After_Mapping(string aPPaymentId, string referenceId)
        {
            var aPPayment = new APPayment
            {
                ID = aPPaymentId,
                Reference = referenceId
            };
            _mockMapper.Setup(x => x.Map<APPaymentViewModel>(It.IsAny<object>())).Returns(new APPaymentViewModel { ID = aPPaymentId, Reference = referenceId });
            _mockPmWebClientWrapper.Setup(x => x.GetAPPaymentByIdAsync(aPPaymentId, referenceId))
                .ReturnsAsync(new PMWebAPPaymentResponse
                {
                    APPayments = new List<APPayment>
                    {
                        aPPayment
                    }
                });
            var actual = await _testObject.GetAPPaymentById(aPPaymentId, referenceId);

            _mockLogger.Verify(x => x.Information($"Successfully retrieved APPayment (ID: {aPPaymentId}, Reference: {referenceId}) from PMWeb"), Times.Once);
        }

        [Fact]
        public async Task AddAPPayment_Returns_ResultInfoViewModel()
        {
            //Arrange
            const string aPPPayment = "EX101";
            var aPPaymentvm = new APPaymentViewModel() { ID = aPPPayment };
            var resultInfo = new List<ResultInfoViewModel>()
            {
                new ResultInfoViewModel()
            };
            var aPPaymentObj = new APPayment() { ID = aPPPayment };
            var expectedResult = new List<ResultInfoViewModel>
            {
                new ResultInfoViewModel()
            };
            _mockPmWebClientWrapper.Setup(x => x.AddAPPaymentAsync(aPPaymentObj)).ReturnsAsync(resultInfo);
            _mockMapper.Setup(x => x.Map<APPayment>(aPPaymentvm)).Returns(aPPaymentObj);
            _mockMapper.Setup(x => x.Map<IList<ResultInfoViewModel>>(resultInfo)).Returns(expectedResult);

            //Act
            var actual = await _testObject.AddAPPaymentAsync(aPPaymentvm);

            //Assert
            _mockMapper.Verify(x => x.Map<APPayment>(aPPaymentvm), Times.Once);
            _mockMapper.Verify(x => x.Map<APPayment>(It.IsAny<APPaymentViewModel>()), Times.Once);

            _mockPmWebClientWrapper.Verify(x => x.AddAPPaymentAsync(aPPaymentObj), Times.Once);
            _mockPmWebClientWrapper.Verify(x => x.AddAPPaymentAsync(It.IsAny<APPayment>()), Times.Once);

            _mockMapper.Verify(x => x.Map<IList<ResultInfoViewModel>>(resultInfo), Times.Once);
            _mockMapper.Verify(x => x.Map<IList<ResultInfoViewModel>>(It.IsAny<List<ResultInfoViewModel>>()), Times.Once);
            Assert.Same(expectedResult, actual);
        }

        [Fact]
        public async Task AddAPPayment_Returns_Null_When_AddAPPaymentAsync_Throws()
        {
            //Arrange
            const string aPPaymentId = "EX101";
            var aPPaymentvm = new APPaymentViewModel() { ID = aPPaymentId };
            var expectedResult = new Exception();
            var aPPPayment = new APPayment() { ID = aPPaymentId };

            _mockPmWebClientWrapper.Setup(x => x.AddAPPaymentAsync(It.IsAny<APPayment>())).Throws(expectedResult);

            //Act
            var actual = await _testObject.AddAPPaymentAsync(aPPaymentvm);

            Assert.Null(actual);

            _mockLogger.Verify(x => x.Fatal("Failed to add APPayment", expectedResult), Times.Once);
            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAPPayment_Maps_ViewModel_To_DomainModel()
        {
            var aPPaymentViewModel = new APPaymentViewModel();
            var aPPaymentDomainModel = new APPayment();

            _mockMapper.Setup(x => x.Map<APPayment>(aPPaymentViewModel)).Returns(aPPaymentDomainModel);

            await _testObject.UpdateAPPaymentAsync(aPPaymentViewModel);

            _mockMapper.Verify(x => x.Map<APPayment>(aPPaymentViewModel), Times.Once);
            _mockMapper.Verify(x => x.Map<APPayment>(It.IsAny<APPaymentViewModel>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAPPayment_Returns_Null_When_UpdateAPPaymentAsync_Throws()
        {
            //Arrange
            const string aPPaymentId = "EX101";
            var aPPaymentvm = new APPaymentViewModel() { ID = aPPaymentId };
            var expectedResult = new Exception();
            var aPPPayment = new APPayment() { ID = aPPaymentId };

            _mockPmWebClientWrapper.Setup(x => x.UpdateAPPaymentAsync(It.IsAny<APPayment>())).Throws(expectedResult);

            //Act
            var actual = await _testObject.UpdateAPPaymentAsync(aPPaymentvm);

            Assert.Null(actual);

            _mockLogger.Verify(x => x.Fatal("Failed to update APPayment", expectedResult), Times.Once);
            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);
        }

        #endregion
    }
}
