using EA.Email;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using wdstutopncdemog.Models;
using wdstutopncdemog.Options;
using wdstutopncdemog.Services;
using wdstutopncdemog.Services.Translators;
using wdstutopncdemog.Services.Writers;

namespace wdstutopncdemog.UnitTests.Services
{
    public class ProcessData_WriteDataTests
    {
        Mock<ILogger<ProcessData>> _logger = new Mock<ILogger<ProcessData>>();
        Mock<IDataRetriever> _dataRetriever = new Mock<IDataRetriever>();
        Mock<IStudentDemographicsTranslationFactory> _translationFactory = new Mock<IStudentDemographicsTranslationFactory>();
        Mock<ICustomEmailObjects<CustomEmailWarningMessageModel>> _emailService = new Mock<ICustomEmailObjects<CustomEmailWarningMessageModel>>();
        Mock<IDemographicsFileWriter> _writer = new Mock<IDemographicsFileWriter>();

        IOptions<DRATaskOptions> BuildTaskOptions() => Microsoft.Extensions.Options.Options.Create(new DRATaskOptions());
        IOptions<DRAFileIOOptions> BuildFileOptions() => Microsoft.Extensions.Options.Options.Create(new DRAFileIOOptions());

        ProcessData _processData;

        public ProcessData_WriteDataTests()
        {
            var fileOptions = BuildFileOptions();
            var taskOptions = BuildTaskOptions();
            _processData = new ProcessData(
                _logger.Object,
                taskOptions,
                fileOptions,
                _dataRetriever.Object,
                _translationFactory.Object,
                _writer.Object,
                _emailService.Object);
        }

        [Fact]
        public void WriteData_CallsWriterWithCorrelationId()
        {
            var correlationId = "Some Correlation Id";


            _processData.WriteData(correlationId);


            _writer.Verify(w => w.Write(correlationId), Times.Once);
        }

        [Fact]
        public void WriteData_ReturnsNumberOfWrittenLines()
        {
            var correlationId = "Some Correlation Id";
         
            var expectedLinesWritten = 42;
            _writer.Setup(w => w.Write(correlationId)).Returns(expectedLinesWritten);


            var actualLinesWritten = _processData.WriteData(correlationId);


            Assert.Equal(expectedLinesWritten, actualLinesWritten);
        }

        [Fact]
        public void WriteData_ThrowsIfWriterThrows()
        {
            var correlationId = "Some Correlation Id";

            var expectedException = new Exception("Some Exception");
            _writer.Setup(w => w.Write(correlationId)).Throws(() => expectedException);


            var exception = Assert.Throws<Exception>(() => _processData.WriteData(correlationId));


            Assert.Equal(expectedException, exception);
        }
    }
}
