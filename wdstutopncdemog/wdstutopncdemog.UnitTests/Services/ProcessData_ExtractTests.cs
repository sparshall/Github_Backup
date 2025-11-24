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
    public class ProcessData_ExtractTests
    {
        Mock<ILogger<ProcessData>> _logger = new Mock<ILogger<ProcessData>>();
        Mock<IDataRetriever> _dataRetriever = new Mock<IDataRetriever>();
        Mock<IStudentDemographicsTranslationFactory> _translationFactory = new Mock<IStudentDemographicsTranslationFactory>();
        Mock<ICustomEmailObjects<CustomEmailWarningMessageModel>> _emailService = new Mock<ICustomEmailObjects<CustomEmailWarningMessageModel>>();
        Mock<IDemographicsFileWriter> _writer = new Mock<IDemographicsFileWriter>();

        ProcessData _processData;

        public ProcessData_ExtractTests()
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

        IOptions<DRATaskOptions> BuildTaskOptions() => 
            Microsoft.Extensions.Options.Options.Create(new DRATaskOptions());

        IOptions<DRAFileIOOptions> BuildFileOptions() =>
            Microsoft.Extensions.Options.Options.Create(new DRAFileIOOptions());

        [Fact]
        public void Extract_CallsDataRetrieverWithCorrelationID() 
        {
            var correlationId = "Some Correlation Id";


            _processData.Extract(correlationId);


            _dataRetriever.Verify(d => d.PopulateAllData(correlationId), Times.Once);
        }

        [Fact]
        public void Extract_Returns1WithoutErrors()
        {
            var result = _processData.Extract("Some Correlation Id");


            Assert.Equal(1, result);
        }
        
        [Fact]
        public void Extract_RethrowsErrorsFromDataRetriever()
        {
            var expectedError = new Exception("Data retrieval error");
            _dataRetriever.Setup(d => d.PopulateAllData(It.IsAny<string>())).Throws(expectedError);


            var ex = Assert.Throws<Exception>(() => _processData.Extract("Some Correlation Id"));


            Assert.Equal(expectedError.Message, ex.Message);
        }
    }
}
