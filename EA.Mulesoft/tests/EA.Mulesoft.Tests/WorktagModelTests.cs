using System.IO;
using EA.Mulesoft.Models.Domain;
using Newtonsoft.Json;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class WorktagModelTests
    {
        [InlineData("WorktagsResponse.json")]
        [Theory]
        public void CostCenterWorktagsResponse_Deserializes_Successfully(string fileName)
        {
            CostCenterWorktagsResponse response;

            using (var stream = File.OpenRead($"./SampleData/{fileName}"))
            {
                using (var reader = new StreamReader(stream))
                {
                    var fileContents = reader.ReadToEnd();

                    response = JsonConvert.DeserializeObject<CostCenterWorktagsResponse>(fileContents);
                }
            }

            Assert.NotNull(response);
            Assert.NotEmpty(response.Data);
            Assert.True(response.Meta.TotalRecords > 0);
        }
    }
}
