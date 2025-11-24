using EA.Atrium.Services;
using System.Net.Http;
using System.Threading.Tasks;

namespace EA.Atrium.Clients
{
    /// <summary>
    /// client to atrium api
    /// </summary>
    public interface IAtriumAPIClient
    {
        /// <summary>
        /// Call an endpoint
        /// </summary>
        /// <typeparam name="TResponse">response object</typeparam>
        /// <typeparam name="TRequest">request object</typeparam>
        /// <param name="url">url</param>
        /// <param name="method">put,post,get,etc.</param>
        /// <param name="request">request object</param>
        /// <returns>instance of response object</returns>
        Task<string> CallEndpointWithRequestAsync<TRequest>(string url, HttpMethod method, TRequest request)
            where TRequest : BaseRequest;
    }
}
