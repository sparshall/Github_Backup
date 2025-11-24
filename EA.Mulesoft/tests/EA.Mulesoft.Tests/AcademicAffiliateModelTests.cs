using System.Collections.Generic;
using System.IO;
using System.Linq;
using EA.Mulesoft.Models.Domain;
using Newtonsoft.Json;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class AcademicAffiliateModelTests
    {
        private const string filename = "./SampleData/AcademicAffiliatesSmallSet.json";

        private AcademicAffiliatesResponse _academicAffiliatesResponse;
        private IList<AcademicAffiliate> _academicAffiliates;

        public AcademicAffiliateModelTests()
        {
            _academicAffiliatesResponse = JsonConvert.DeserializeObject<AcademicAffiliatesResponse>(File.ReadAllText(filename));
            _academicAffiliates = _academicAffiliatesResponse.Data;
        }

        [Fact]
        public void DeserializeMulesoftJSON_Should_Pass()
        {
            var hasValidModels = _academicAffiliates.Any();

            Assert.True(hasValidModels, "Deserialization of Mulesoft AcademicAffiliates failed.");
        }

        [Fact]
        public void CheckNameProperty_Should_Pass()
        {
            var hasInvalidNames = _academicAffiliates
                .Where(n => n.Name == null || n.Name.FirstName == null || n.Name.LastName == null)
                .Any();

            Assert.False(hasInvalidNames, "Failed Name validation.");
        }
    }
}