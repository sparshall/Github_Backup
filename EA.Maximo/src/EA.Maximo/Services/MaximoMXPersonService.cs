using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using EA.Maximo.Factories;
using EA.Maximo.Models;
using EA.Maximo.Models.MXPerson;
using EA.Maximo.Wrappers;
using Newtonsoft.Json;

namespace EA.Maximo.Services
{
    public interface IMaximoMXPersonService
    {
        Task<Member> GetMXPersonsAsync(string personId);
        Task<MXResponse> SaveMXPersonsAsync(Member person);
    }

    public class MaximoMXPersonService
        : BaseService<IMaximoMXPersonService>, IMaximoMXPersonService
    {
        private readonly IHttpClientWrapper _httpClientWrapper;
        private readonly IMaximoRequestFactory _requestFactory;

        public MaximoMXPersonService(ILoggerWrapper<IMaximoMXPersonService> logger,
            IHttpClientWrapper httpClientWrapper,
            IMaximoRequestFactory requestFactory)
            : base(logger)
        {
            _httpClientWrapper = httpClientWrapper;
            _requestFactory = requestFactory;
        }

        public async Task<Member> GetMXPersonsAsync(string personId)
        {
            var request = _requestFactory.CreateRequestForMXPerson(personId);
            var response = await _httpClientWrapper.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();

            MXPerson mxperson = JsonConvert.DeserializeObject<MXPerson>(result);

            return mxperson.member.Count() > 0? mxperson.member[0] : null;
        }

        public async Task<MXResponse> SaveMXPersonsAsync(Member person)
        {
            var request = _requestFactory.CreateRequestForMXPerson();
            request.Method = HttpMethod.Post;
            request.Headers.Add("x-method-override", "SYNC");
            request.Content = new StringContent(JsonConvert.SerializeObject(person), Encoding.UTF8, "application/json");
            var response = await _httpClientWrapper.SendAsync(request);
            //response.EnsureSuccessStatusCode();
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
