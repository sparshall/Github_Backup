
using EA.Mulesoft.Models.Domain;
using Newtonsoft.Json;
using System.Text;

namespace EA.Mulesoft.Tests
{
    public class WorkerModelTests
    {
        [Fact]
        public void WorkersResponse_Deserializes_Successfully()
        {
            var workerFileContents = File.ReadAllText("./SampleData/WorkersResponse.json");

            var workersResponse = JsonConvert.DeserializeObject<WorkersResponse>(workerFileContents);

            Assert.Equal(workersResponse.Meta.RecordsPerPage, workersResponse.Meta.ActualRecordsThisRequest);
            Assert.Equal(30, workersResponse.Meta.TotalRecords);

            Assert.NotEmpty(workersResponse.Data);
        }

        [Fact]
        public void WorkersResponse_Identifies_Duplicates()
        {
            var workerFileContents = File.ReadAllText("./SampleData/WorkersResponse_Duplicate.json");

            var workersResponse = JsonConvert.DeserializeObject<WorkersResponse>(workerFileContents);

            Assert.NotEmpty(workersResponse.Data);

            var workerGroups = workersResponse.Data
                .GroupBy(w => w.WorkerId)
                .OrderBy(w => w.Key);

            /* 
             * Uncomment this method call if you want to export the duplicates to a file for troubleshooting.
             * The reason this is here is because it makes a quick, easy way to load JSON from Mulesoft into
             * the object model and determine whether or not duplicate IDs were received from the API.
             */
            //WriteDuplicatesFile(workerGroups);

            Assert.Contains(workerGroups, g => g.Count() > 1);
        }


        /// <summary>
        /// Explicit method, not to be run with "All Tests" because it relies on the import of an API call result.
        /// See the <see cref="WorkersResponse_Identifies_Duplicates"/> method for usage.
        /// </summary>
        /// <param name="workerGroups">A collection of Worker groupings to evaluate.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "Used for testing.")]
        private void WriteDuplicatesFile(IOrderedEnumerable<IGrouping<string, Worker>> workerGroups)
        {
            using (var writer = File.OpenWrite("duplicates.csv"))
            {
                var builder = new StringBuilder("Worker ID,Group Count\r\n");
                foreach (var group in workerGroups)
                {
                    builder.AppendLine($"{group.Key},{group.Count()}");
                }
                writer.Write(Encoding.UTF8.GetBytes(builder.ToString()));
                writer.Flush();
            }
        }
    }
}
