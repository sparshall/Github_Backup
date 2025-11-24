using EA.Email;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain.Workers;
using Moq;

namespace wdstutowusmfusion.UnitTests.Services
{
    public class ProcessData_ExtractTests
    {
        ProcessDataDependencies d = new ProcessDataDependencies();

        [Fact]
        public void Extract_SetsCorrelationIdOnProvider()
        {
            var correlationId = "Some Correlation Id";

            d.ProcessData.Extract(correlationId);


            d.StudentProvider.Verify(x => x.SetCorrelationId(correlationId), Times.Once());
        }

        [Fact]
        public void Extract_LoadsAllStudentsWithPageSizeFromOptions() 
        {
            d.ProcessData.Extract("Some Correlation Id");


            d.StudentProvider.Verify(x => x.GetStudentsAsync(It.Is<StudentRequestOptionsV2>(o => o.Count == ProcessDataDependencies.PAGE_SIZE), d.IntDbContext, null, false, true), Times.Once());
        }
    }
}