using System;
 using System.Collections.Generic;
using System.Linq;
 using System.Net;
 using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using EA.KeyVault;
using EA.PMWeb.Core.Models;
using EA.PMWeb.Core.Models.ApPayments.svc;
using EA.PMWeb.Core.Models.Companies.svc;
using EA.PMWeb.Core.Models.JournalEntries.svc;
using EA.PMWeb.Models.MiscellaneousInvoices.svc;
using EA.PMWeb.Models.ProgressInvoices.svc;
using Moq;
using Newtonsoft.Json;
using Xunit;

namespace EA.PMWeb.Core.Tests
{
    public class PMWebClientWrapperTests
    {
        private readonly PMWebClientWrapper _testObject;
        private readonly Mock<IHttpClientWrapper> _mockHttpClientWrapper;
        private readonly Mock<IOptionsProvider> _mockOptionsProvider;
        private readonly Mock<ISecretsProvider> _mockSecretsProvider;
        private const string _expectedCompanyID = "WyldStallyns";
        private const string _expectedCostCode = "CostCode";
        private const string _expectedProjectNumber = "123";
        private const string _expectedMiscInvoiceNumber = "123";
        private const string _expectedApprovedStatus="Approved";
        private const string _expectedProgressInvoiceRecordNumber = "123";
        private DateTime _lastUpdateDate = DateTime.Parse("07-04-2019");
        private const string _expectedCommitmentID = "001";
        private const string _aPPaymentId = "ID2227397-3";
        private const string baseUrl = "https://wustldev.pmweb.com";
        private const string _journalEntryId = "123456";

        public PMWebClientWrapperTests()
        {
            _mockHttpClientWrapper = new Mock<IHttpClientWrapper>();
            _mockOptionsProvider = new Mock<IOptionsProvider>();
            _mockSecretsProvider = new Mock<ISecretsProvider>();
            _testObject = new PMWebClientWrapper(_mockHttpClientWrapper.Object,_mockOptionsProvider.Object,_mockSecretsProvider.Object);
            var jsonResult = new StringBuilder(@"[{""CompanyID"": """);
            jsonResult.Append(_expectedCompanyID);
            jsonResult.Append(@"""}]");

            var httpResponseMessage = new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(new PMWebOptions());
            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(httpResponseMessage);
            _mockHttpClientWrapper.Setup(x => x.PostAsync(It.IsAny<string>(),It.IsAny<string>())).ReturnsAsync(httpResponseMessage);
        }
        #region Company

        [Fact]
        public async Task GetCompanyById_Returns_CompanyById()
        {
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/Portfolio/Companies.svc/GetCompanies?CompanyID={_expectedCompanyID}";
            var jsonResult = new StringBuilder(@"[{""CompanyID"": """);
            jsonResult.Append(_expectedCompanyID);
            jsonResult.Append(@"""}]");

            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
            });

            await _testObject.GetCompanyByIdAsync(_expectedCompanyID);

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y => y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
        }

        [Fact]
        public async Task GetCompanyById_Returns_PMWebResponse_From_HttpClient()
        {
            var options = new PMWebOptions()
            {
                PMWebBaseUrl=baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(options);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(options.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var actualResponse = await _testObject.GetCompanyByIdAsync(_expectedCompanyID);

            Assert.Equal(_expectedCompanyID, actualResponse.Company.First().CompanyID);
        }

        [Fact]
        public async Task AddCompanyAsync_Calls_PostAsync_With_Url_And_Content()
        {
            //Arrange
            var company = new Company
            {
                CompanyID = "123"
            };
           
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/Portfolio/Companies.svc/AddCompany";
            var expectedJson = @"""CompanyID"":""123""";

            _mockHttpClientWrapper.Setup(x => x.PostAsync(expectedUrl, expectedJson)).ReturnsAsync(new HttpResponseMessage());
            
            //Act
            await _testObject.AddCompanyAsync(company);

            //Assert
            _mockOptionsProvider.Verify(x=>x.GetConfiguredOptions(),Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x=>x.PostAsync(It.IsAny<string>(),It.IsAny<string>()),Times.Once);
            _mockHttpClientWrapper.Verify(x=>x.PostAsync(expectedUrl, It.Is<string>(y => y.Contains(expectedJson))),Times.Once);
        }

        [Fact]
        public async Task AddCompanyAsync_Returns_Deserialized_Object()
        {
            var httpResponseMessage = new HttpResponseMessage
            {
                Content = new StringContent(@"[{""ObjectType"":""company""}]")
            };
            _mockHttpClientWrapper.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(httpResponseMessage);

            var actual = await _testObject.AddCompanyAsync(new Company());

            Assert.Equal("company", actual[0].ObjectType);
        }

        [Fact]
        public async Task AddCompanyAsync_Throws_Exception_When_HttpStatusCode_Not_200()
        {
            //Arrange
            var response = new HttpResponseMessage() {StatusCode = HttpStatusCode.NotFound};
            _mockHttpClientWrapper.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(response);

            //Act and Assert
            await Assert.ThrowsAsync<HttpRequestException>(() => _testObject.AddCompanyAsync(new Company()));
        }

        [Fact]
        public async Task UpdateCompany_Returns_PMWebResponse_From_HttpClient()
        {
            var resultInfoViewModel = new ResultInfoViewModel
            {
                ObjectType = "thing",
                ReferenceId = "hello",
                StatusCode = "200",
                StatusMessage = "success",
                SystemId = 123
            };
            var resultInfoViewModels = new List<ResultInfoViewModel>
            {
                resultInfoViewModel 
            };
            var myHttpResponse = new HttpResponseMessage
            {
                Content = new StringContent(JsonConvert.SerializeObject(resultInfoViewModels))
            };
           
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/Portfolio/Companies.svc/UpdateCompany";
            _mockHttpClientWrapper.Setup(x => x.PostAsync(expectedUrl, It.IsAny<string>())).ReturnsAsync(myHttpResponse);

            var actualResponse = await _testObject.UpdateCompany(new Company());

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            Assert.Equal(resultInfoViewModel.SystemId, actualResponse?.FirstOrDefault().SystemId);
            Assert.Equal(resultInfoViewModel.ObjectType, actualResponse?.FirstOrDefault().ObjectType);
            Assert.Equal(resultInfoViewModel.ReferenceId, actualResponse?.FirstOrDefault().ReferenceId);
            Assert.Equal(resultInfoViewModel.StatusCode, actualResponse?.FirstOrDefault().StatusCode);
            Assert.Equal(resultInfoViewModel.StatusMessage, actualResponse?.FirstOrDefault().StatusMessage);
        }

        [Fact]
        public async Task AddCompanyAddressesAsync_Calls_PostAsync_With_Url_And_Content()
        {
            //Arrange
            var addresses = new List<Address>
            {
                new Address{
                    Address1 = "Address"
                }
                
            };
           
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/Portfolio/Companies.svc/AddAddresses";
            var expectedJson = @"""Address""";

            _mockHttpClientWrapper.Setup(x => x.PostAsync(expectedUrl, expectedJson)).ReturnsAsync(new HttpResponseMessage());

            //Act

            await _testObject.AddCompanyAddressesAsync(addresses);

            //Assert
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.PostAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.PostAsync(expectedUrl, It.Is<string>(y => y.Contains(expectedJson))), Times.Once);
        }

        #endregion Company

        #region Commitment
        [Fact]
        public async Task GetCommitmentsByLastUpdateDate_Returns_Commitment_Model()
        {
           
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/Commitments.svc/GetCommitments?LastUpdateDate={_lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}";

            var jsonResult = new StringBuilder(@"[{""CommitmentID"": """);
            jsonResult.Append(_expectedMiscInvoiceNumber);
            jsonResult.Append(@"""}]");

            HttpRequestMessage message = new HttpRequestMessage
            {
                 Method=HttpMethod.Get,
                 RequestUri=new Uri(expectedUrl)
            };

            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
                
            });

            await _testObject.GetCommitmentsByLastUpdateDateAsync(_lastUpdateDate);

            _mockSecretsProvider.Verify(x =>x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x =>x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y=> y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
        }
        [Fact]
        public async Task GetCommitmentsByLastUpdateDateAndStatusAsync_Returns_Commitment_Model()
        {
           
            var status = "Approved";
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/Commitments.svc/GetCommitments?LastUpdateDate={_lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}&Status={status}";

            var jsonResult = new StringBuilder(@"[{""CommitmentID"": """);
            jsonResult.Append(_expectedCommitmentID);
            jsonResult.Append(@"""}]");

            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
            });

            await _testObject.GetCommitmentsByLastUpdateDateAndStatusAsync(_lastUpdateDate,status);

            _mockSecretsProvider.Verify(x =>x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x =>x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y=> y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
        }

        #endregion Commitment

        #region Change Orders
        [Fact]
        public async Task GetCommitmentCOsByLastUpdateDate_Returns_Commitment_Model()
        {
           
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/CommitmentCO.svc/GetCommitmentCOs?LastUpdateDate={_lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}";

            var jsonResult = new StringBuilder(@"[{""CommitmentID"": """);
            jsonResult.Append(_expectedCommitmentID);
            jsonResult.Append(@"""}]");

            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
            });

            await _testObject.GetCommitmentCOsByLastUpdateDateAsync(_lastUpdateDate);

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y => y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
        }
        [Fact]
        public async Task GetCommitmentCOsByLastUpdateDateAndStatus_Returns_Commitment_Model()
        {
           
            var status = "Approved";
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/CommitmentCO.svc/GetCommitmentCOs?LastUpdateDate={_lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}&Status={status}";

            var jsonResult = new StringBuilder(@"[{""CommitmentID"": """);
            jsonResult.Append(_expectedCommitmentID);
            jsonResult.Append(@"""}]");

            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
            });

            await _testObject.GetCommitmentCOsByLastUpdateDateAndStatusAsync(_lastUpdateDate,status);

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y => y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
        }

        #endregion Change Orders

        #region Cost Codes
        [Fact]
        public async Task GetCostCodeFullInfo_Returns_CostCode_Model()
        {
            var _costCode = "1";
            var _projectNumber = "1";
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/CostCode.svc/GetCostCodeFullInfo/{_projectNumber}/{_costCode}";

            var jsonResult = new StringBuilder(@"{""CostCode"": """);
            jsonResult.Append(_expectedCostCode);
            jsonResult.Append(@"""}");

            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
            });

            await _testObject.GetCostCodeDetailFullInfoAsync(_projectNumber,_costCode);

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y => y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
        }
        [Fact]
        public async Task GetCostByProjectNumber_Returns_CostCodeInfo_Model()
        {
            var _projectNumber = "1";
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/CostCode.svc/GetCostCodeByProjectNumber/{_projectNumber}";

            var jsonResult = new StringBuilder(@"{""ProjectNumber"": ""123");
            jsonResult.Append(_expectedProjectNumber);
            jsonResult.Append(@"""}");

            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
            });

            await _testObject.GetCostCodeByProjectNumberAsync(_projectNumber);

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y => y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
        }

        #endregion Cost Codes

        #region MiscInvoice
        [Fact]
        public async Task GetMiscellaneousInvoicesByLastUpdateDateAndStatus_Returns_List_Of_MiscellanousInvoice_Model()
        {
            var status = "Approved";
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/MiscellaneousInvoices.svc/GetMiscInvoices?LastUpdateDate={_lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}&Status={status}";

            var jsonResult = new StringBuilder(@"[{""MiscInvoiceNumber"": """);
            jsonResult.Append(_expectedMiscInvoiceNumber);
            jsonResult.Append(@"""}]");

            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
            });

            var result=await _testObject.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(_lastUpdateDate, _expectedApprovedStatus);

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y => y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
            Assert.Equal(result[0].MiscInvoiceNumber, _expectedMiscInvoiceNumber);
        }
        [Fact]
        public async Task GetMiscInvoicesByUpdateDateAndStatusAsync_Returns_MiscellaneousInvoice_Model()
        {
            var status = "Approved";
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/MiscellaneousInvoices.svc/GetMiscInvoices?LastUpdateDate={_lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}&Status={status}";

            var jsonResult = new StringBuilder(@"[{""MiscInvoiceNumber"": ""123");
            jsonResult.Append(_expectedMiscInvoiceNumber);
            jsonResult.Append(@"""}]");

            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
            });

            var result = await _testObject.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(_lastUpdateDate, _expectedApprovedStatus);

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y => y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);

            Assert.True(result.GetType() == typeof(List<MiscellaneousInvoice>));
        }

        #endregion MiscInvoice

        #region ProgressInvoice
        [Fact]
        public async Task GetProgressInvoicesByLastUpdateDateAndStatus_Returns_List_Of_ProgressInvoice_Model()
        {
            var status = "Approved";
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/ProgressInvoices.svc/GetProgressInvoices?LastUpdateDate={_lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}&Status={status}";

            var jsonResult = new StringBuilder(@"[{""RecordNumber"": """);
            jsonResult.Append(_expectedProgressInvoiceRecordNumber);
            jsonResult.Append(@"""}]");

            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
            });

            var result=await _testObject.GetProgressInvoicesByLastUpdateDateAndStatusAsync(_lastUpdateDate, _expectedApprovedStatus);

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y => y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
            Assert.Equal(result[0].RecordNumber, _expectedMiscInvoiceNumber);
        }
        [Fact]
        public async Task GetProgressInvoicesByUpdateDateAndStatusAsync_Returns_ProgressInvoice_Model()
        {
            var status = "Approved";
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/ProgressInvoices.svc/GetProgressInvoices?LastUpdateDate={_lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}&Status={status}";

            var jsonResult = new StringBuilder(@"[{""RecordNumber"": ""123");
            jsonResult.Append(_expectedProgressInvoiceRecordNumber);
            jsonResult.Append(@"""}]");

            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
            });

            var result = await _testObject.GetProgressInvoicesByLastUpdateDateAndStatusAsync(_lastUpdateDate, _expectedApprovedStatus);

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y => y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);

            Assert.True(result.GetType() == typeof(List<ProgressInvoice>));
        }

        #endregion ProgressInvoice

        #region APPayment

        [Fact]
        public async Task GetAPPaymentByIdAsync_Returns_aPPatmentId()
        {
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/APPayments.svc/GetAPPayments?ID={_aPPaymentId}";
            var jsonResult = new StringBuilder(@"[{""CompanyID"": """);
            jsonResult.Append(_aPPaymentId);
            jsonResult.Append(@"""}]");

            _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(jsonResult.ToString())
            });

            await _testObject.GetAPPaymentByIdAsync(_aPPaymentId);

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y => y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
        }

        [Fact]
        public async Task AddAPPaymentAsync_Calls_PostAsync_With_Url_And_Content()
        {
            //Arrange
            var aPPayment = new APPayment
            {
                ID = "123"
            };
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/APPayments.svc/AddAPPayments";
            var expectedJson = @"""ID"":""123""";

            _mockHttpClientWrapper.Setup(x => x.PostAsync(expectedUrl, expectedJson)).ReturnsAsync(new HttpResponseMessage());

            //Act
            await _testObject.AddAPPaymentAsync(aPPayment);

            //Assert
            _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.PostAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.PostAsync(expectedUrl, It.Is<string>(y => y.Contains(expectedJson))), Times.Once);
        }

        [Fact]
        public async Task UpdateAPPayment_Returns_PMWebResponse_From_HttpClient()
        {
            var resultInfoViewModel = new ResultInfoViewModel
            {
                ObjectType = "thing",
                ReferenceId = "hello",
                StatusCode = "200",
                StatusMessage = "success",
                SystemId = 123
            };
            var resultInfoViewModels = new List<ResultInfoViewModel>
            {
                resultInfoViewModel
            };
            var myHttpResponse = new HttpResponseMessage
            {
                Content = new StringContent(JsonConvert.SerializeObject(resultInfoViewModels))
            };
            var pmWebOptions = new PMWebOptions
            {
                PMWebBaseUrl = baseUrl
            };
            _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
            var expectedUrl = $"{baseUrl}/CostManagement/APPayments.svc/UpdateAPPayments";
            _mockHttpClientWrapper.Setup(x => x.PostAsync(expectedUrl, It.IsAny<string>())).ReturnsAsync(myHttpResponse);

            var actualResponse = await _testObject.UpdateAPPaymentAsync(new APPayment());

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            Assert.Equal(resultInfoViewModel.SystemId, actualResponse?.FirstOrDefault().SystemId);
            Assert.Equal(resultInfoViewModel.ObjectType, actualResponse?.FirstOrDefault().ObjectType);
            Assert.Equal(resultInfoViewModel.ReferenceId, actualResponse?.FirstOrDefault().ReferenceId);
            Assert.Equal(resultInfoViewModel.StatusCode, actualResponse?.FirstOrDefault().StatusCode);
            Assert.Equal(resultInfoViewModel.StatusMessage, actualResponse?.FirstOrDefault().StatusMessage);
        }

        #endregion

        //#region Journal Entry

        //[Fact]
        //public async Task GetJournalEntryByAsync_Returns_journalEntryId()
        //{
        //    var pmWebOptions = new PMWebOptions
        //    {
        //        PMWebBaseUrl = baseUrl
        //    };
        //    _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
        //    _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
        //    var expectedUrl = $"{baseUrl}/CostManagement/JournalEntries.svc/GetJournalEntries?ID={_journalEntryId}";
        //    var jsonResult = new StringBuilder(@"[{""CompanyID"": """); // need to change CompanyID 
        //    jsonResult.Append(_journalEntryId);
        //    jsonResult.Append(@"""}]");

        //    _mockHttpClientWrapper.Setup(x => x.GetAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
        //    {
        //        Content = new StringContent(jsonResult.ToString())
        //    });

        //    await _testObject.GetJournalEntryByIdAsync(_journalEntryId);

        //    _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
        //    _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
        //    _mockHttpClientWrapper.Verify(x => x.GetAsync(It.Is<HttpRequestMessage>(y => y.Method == HttpMethod.Get && y.RequestUri == new Uri(expectedUrl))), Times.Once);
        //    _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
        //}

        //[Fact]
        //public async Task AddJournalEntriesAsync_Calls_PostAsync_With_Url_And_Content()
        //{
        //    //Arrange
        //    var journal = new JournalEntry
        //    {
        //        SystemId = Convert.ToInt32("123456")
        //    };
        //    var pmWebOptions = new PMWebOptions
        //    {
        //        PMWebBaseUrl = baseUrl
        //    };
        //    _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
        //    _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
        //    var expectedUrl = $"{baseUrl}/CostManagement/JournalEntries.svc/AddJournalEntries";
        //    var expectedJson = @"""SystemId"":""123456""";

        //    _mockHttpClientWrapper.Setup(x => x.PostAsync(expectedUrl, expectedJson)).ReturnsAsync(new HttpResponseMessage());

        //    //Act
        //    await _testObject.AddJournalEntriesAsync(journal);

        //    //Assert
        //    _mockOptionsProvider.Verify(x => x.GetConfiguredOptions(), Times.Once);
        //    _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
        //    _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
        //    _mockHttpClientWrapper.Verify(x => x.PostAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        //    _mockHttpClientWrapper.Verify(x => x.PostAsync(expectedUrl, It.Is<string>(y => y.Contains(expectedJson))), Times.Once);
        //}

        //[Fact]
        //public async Task UpdateJournalEntriesAsync_Returns_PMWebResponse_From_HttpClient()
        //{
        //    var resultInfoViewModel = new ResultInfoViewModel
        //    {
        //        ObjectType = "thing",
        //        ReferenceId = "hello",
        //        StatusCode = "200",
        //        StatusMessage = "success",
        //        SystemId = 123
        //    };
        //    var resultInfoViewModels = new List<ResultInfoViewModel>
        //    {
        //        resultInfoViewModel
        //    };
        //    var myHttpResponse = new HttpResponseMessage
        //    {
        //        Content = new StringContent(JsonConvert.SerializeObject(resultInfoViewModels))
        //    };
        //    var pmWebOptions = new PMWebOptions
        //    {
        //        PMWebBaseUrl = baseUrl
        //    };
        //    _mockOptionsProvider.Setup(x => x.GetConfiguredOptions()).Returns(pmWebOptions);
        //    _mockSecretsProvider.Setup(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl)).ReturnsAsync(baseUrl);
        //    var expectedUrl = $"{baseUrl}/CostManagement/JournalEntries.svc/UpdateJournalEntries";
        //    _mockHttpClientWrapper.Setup(x => x.PostAsync(expectedUrl, It.IsAny<string>())).ReturnsAsync(myHttpResponse);

        //    var actualResponse = await _testObject.UpdateJournalEntriesAsync(new JournalEntry());

        //    _mockSecretsProvider.Verify(x => x.GetSecretAsync(pmWebOptions.PMWebBaseUrl), Times.Once);
        //    _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
        //    Assert.Equal(resultInfoViewModel.SystemId, actualResponse?.FirstOrDefault().SystemId);
        //    Assert.Equal(resultInfoViewModel.ObjectType, actualResponse?.FirstOrDefault().ObjectType);
        //    Assert.Equal(resultInfoViewModel.ReferenceId, actualResponse?.FirstOrDefault().ReferenceId);
        //    Assert.Equal(resultInfoViewModel.StatusCode, actualResponse?.FirstOrDefault().StatusCode);
        //    Assert.Equal(resultInfoViewModel.StatusMessage, actualResponse?.FirstOrDefault().StatusMessage);
        //}

        //#endregion

    }
}
