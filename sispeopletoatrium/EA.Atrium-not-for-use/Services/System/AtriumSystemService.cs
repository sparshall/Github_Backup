using EA.Atrium.Clients;
using EA.Atrium.Model.Person;
using EA.Atrium.Model.System;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace EA.Atrium.Services.System
{
    public class AtriumSystemService : IAtriumSystemService
    {

        const string getDemographicsURL = @"/webservices/v1/system/get/demographics";

        /// <summary>
        /// AtriumPersonService
        /// </summary>
        /// <param name="atriumAPIClient">atrium api client</param>
        public AtriumSystemService(IAtriumAPIClient atriumAPIClient)
        {
            _atriumAPIClient = atriumAPIClient;
        }

        /// <summary>
        /// atrium api client
        /// </summary>
        private readonly IAtriumAPIClient _atriumAPIClient;

        /// <summary>
        /// get demographics
        /// </summary>
        public async Task<AtriumResult<List<AtriumSystemDemographic>>> GetDemographicsAsync(bool includeDeleted = false)
        {
            var request = createTheRequest();
            var response = await invokeTheApiAsync();
            return createTheResult();

            // create the request
            GetDemographicsRequest createTheRequest()
            {
                return new GetDemographicsRequest()
                {
                    include_deleted = includeDeleted
                };
            }

            // get the response
            async Task<string> invokeTheApiAsync()
            {
                return await
                    _atriumAPIClient.CallEndpointWithRequestAsync(
                    getDemographicsURL,
                    HttpMethod.Post,
                    request);
            }

            AtriumResult<List<AtriumSystemDemographic>> createTheResult()
            {
                // get status to determine result
                var getDemographicsResponse = JsonConvert.DeserializeObject<GetDemographicsResponse>(response);
                if ( !getDemographicsResponse.success )
                {
                    return new AtriumResult<List<AtriumSystemDemographic>>(null)
                    {
                        Status = AtriumResult.AtriumStatus.Error,
                        Messages = new List<string>() { $"Atrium API Message: '{getDemographicsResponse.message}'; Atrium API Response code: '{getDemographicsResponse.response_code}'" }
                    };
                }

                // create demographics result
                var atriumDemographics =
                    getDemographicsResponse.data.Select(d => new AtriumSystemDemographic()
                    {
                        DemographicId = d.demographic,
                        DemographicName = d.demographic_name,
                        WasDeleted = d.deleted,
                        Options = d.options.Select( o => new AtriumSystemDemographic.DemographicOption()
                        {
                            DemographicOptionId = o.option,
                            DemographicOptionName = o.option_name,
                            WasDeleted = o.deleted
                        }).ToList()
                    }).ToList();

                // result
                return new AtriumResult<List<AtriumSystemDemographic>>(atriumDemographics)
                {
                    Status = AtriumResult.AtriumStatus.Success
                };
            }
        }


    }
}
