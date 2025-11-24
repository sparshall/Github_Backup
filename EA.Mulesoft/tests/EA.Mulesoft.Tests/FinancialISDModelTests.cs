using System.IO;
using System.Linq;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Financial;
using Newtonsoft.Json;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class FinancialISDModelTests
    {
        [Fact]
        public void InternalServiceDeliveryOutboundResponse_Deserializes_Successfully()
        {
            var fileContents = File.ReadAllText($"./SampleData/IsdOutboundResponse.json");

            var isdsResponse = JsonConvert.DeserializeObject<IsdOutboundResponse>(fileContents);

            Assert.NotNull(isdsResponse);
            Assert.Equal(45, isdsResponse.Meta.TotalRecords);
        }

        [Fact]
        public void InternalServiceDeliveryInbound_Deserializes_Successfully()
        {
            var fileContents = File.ReadAllText($"./SampleData/IsdInboundRequest.json");

            var isdsRequest = JsonConvert.DeserializeObject<InternalServiceDeliveryInbound>(fileContents);

            Assert.NotNull(isdsRequest);
            Assert.NotNull(isdsRequest.Worktags?.FirstOrDefault(w => string.Equals(w.WorktagId, "CC0000123", System.StringComparison.OrdinalIgnoreCase)));
        }

        [Fact]
        public void InternalServiceDeliveryInbound_Ignores_Nulls()
        {
            var fileContents = File.ReadAllText($"./SampleData/IsdInboundRequest_WithNulls.json");

            var isdsRequest = JsonConvert.DeserializeObject<InternalServiceDeliveryInbound>(fileContents);

            Assert.NotNull(isdsRequest);

            var serializedRequest = JsonConvert.SerializeObject(isdsRequest);

            Assert.NotNull(serializedRequest);
            Assert.DoesNotContain("InternalServiceDeliveryID", serializedRequest);
        }
    }
}
