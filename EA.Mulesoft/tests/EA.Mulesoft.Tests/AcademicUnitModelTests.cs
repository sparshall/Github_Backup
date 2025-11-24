using System.Collections.Generic;
using System.IO;
using System.Linq;
using EA.Mulesoft.Models.Domain;
using Newtonsoft.Json;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class AcademicUnitModelTests
    {
        private const string FILE_NAME = "./SampleData/AcademicUnitsResponse.json";

        private AcademicUnitsResponse _academicUnitsResponse;
        private IList<AcademicUnit> _academicUnits;

        public AcademicUnitModelTests()
        {
            _academicUnitsResponse = JsonConvert.DeserializeObject<AcademicUnitsResponse>(File.ReadAllText(FILE_NAME));
            _academicUnits = _academicUnitsResponse.Data;
        }

        [Fact]
        public void AcademicUnit_Deserializes_Properly()
        {
            var hasValidModels = _academicUnits.Any();

            Assert.True(hasValidModels, "Deserialization of Mulesoft AcademicUnits failed.");
        }
    }
}
