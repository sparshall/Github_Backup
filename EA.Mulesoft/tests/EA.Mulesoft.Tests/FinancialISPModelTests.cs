using System.IO;
using System.Linq;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Financial;
using Newtonsoft.Json;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class FinancialISPModelTests
    {
        [Fact]
        public void ISP_Response_Deserializes_Successfully()
        {
            var fileContents = File.ReadAllText($"./SampleData/ISPResponse.json");

            var ispsResponse = JsonConvert.DeserializeObject<ISPResponse>(fileContents);

            Assert.NotNull(ispsResponse);
            Assert.Equal(30, ispsResponse.Meta.TotalRecords);
        }
    }
}
