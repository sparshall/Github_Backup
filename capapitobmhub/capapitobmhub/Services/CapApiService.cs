using capapitobmhub.Options;
using IdentityModel.Client;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Collections.Specialized;

namespace capapitobmhub.Services
{
    
    #region AcademicPeriodModels

    public class IntKeyAcademicPeriodResult
    {
        public DateTime Date { get; set; }
        public bool Error { get; set; }
        public string Message { get; set; }
        public int RowCount { get; set; }
        public List<IntKeyAcademicPeriod> Results { get; set; }
    }

    public class IntKeyAcademicPeriod
    {
        public int Id { get; set; }
        public string IntegrationKeyId { get; set; }
        public string AcademicPeriodId { get; set; }
        public DateOnly Start_Date { get; set; }
        public DateOnly End_Date { get; set; }
        public string Created_by { get; set; }
        public DateTimeOffset? Created_on { get; set; }
        public string Updated_by { get; set; }
        public DateTimeOffset? Updated_on { get; set; }
    }

    #endregion AcademicPeriodModels
    
    #region AcademicPeriodAttributeModels

    public class IntegrationKeyResult
    {
        public DateTime Date { get; set; }
        public bool Error { get; set; }
        public string Message { get; set; }
        public int RowCount { get; set; }
        public List<IntegrationKey> Results { get; set; }
    }

    public class IntegrationKey
    {
        public string IntegrationKeyId { get; set; }
        public string Description { get; set; }
        public string Created_by { get; set; }
        public DateTimeOffset? Created_on { get; set; }
        public string Updated_by { get; set; }
        public DateTimeOffset? Updated_on { get; set; }
    }
    
    #endregion SemesterAttributeModels

    public interface ICAPApiService
    {
        Task<IntKeyAcademicPeriodResult> GetIntKeyAcademicPeriods(string correlationId, string attributelist = null, string date = null);
        Task<IntegrationKeyResult> GetIntegrationKeys(string correlationId);
    }

    public class CAPApiService : ICAPApiService
    {

        private readonly HttpClient? _client;
        private readonly IConfiguration? _configuration;
        private string url = "";
        private string Authority = "";
        private string ClientID = "";
        private string ClientSecret = "";
        private ILogger<CAPApiService> _logger;
        private readonly DRATaskOptions? _dRATaskOptions;
        
        public CAPApiService(IConfiguration configuration,
                             ILogger<CAPApiService> logger,
                             IOptions<DRATaskOptions> draTaskOptions)
        {
            _client = new HttpClient();
            _configuration = configuration;
            url = _configuration["CAPApiURL"];
            Authority = _configuration["Authorization:AuthURL"];
            ClientID = _configuration["Authorization:ClientID"];
            ClientSecret = _configuration["Authorization:ClientSecret"];
            _logger = logger;
            _dRATaskOptions = draTaskOptions.Value;
        }

        public async Task<IntKeyAcademicPeriodResult> GetIntKeyAcademicPeriods(string correlationId, string attributelist = null, string date = null)
        {
            try
            {
                await GetAccessToken(correlationId, "IntKeyAcademicPeriod");
                string uri = url + "/IntKeyAcademicPeriod";
                if ((attributelist != null) || (date != null)) { uri = await SetupQueryString(uri, attributelist, date); }
                var temp = await _client.GetStringAsync(uri);
                IntKeyAcademicPeriodResult periodResult = JsonConvert.DeserializeObject<IntKeyAcademicPeriodResult>(temp.ToString());
                _logger.LogInformation($"{_dRATaskOptions?.TaskID}, IntKeyAcademicPeriod {uri} {correlationId}");
                return periodResult;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_dRATaskOptions.TaskID}, {correlationId}, {ex.Message}");
                throw;
            }
        }

        public async Task<IntegrationKeyResult> GetIntegrationKeys(string correlationId)
        {
            try
            {
                await GetAccessToken(correlationId, "IntegrationKey");
                string uri = url + "/IntegrationKey";
                var temp = await _client.GetStringAsync(uri);
                IntegrationKeyResult keyResult = JsonConvert.DeserializeObject<IntegrationKeyResult>(temp.ToString());
                _logger.LogInformation($"{_dRATaskOptions?.TaskID}, IntegrationKeys {uri} {correlationId}");
                return keyResult;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_dRATaskOptions.TaskID}, {correlationId}, {ex.Message}");
                throw;
            }
        }
        
        private async Task<string> SetupQueryString(string uri, string attributelist, string date)
        {
            NameValueCollection queryString = System.Web.HttpUtility.ParseQueryString(string.Empty);
            if (attributelist != null) queryString.Add("attributelist", attributelist);
            if (date != null) queryString.Add("date", date);
            return uri + "?" + queryString.ToString() ?? uri;
        }
        
        private async Task<bool> GetAccessToken(string correlationId, string MethodName)
        {
            _logger.LogInformation($"{_dRATaskOptions?.TaskID}, {correlationId}, {MethodName} Access Token Request");
            var response = await _client.RequestClientCredentialsTokenAsync(new ClientCredentialsTokenRequest
            {
                Address = Authority,
                ClientId = ClientID,
                ClientSecret = ClientSecret
            });
            _client.SetBearerToken(response.AccessToken);
            return true;
        }
    }
}