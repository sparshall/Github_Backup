using System.IO;
using EA.Mulesoft.Models.Domain;
using Newtonsoft.Json;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class FinancialJournalModelTests
    {
        [Fact]
        public void JournalsResponse_Deserializes_Successfully()
        {
            var fileContents = File.ReadAllText($"./SampleData/JournalsResponse.json");

            var journalsResponse = JsonConvert.DeserializeObject<JournalResponse>(fileContents);

            Assert.NotNull(journalsResponse);
            Assert.Equal(166, journalsResponse.Meta.TotalRecords);
        }
    }
}
