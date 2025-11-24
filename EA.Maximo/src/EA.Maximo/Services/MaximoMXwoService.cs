using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using EA.Maximo.Factories;
using EA.Maximo.Models;
using EA.Maximo.Models.MXmxwo;
using EA.Maximo.Wrappers;
using Newtonsoft.Json;

namespace EA.Maximo.Services
{
    public interface IMaximoMXwoService
    {
        Task<MXwo> GetMXwoAsync(string statusDate, int pageNo);
    }

    public class MaximoMXwoService
        : BaseService<IMaximoMXwoService>, IMaximoMXwoService
    {
        private readonly IHttpClientWrapper _httpClientWrapper;
        private readonly IMaximoRequestFactory _requestFactory;

        public MaximoMXwoService(
            ILoggerWrapper<IMaximoMXwoService> logger,
            IHttpClientWrapper httpClientWrapper,
            IMaximoRequestFactory requestFactory)
            : base(logger)
        {
            _httpClientWrapper = httpClientWrapper;
            _requestFactory = requestFactory;
        }

        public async Task<MXwo> GetMXwoAsync(string statusDate, int pageNo)
        {
            var request = _requestFactory.CreateRequestForMXwo(statusDate, pageNo);
            var response = await _httpClientWrapper.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();

            MXwo mxmxwo = JsonConvert.DeserializeObject<MXwo>(result);

            return mxmxwo;
        }
    }
}
