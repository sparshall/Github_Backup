using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using EA.Maximo.Factories;
using EA.Maximo.Models;
using EA.Maximo.Models.MXglcomp;
using EA.Maximo.Wrappers;
using Newtonsoft.Json;

namespace EA.Maximo.Services
{
    public interface IMaximoMXglcompService
    {
        Task<Member> GetMXglcompsAsync(string personId);
        Task<MXResponse> SaveMXglcompsAsync(Member glcomp);
    }

    public class MaximoMXglcompService
        : BaseService<IMaximoMXglcompService>, IMaximoMXglcompService
    {
        private readonly IHttpClientWrapper _httpClientWrapper;
        private readonly IMaximoRequestFactory _requestFactory;

        public MaximoMXglcompService(ILoggerWrapper<IMaximoMXglcompService> logger,
            IHttpClientWrapper httpClientWrapper,
            IMaximoRequestFactory requestFactory)
            : base(logger)
        {
            _httpClientWrapper = httpClientWrapper;
            _requestFactory = requestFactory;
        }

        public async Task<Member> GetMXglcompsAsync(string compvalue)
        {
            var request = _requestFactory.CreateRequestForMXglcomp(compvalue);
            var response = await _httpClientWrapper.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();

            MXglcomp mxglcomp = JsonConvert.DeserializeObject<MXglcomp>(result);

            return mxglcomp.member.Count() > 0? mxglcomp.member[0] : null;
        }

        public async Task<MXResponse> SaveMXglcompsAsync(Member glcomp)
        {
            var request = _requestFactory.CreateRequestForMXglcomp();
            request.Method = HttpMethod.Post;
            request.Headers.Add("x-method-override", "SYNC");
            request.Content = new StringContent(JsonConvert.SerializeObject(glcomp), Encoding.UTF8, "application/json");
            var response = await _httpClientWrapper.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            MXResponse mXPersonResponse = JsonConvert.DeserializeObject<MXResponse>(result);
            if (mXPersonResponse == null)
            {
                mXPersonResponse = new MXResponse();
            }
            mXPersonResponse.IsSuccess = response.IsSuccessStatusCode;
            return mXPersonResponse;
        }
    }
}
