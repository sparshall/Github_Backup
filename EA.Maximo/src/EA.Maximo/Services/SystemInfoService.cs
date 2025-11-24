using System.Threading.Tasks;
using EA.Maximo.Factories;
using EA.Maximo.Models;
using EA.Maximo.Wrappers;
using Newtonsoft.Json;

namespace EA.Maximo.Services
{
    public interface ISystemInfoService
    {
        Task<SystemInfo> GetSystemInfoAsync();

        Task<WhoAmI> GetWhoAmIAsync();
    }

    public class SystemInfoService
        : BaseService<ISystemInfoService>, ISystemInfoService
    {
        private readonly IHttpClientWrapper _httpClientWrapper;
        private readonly ISystemInfoRequestFactory _requestFactory;

        public SystemInfoService(ILoggerWrapper<ISystemInfoService> logger,
            IHttpClientWrapper httpClientWrapper,
            ISystemInfoRequestFactory requestFactory)
            : base(logger)
        {
            _httpClientWrapper = httpClientWrapper;
            _requestFactory = requestFactory;
        }

        public async Task<SystemInfo> GetSystemInfoAsync()
        {
            var request = _requestFactory.CreateRequestForSystemInfo();
            var response = await _httpClientWrapper.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<SystemInfo>(result);
        }

        public async Task<WhoAmI> GetWhoAmIAsync()
        {
            var request = _requestFactory.CreateRequestForWhoAmI();
            var response = await _httpClientWrapper.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<WhoAmI>(result);
        }
    }
}
