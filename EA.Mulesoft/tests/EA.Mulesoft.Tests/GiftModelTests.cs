using System;
using System.IO;
using System.Linq;
using EA.Mulesoft.Models.Domain;
using Newtonsoft.Json;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class GiftModelTests
    {
        [Fact]
        public void GiftsResponse_Deserializes_Successfully()
        {
            var fileContents = File.ReadAllText($"./SampleData/GiftsResponse.json");

            var giftsResponse = JsonConvert.DeserializeObject<GiftsResponse>(fileContents);

            Assert.NotNull(giftsResponse);
            Assert.Equal(8188, giftsResponse.Meta.TotalRecords);

            var gift = giftsResponse.Data.FirstOrDefault(g => string.Equals(g.GiftId, "GF0000002", StringComparison.OrdinalIgnoreCase));
            Assert.NotNull(gift);
            Assert.NotNull(gift.GiftRestriction);
        }
    }
}
