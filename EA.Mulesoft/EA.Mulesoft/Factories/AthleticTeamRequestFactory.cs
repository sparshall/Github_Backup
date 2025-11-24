using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain.Financial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Factories
{
    public interface IAthleticTeamRequestFactory
    {
        HttpRequestMessage CreateGetAthleticTeamsRequest();
        HttpRequestMessage CreateGetAthleticTeamsRequest(AthleticTeamsRequestOptions options);

        HttpRequestMessage CreateGetAthleticTeamMembershipsRequest();
        HttpRequestMessage CreateGetAthleticTeamMembershipsRequest(AthleticTeamMembershipRequestOptions options);

        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }
    public class AthleticTeamRequestFactory : BaseRequestFactory, IAthleticTeamRequestFactory
    {
        private readonly IAthleticTeamQueryStringHelper _queryStringHelper;

        public AthleticTeamRequestFactory(ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            IAthleticTeamQueryStringHelper queryStringHelper)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetAthleticTeamsRequest()
        {
            var path = $"/{API_VERSION}/academic/athleticTeams";

            return CreateRequestForPath(path);
        }

        public HttpRequestMessage CreateGetAthleticTeamsRequest(AthleticTeamsRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/academic/athleticTeams";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateGetAthleticTeamMembershipsRequest()
        {
            var path = $"/v2/person/students/athleticTeams";

            return CreateRequestForPath(path);
        }

        public HttpRequestMessage CreateGetAthleticTeamMembershipsRequest(AthleticTeamMembershipRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/v2/person/students/athleticTeams";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
