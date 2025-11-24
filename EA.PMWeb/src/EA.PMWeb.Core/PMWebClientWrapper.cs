using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using EA.KeyVault;
using EA.PMWeb.Core.Models.ApPayments.svc;
using EA.PMWeb.Core.Models.Commitments.svc;
using EA.PMWeb.Core.Models.Companies.svc;
using EA.PMWeb.Core.Models.CostCode.svc;
using EA.PMWeb.Core.Models.JournalEntries.svc;
using EA.PMWeb.Core.Models.Location.svc;
using EA.PMWeb.Core.ViewModels;
using EA.PMWeb.Models.MiscellaneousInvoices.svc;
using EA.PMWeb.Models.ProgressInvoices.svc;
using Newtonsoft.Json;

namespace EA.PMWeb.Core
{
    public interface IPMWebClientWrapper
    {
        Task<PMWebCompanyResponse> GetCompanyByIdAsync(string companyId);

        Task<IList<ResultInfoViewModel>> AddCompanyAsync(Company company);

        Task<IList<ResultInfoViewModel>> UpdateCompany(Company companyDomainModel);

        Task<IList<CommitmentInfo>> GetCommitmentsByLastUpdateDateAsync(DateTime lastUpdateDate);

        Task<IList<CommitmentCOInfo>> GetCommitmentCOsByLastUpdateDateAsync(DateTime lastUpdateDate);

        Task<IList<CommitmentInfo>> GetCommitmentsByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status);

        Task<IList<CommitmentCOInfo>> GetCommitmentCOsByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status);

        Task<CostCodeDetailFullInfo> GetCostCodeDetailFullInfoAsync(string projectNumber, string costCode);

        Task<CostCodeInfo> GetCostCodeByProjectNumberAsync(string projectNumber);

        Task<IList<ResultInfoViewModel>> AddCompanyAddressesAsync(List<Address> address);

        Task<IList<MiscellaneousInvoice>> GetMiscellaneousInvoicesByLastUpdateDateAsync(DateTime lastUpdateDate);

        Task<IList<MiscellaneousInvoice>> GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(DateTime dateFrom, string status);

        Task<MiscellaneousInvoice> GetMiscellaneousByIdAsync(int miscId);

        Task<IList<ProgressInvoice>> GetProgressInvoicesByLastUpdateDateAsync(DateTime lastUpdateDate);

        Task<IList<ProgressInvoice>> GetProgressInvoicesByLastUpdateDateAndStatusAsync(DateTime dateFrom, string status);

        Task<ProgressInvoice> GetProgressInvoiceByIdAsync(int progressInvoiceId);

        Task<PMWebAPPaymentResponse> GetAPPaymentByIdAsync(string aPPaymentId, string referenceId = null);

        Task<IList<ResultInfoViewModel>> AddAPPaymentAsync(APPayment aPPayment);

        Task<IList<ResultInfoViewModel>> UpdateAPPaymentAsync(APPayment aPPayment);

        Task<PMWebJournalEntryResponse> GetJournalEntryByIdAsync(string journalLineWid);

        Task<IList<ResultInfoViewModel>> AddJournalEntriesAsync(JournalEntry journal);

        Task<IList<ResultInfoViewModel>> UpdateJournalEntriesAsync(JournalEntry journal);

        Task<PMWebBuildingResponse> GetBuildingsAsync(string BuildingId);

        Task<IList<ResultInfoViewModel>> AddBuildingsAsync(BuildingInfo building);

        Task<IList<ResultInfoViewModel>> UpdateBuildingsAsync(BuildingInfo building);

        Task<PMWebFloorResponse> GetFloorsAsync(string floorId);

        Task<IList<ResultInfoViewModel>> AddFloorsAsync(FloorInfo floor);

        Task<IList<ResultInfoViewModel>> UpdateFloorsAsync(FloorInfo floor);

        Task<bool> CheckAPPaymentServiceAlive();

        Task<bool> CheckJournalEntriesServiceAlive();

        Task<bool> CheckBuildingServiceAlive();

        Task<bool> CheckFloorServiceAlive();
    }

    public class PMWebClientWrapper : IPMWebClientWrapper
    {
        private readonly IHttpClientWrapper _httpClientWrapper;
        private readonly IOptionsProvider _optionsProvider;
        private readonly ISecretsProvider _secretsProvider;

        public PMWebClientWrapper(IHttpClientWrapper httpClientWrapper, IOptionsProvider optionsProvider,
            ISecretsProvider secretsProvider)
        {
            _httpClientWrapper = httpClientWrapper;
            _optionsProvider = optionsProvider;
            _secretsProvider = secretsProvider;
        }

        #region Company

        public async Task<PMWebCompanyResponse> GetCompanyByIdAsync(string companyId)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/Portfolio/Companies.svc/GetCompanies?CompanyID={companyId}";

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            var companyByIdAsync = JsonConvert.DeserializeObject<List<Company>>(readAsStringAsync);

            return new PMWebCompanyResponse
            {
                Company = companyByIdAsync
            };
        }

        public async Task<IList<ResultInfoViewModel>> AddCompanyAsync(Company company)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/Portfolio/Companies.svc/AddCompany";
            var response = await _httpClientWrapper.PostAsync(url, JsonConvert.SerializeObject(company));
            response.EnsureSuccessStatusCode();
            return JsonConvert.DeserializeObject<IList<ResultInfoViewModel>>(await response.Content.ReadAsStringAsync());
        }

        public async Task<IList<ResultInfoViewModel>> UpdateCompany(Company companyDomainModel)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/Portfolio/Companies.svc/UpdateCompany";
            JsonSerializerSettings microsoftDateFormatSettings = new JsonSerializerSettings
            {
                DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
            };
#if DEBUG
            var serializedObject = JsonConvert.SerializeObject(companyDomainModel, microsoftDateFormatSettings);
#endif
            var pmWebResponse = await _httpClientWrapper.PostAsync(url, JsonConvert.SerializeObject(companyDomainModel, microsoftDateFormatSettings));
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ResultInfoViewModel>>(readAsStringAsync);
        }

        public async Task<IList<ResultInfoViewModel>> AddCompanyAddressesAsync(List<Address> addresses)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/Portfolio/Companies.svc/AddAddresses";
            var pmWebResponse = await _httpClientWrapper.PostAsync(url, JsonConvert.SerializeObject(addresses));
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ResultInfoViewModel>>(readAsStringAsync);
        }

        #endregion Company

        #region Commitment

        public async Task<IList<CommitmentInfo>> GetCommitmentsByLastUpdateDateAsync(DateTime lastUpdateDate)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/Commitments.svc/GetCommitments?LastUpdateDate={lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}";

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            var commitmentsByDate = JsonConvert.DeserializeObject<IList<CommitmentInfo>>(readAsStringAsync);

            return commitmentsByDate;
        }

        public async Task<IList<CommitmentInfo>> GetCommitmentsByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/Commitments.svc/GetCommitments?LastUpdateDate={lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}&Status={status}";

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            var commitmentsByDateAndStatus = JsonConvert.DeserializeObject<IList<CommitmentInfo>>(readAsStringAsync);

            return commitmentsByDateAndStatus;

        }

        #endregion Commitment

        #region Change Orders

        public async Task<IList<CommitmentCOInfo>> GetCommitmentCOsByLastUpdateDateAsync(DateTime lastUpdateDate)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/CommitmentCO.svc/GetCommitmentCOs?LastUpdateDate={lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}";

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            var commitmentCOsByDate = JsonConvert.DeserializeObject<IList<CommitmentCOInfo>>(readAsStringAsync);

            return commitmentCOsByDate;
        }

        public async Task<IList<CommitmentCOInfo>> GetCommitmentCOsByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/CommitmentCO.svc/GetCommitmentCOs?LastUpdateDate={lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}&Status={status}";

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            var commitmentCOsByDate = JsonConvert.DeserializeObject<IList<CommitmentCOInfo>>(readAsStringAsync);

            return commitmentCOsByDate;

        }

        #endregion Change Orders

        #region Cost Codes

        public async Task<CostCodeDetailFullInfo> GetCostCodeDetailFullInfoAsync(string projectNumber, string costCode)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/CostCode.svc/GetCostCodeFullInfo/{projectNumber}/{costCode}";

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            var costCodeInfo = JsonConvert.DeserializeObject<CostCodeDetailFullInfo>(readAsStringAsync);

            return costCodeInfo;
        }

        public async Task<CostCodeInfo> GetCostCodeByProjectNumberAsync(string projectNumber)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/CostCode.svc/GetCostCodeByProjectNumber/{projectNumber}";

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();

            var costCodeInfo = JsonConvert.DeserializeObject<CostCodeInfo>(readAsStringAsync);

            return costCodeInfo;

        }

        #endregion Cost Codes

        #region MiscellaneousInvoices

        public async Task<IList<MiscellaneousInvoice>> GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status = "Approved")
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/MiscellaneousInvoices.svc/GetMiscInvoices?LastUpdateDate={lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}&Status={status}";
            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            var jsonSerializerSettings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.All
            };
            var results = JsonConvert.DeserializeObject<List<MiscellaneousInvoice>>(readAsStringAsync, jsonSerializerSettings);

            return results;


        }

        public async Task<IList<MiscellaneousInvoice>> GetMiscellaneousInvoicesByLastUpdateDateAsync(DateTime lastUpdateDate)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/MiscellaneousInvoices.svc/GetMiscInvoices?LastUpdateDate={lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}";
            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();

            var results = JsonConvert.DeserializeObject<IList<MiscellaneousInvoice>>(readAsStringAsync);

            return results;


        }

        public async Task<MiscellaneousInvoice> GetMiscellaneousByIdAsync(int miscId)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/MiscellaneousInvoices.svc/GetMiscInvoiceById/{miscId.ToString()}";
            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();

            var results = JsonConvert.DeserializeObject<MiscellaneousInvoice>(readAsStringAsync);

            return results;


        }

        #endregion MiscellaneousInvoices

        #region ProgressInvoices

        public async Task<IList<ProgressInvoice>> GetProgressInvoicesByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status = "Approved")
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/ProgressInvoices.svc/GetProgressInvoices?LastUpdateDate={lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}&Status={status}";
            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url),
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();

            var results = JsonConvert.DeserializeObject<List<ProgressInvoice>>(readAsStringAsync);

            return results;


        }

        public async Task<IList<ProgressInvoice>> GetProgressInvoicesByLastUpdateDateAsync(DateTime lastUpdateDate)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/ProgressInvoices.svc/GetProgressInvoices?LastUpdateDate={lastUpdateDate.ToString("yyyy-MM-dd HH:mm:ss")}";
            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();

            var results = JsonConvert.DeserializeObject<List<ProgressInvoice>>(readAsStringAsync);

            return results;


        }

        public async Task<ProgressInvoice> GetProgressInvoiceByIdAsync(int progressInvoiceId)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/ProgressInvoices.svc/GetProgressInvoiceById/{progressInvoiceId.ToString()}";
            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();

            var results = JsonConvert.DeserializeObject<ProgressInvoice>(readAsStringAsync);

            return results;


        }

        #endregion ProgressInvoices

        #region Payment

        public async Task<PMWebAPPaymentResponse> GetAPPaymentByIdAsync(string aPPaymentId, string referenceId = null)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/APPayments.svc/GetAPPayments?ID={aPPaymentId}";
            if (!string.IsNullOrEmpty(referenceId))
            {
                url += $"&Reference={referenceId}";
            }

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            var paymentList = JsonConvert.DeserializeObject<List<APPayment>>(readAsStringAsync);

            return new PMWebAPPaymentResponse
            {
                APPayments = paymentList
            };
        }

        public async Task<IList<ResultInfoViewModel>> AddAPPaymentAsync(APPayment aPPayment)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/APPayments.svc/AddAPPayments";
            JsonSerializerSettings microsoftDateFormatSettings = new JsonSerializerSettings
            {
                DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
            };
            List<APPayment> aPPaymentList = new List<APPayment>();
            aPPaymentList.Add(aPPayment);
            var response = await _httpClientWrapper.PostAsync(url, JsonConvert.SerializeObject(aPPaymentList, microsoftDateFormatSettings));
            response.EnsureSuccessStatusCode();
            return JsonConvert.DeserializeObject<IList<ResultInfoViewModel>>(await response.Content.ReadAsStringAsync());
        }

        public async Task<IList<ResultInfoViewModel>> UpdateAPPaymentAsync(APPayment aPPayment)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/APPayments.svc/UpdateAPPayments";
            JsonSerializerSettings microsoftDateFormatSettings = new JsonSerializerSettings
            {
                DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
            };
            List<APPayment> aPPaymentList = new List<APPayment>();
            aPPaymentList.Add(aPPayment);
            var pmWebResponse = await _httpClientWrapper.PostAsync(url, JsonConvert.SerializeObject(aPPaymentList, microsoftDateFormatSettings));
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ResultInfoViewModel>>(readAsStringAsync);
        }

        public async Task<bool> CheckAPPaymentServiceAlive()
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/APPayments.svc";
            var myRequest = (HttpWebRequest)WebRequest.Create(url);
            var response = (HttpWebResponse)myRequest.GetResponse();

            if (response.StatusCode == HttpStatusCode.OK)
                return true;
            else
                return false;
        }

        #endregion

        #region JournalEntry

        public async Task<PMWebJournalEntryResponse> GetJournalEntryByIdAsync(string journalLineWid)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/JournalEntries.svc/GetJournalEntries?RecordNumber={journalLineWid}";

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            var journalEntryIds = JsonConvert.DeserializeObject<List<JournalEntry>>(readAsStringAsync);

            return new PMWebJournalEntryResponse
            {
                JournalEntries = journalEntryIds
            };
        }

        public async Task<IList<ResultInfoViewModel>> AddJournalEntriesAsync(JournalEntry journal)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/JournalEntries.svc/AddJournalEntries";
            JsonSerializerSettings microsoftDateFormatSettings = new JsonSerializerSettings
            {
                DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
            };
            List<JournalEntry> journalEntryList = new List<JournalEntry>();
            journalEntryList.Add(journal);
            var response = await _httpClientWrapper.PostAsync(url, JsonConvert.SerializeObject(journalEntryList, microsoftDateFormatSettings));
            response.EnsureSuccessStatusCode();
            return JsonConvert.DeserializeObject<IList<ResultInfoViewModel>>(await response.Content.ReadAsStringAsync());
        }

        public async Task<IList<ResultInfoViewModel>> UpdateJournalEntriesAsync(JournalEntry journal)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/JournalEntries.svc/UpdateJournalEntries";
            JsonSerializerSettings microsoftDateFormatSettings = new JsonSerializerSettings
            {
                DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
            };
            List<JournalEntry> journalEntryList = new List<JournalEntry>();
            journalEntryList.Add(journal);
            var pmWebResponse = await _httpClientWrapper.PostAsync(url, JsonConvert.SerializeObject(journalEntryList, microsoftDateFormatSettings));
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ResultInfoViewModel>>(readAsStringAsync);
        }

        #endregion

        public async Task<bool> CheckJournalEntriesServiceAlive()
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/CostManagement/JournalEntries.svc";
            var myRequest = (HttpWebRequest)WebRequest.Create(url);
            var response = (HttpWebResponse)myRequest.GetResponse();

            if (response.StatusCode == HttpStatusCode.OK)
                return true;
            else
                return false;
        }

        #region Building 

        public async Task<PMWebBuildingResponse> GetBuildingsAsync(string BuildingId)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/Assets/Buildings.svc/GetBuildings?Code={BuildingId}";

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            var buildingIds = JsonConvert.DeserializeObject<List<BuildingInfo>>(readAsStringAsync);

            return new PMWebBuildingResponse
            {
                BuildingInfos = buildingIds
            };
        }

        public async Task<IList<ResultInfoViewModel>> AddBuildingsAsync(BuildingInfo building)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/Assets/Buildings.svc/AddBuildings";
            JsonSerializerSettings microsoftDateFormatSettings = new JsonSerializerSettings
            {
                DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
            };
            List<BuildingInfo> buildingList = new List<BuildingInfo>();
            buildingList.Add(building);
            var response = await _httpClientWrapper.PostAsync(url, JsonConvert.SerializeObject(buildingList, microsoftDateFormatSettings));
            response.EnsureSuccessStatusCode();
            return JsonConvert.DeserializeObject<IList<ResultInfoViewModel>>(await response.Content.ReadAsStringAsync());
        }

        public async Task<IList<ResultInfoViewModel>> UpdateBuildingsAsync(BuildingInfo building)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/Assets/Buildings.svc/UpdateBuildings";
            JsonSerializerSettings microsoftDateFormatSettings = new JsonSerializerSettings
            {
                DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
            };
            List<BuildingInfo> buildingList = new List<BuildingInfo>();
            buildingList.Add(building);
            var pmWebResponse = await _httpClientWrapper.PostAsync(url, JsonConvert.SerializeObject(buildingList, microsoftDateFormatSettings));
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ResultInfoViewModel>>(readAsStringAsync);
        }

        public async Task<bool> CheckBuildingServiceAlive()
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/Assets/Buildings.svc";
            var myRequest = (HttpWebRequest)WebRequest.Create(url);
            var response = (HttpWebResponse)myRequest.GetResponse();

            if (response.StatusCode == HttpStatusCode.OK)
                return true;
            else
                return false;
        }

        #endregion

        #region Floor

        public async Task<PMWebFloorResponse> GetFloorsAsync(string floorId)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/Assets/Floors.svc/GetFloors?FloorID={floorId}";

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(url)
            };
            var pmWebResponse = await _httpClientWrapper.GetAsync(httpRequestMessage);
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            var FloorIds = JsonConvert.DeserializeObject<List<FloorInfo>>(readAsStringAsync);

            return new PMWebFloorResponse
            {
                FloorInfos = FloorIds
            };
        }

        public async Task<IList<ResultInfoViewModel>> AddFloorsAsync(FloorInfo floor)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/Assets/Floors.svc/AddFloors";
            JsonSerializerSettings microsoftDateFormatSettings = new JsonSerializerSettings
            {
                DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
            };
            List<FloorInfo> floorlist = new List<FloorInfo>();
            floorlist.Add(floor);
            var response = await _httpClientWrapper.PostAsync(url, JsonConvert.SerializeObject(floorlist, microsoftDateFormatSettings));
            response.EnsureSuccessStatusCode();
            return JsonConvert.DeserializeObject<IList<ResultInfoViewModel>>(await response.Content.ReadAsStringAsync());
        }

        public async Task<IList<ResultInfoViewModel>> UpdateFloorsAsync(FloorInfo floor)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/Assets/Floors.svc/UpdateFloors";
            JsonSerializerSettings microsoftDateFormatSettings = new JsonSerializerSettings
            {
                DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
            };
            List<FloorInfo> floorlist = new List<FloorInfo>();
            floorlist.Add(floor);
            var pmWebResponse = await _httpClientWrapper.PostAsync(url, JsonConvert.SerializeObject(floorlist, microsoftDateFormatSettings));
            var readAsStringAsync = await pmWebResponse.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ResultInfoViewModel>>(readAsStringAsync);
        }

        public async Task<bool> CheckFloorServiceAlive()
        {
            var options = _optionsProvider.GetConfiguredOptions();
            var baseUrl = await _secretsProvider.GetSecretAsync(options.PMWebBaseUrl);
            var url = $"{baseUrl}/Assets/Floors.svc";
            var myRequest = (HttpWebRequest)WebRequest.Create(url);
            var response = (HttpWebResponse)myRequest.GetResponse();

            if (response.StatusCode == HttpStatusCode.OK)
                return true;
            else
                return false;
        }

        #endregion
    }
}
