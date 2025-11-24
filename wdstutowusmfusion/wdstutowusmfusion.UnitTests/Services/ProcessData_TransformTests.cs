using wdstutowusmfusion.Data;
using wdstutowusmfusion.Models;
using Moq;

namespace wdstutowusmfusion.UnitTests.Services
{
    public class ProcessData_TransformTests
    {
        ProcessDataDependencies d = new ProcessDataDependencies();

        [Fact]
        public void Transform_ClearsExistingDemographicsRows()
        {
            d.IntDbContext.DemographicRows.AddRange(new DemographicRow() { dynamic_id = Guid.NewGuid().ToString() });
            d.IntDbContext.SaveChanges();


            d.ProcessData.TransformData("Some Correlation Id");


            Assert.Empty(d.IntDbContext.DemographicRows);
        }

        [Fact]
        public void Transform_CallsStudentDemographicsTransformerWithCorrelationId() 
        {
            var correlationId = "Some Correlation Id";

            
            d.ProcessData.TransformData(correlationId);


            d.StudentDemographicsTransformer.Verify(x => x.Transform(correlationId), Times.Once());
        }
        
        [Fact]
        public void Transform_SavesWarningsFromStudentDemographicsTransformer()
        {
            var expectedWarning = new WarningMessage() { };

            d.StudentDemographicsTransformer.Setup(x => x.Transform(It.IsAny<string>()))
                .ReturnsAsync(new List<WarningMessage>() { expectedWarning });


            d.ProcessData.TransformData("Some Correlation Id");


            d.ProcessData.Warnings.Contains(expectedWarning);
        }
    }
}
