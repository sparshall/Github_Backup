using EA.Email;
using EA.FileIO;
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
    public class ProcessData_TransformDataTests
    {
        Mock<ILogger<ProcessData>> _logger = new Mock<ILogger<ProcessData>>();
        Mock<IDataRetriever> _dataRetriever = new Mock<IDataRetriever>();
        Mock<IStudentDemographicsTranslationFactory> _translationFactory = new Mock<IStudentDemographicsTranslationFactory>();
        Mock<IDemographicsFileWriter> _writer = new Mock<IDemographicsFileWriter>();
        Mock<ICustomEmailObjects<CustomEmailWarningMessageModel>> _emailService = new Mock<ICustomEmailObjects<CustomEmailWarningMessageModel>>();
        
        IOptions<DRATaskOptions> BuildTaskOptions() => Microsoft.Extensions.Options.Options.Create(new DRATaskOptions());
        IOptions<DRAFileIOOptions> BuildFileOptions() => Microsoft.Extensions.Options.Options.Create(new DRAFileIOOptions());

        ProcessData _processData;

        public ProcessData_TransformDataTests()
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
        public void TransformData_CallsDataTransformerFactoryWithCorrelationID()
        {
            var correlationId = "Some Correlation Id";  


            _processData.TransformData(correlationId);


            _translationFactory.Verify(d => d.Translate(correlationId), Times.Once);
        }

        [Fact]
        public void TransformData_ReturnsNumberOfErrorOutputs()
        {
            var errorResponse = new ErrorResponse(new TranslationException("", ""));
            var responses = new ErrorResponse[] { errorResponse };

            _translationFactory.Setup(t => t.Translate(It.IsAny<string>())).ReturnsAsync(responses);


            var numberOfExceptions = _processData.TransformData("Some Correlation Id");


            Assert.Equal(responses.Count(), numberOfExceptions);
        }

        [Fact]
        public void TransformData_SetsExceptionLogsToFactoryFailureResponses()
        {
            var correlationId = "Some Correlation Id";
            
            var responses = new ErrorResponse[] { 
                DefaultErrorResponse("Student 1", correlationId), 
                DefaultErrorResponse("Student 2", correlationId) 
            };

            _translationFactory.Setup(t => t.Translate(It.IsAny<string>())).ReturnsAsync(responses);


            _processData.TransformData("Some Correlation Id");


            Assert.Contains(_processData.ExceptionLogs, l => l == responses.First());
            Assert.Contains(_processData.ExceptionLogs, l => l == responses.Skip(1).First());
        }


        [Fact]
        public void TransformData_RethrowsErrorsFromTranslatorFactory()
        {
            _translationFactory.Setup(d => d.Translate(It.IsAny<string>())).Throws(new Exception("Translation error"));


            var ex = Assert.Throws<Exception>(() => _processData.TransformData("Some Correlation Id"));


            Assert.Equal("Translation error", ex.Message);
        }

        ErrorResponse DefaultErrorResponse(string studentId, string correlationId) =>
            new ErrorResponse(new TranslationException(studentId, correlationId));
    }
}
