using System;
using System.Collections.Generic;
using System.Web;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class OrganizationQueryStringHelperTests
    {
        private readonly IOrganizationQueryStringHelper _queryStringHelper;

        public OrganizationQueryStringHelperTests()
        {
            var baseQueryStringHelper = new BaseQueryStringHelper();

            _queryStringHelper = new OrganizationQueryStringHelper(baseQueryStringHelper);
        }

        [Fact]
        public void ConvertOptionsToQueryString_Generates_CommaSeparatedList_Of_OrganizationType()
        {
            var options = new OrganizationRequestOptions
            {
                Count = 800,
                Page = 1,
                EffectiveDate = DateTime.UtcNow,
                OrganizationType = new List<OrganizationType>
                {
                    OrganizationType.CostCenter,
                    OrganizationType.CostCenterHierarchy
                }
            };

            var actual = _queryStringHelper.ConvertOptionsToQueryString(options);
            Assert.True(!string.IsNullOrEmpty(actual));

            var expected = HttpUtility.UrlEncode("Cost_Center,Cost_Center_Hierarchy");
            Assert.Contains(expected, actual);
        }
    }
}
