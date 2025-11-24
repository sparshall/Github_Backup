using wdstutowusmfusion.Models;
using EA.FileIO;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace wdstutowusmfusion.UnitTests.Services
{
    public class ProcessData_WriteTests
    {

        ProcessDataDependencies d = new ProcessDataDependencies();

        [Fact]
        public void WriteData_CallsSerializeTableWithDemographicsRows()
        {
            d.ProcessData.WriteData("Some Correlation Id");


            d.FileOutput.Verify(x => x.SerializeTableToTextFile(
                d.IntDbContext.DemographicRows,
                ProcessDataDependencies.OUTPUT_PATH,
                ProcessDataDependencies.OUTPUT_FILE,
                It.IsAny<SerializeToTextFileOptions>()
            ), Times.Once());
        }

        [Fact]
        public void WriteData_UsesCorrectSerializationOptions()
        {
            d.ProcessData.WriteData("Some Correlation Id");

            d.FileOutput.Verify(x => x.SerializeTableToTextFile(
                It.IsAny<DbSet<DemographicRow>>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.Is<SerializeToTextFileOptions>(o =>
                    o.AppendToExistingFile == false &&
                    o.OverwriteExistingFile == true &&
                    o.IncludeHeader == true &&
                    o.CreateEmptyFile == true &&
                    o.Separator == "|" &&
                    o.Batchsize == ProcessDataDependencies.PAGE_SIZE)
            ), Times.Once());
        }
    }
}
