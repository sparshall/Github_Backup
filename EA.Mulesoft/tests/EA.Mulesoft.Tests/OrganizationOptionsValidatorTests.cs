using System.Collections.Generic;
using System.Linq;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;
using EA.Mulesoft.Validators;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class OrganizationOptionsValidatorTests
    {
        private readonly IOrganizationOptionsValidator _testObject;

        public OrganizationOptionsValidatorTests()
        {
            _testObject = new OrganizationOptionsValidator();
        }

        [Fact]
        public void OrganizationType_FromEnumMember_Displays_Value()
        {
            var orgType = OrganizationType.CostCenterHierarchy;

            Assert.Equal("Cost_Center_Hierarchy", orgType.FromEnumMember());
        }

        [Fact]
        public void OrganizationType_Collection_Lists_AttributeValues()
        {
            var enumList = new List<OrganizationType>
            {
                OrganizationType.CostCenter,
                OrganizationType.CostCenterHierarchy,
                OrganizationType.Supervisory
            };

            var enumString = string.Join(',', enumList.Select(o => o.FromEnumMember()));

            Assert.Equal("Cost_Center,Cost_Center_Hierarchy,Supervisory", enumString);
        }
    }
}
