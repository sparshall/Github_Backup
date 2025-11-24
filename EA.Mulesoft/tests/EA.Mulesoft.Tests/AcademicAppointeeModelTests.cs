using System.IO;
using EA.Mulesoft.Models.Domain;
using Newtonsoft.Json;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class AcademicAppointeeModelTests
    {
        private const string FILE_NAME = "./SampleData/AcademicAppointeesResponse.json";

        [Fact]
        public void AcademicAppointeesResponse_Deserializes_Successfully()
        {
            string fileContents;
            using (var fileStream = new FileStream(FILE_NAME, FileMode.Open))
            {
                using (var reader = new StreamReader(fileStream))
                {
                    fileContents = reader.ReadToEnd();
                }
            }

            if (!string.IsNullOrEmpty(fileContents))
            {
                var actual = JsonConvert.DeserializeObject<AcademicAppointeesResponse>(fileContents);

                Assert.NotNull(actual);
                Assert.Equal(5764, actual.Meta.TotalRecords);
                Assert.NotEmpty(actual.Data);
            }
        }
    }
}
