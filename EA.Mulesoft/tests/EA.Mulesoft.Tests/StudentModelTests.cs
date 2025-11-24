using System.IO;
using System.Linq;
using EA.Mulesoft.Models.Domain;
using Newtonsoft.Json;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class StudentModelTests
    {
        private const string EXPANDED_FILE_NAME = "./SampleData/StudentsExpandedResponse.json";
        private const string SIMPLE_FILE_NAME = "./SampleData/StudentsSimpleResponse.json";

        [Theory]
        [InlineData(EXPANDED_FILE_NAME)]
        [InlineData(SIMPLE_FILE_NAME)]
        public void StudentsResponse_Deserializes_Properly(string fileName)
        {
            var studentsResponse = JsonConvert.DeserializeObject<StudentsResponse>(File.ReadAllText(fileName));
            var students = studentsResponse?.Data;

            Assert.NotNull(students);
            Assert.NotEmpty(students);

            Assert.True(students.Any(), $"Deserialization of Mulesoft Student Data from {fileName} failed.");
        }
    }
}
