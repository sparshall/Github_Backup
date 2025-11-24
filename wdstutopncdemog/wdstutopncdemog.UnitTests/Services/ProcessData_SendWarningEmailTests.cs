using EA.Email;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System.Linq.Expressions;
using wdstutopncdemog.Models;
using wdstutopncdemog.Options;
using wdstutopncdemog.Services;
using wdstutopncdemog.Services.Translators;
using wdstutopncdemog.Services.Writers;

namespace wdstutopncdemog.UnitTests.Services
{
    public class ProcessData_SendWarningEmailTests
    {
        Mock<ILogger<ProcessData>> _logger = new Mock<ILogger<ProcessData>>();
        Mock<IDataRetriever> _dataRetriever = new Mock<IDataRetriever>();
        Mock<IStudentDemographicsTranslationFactory> _translationFactory = new Mock<IStudentDemographicsTranslationFactory>();
        Mock<ICustomEmailObjects<CustomEmailWarningMessageModel>> _emailService = new Mock<ICustomEmailObjects<CustomEmailWarningMessageModel>>();
        Mock<IDemographicsFileWriter> _writer = new Mock<IDemographicsFileWriter>();
        
        IOptions<DRATaskOptions> BuildTaskOptions() => Microsoft.Extensions.Options.Options.Create(new DRATaskOptions());
        IOptions<DRAFileIOOptions> BuildFileOptions() => Microsoft.Extensions.Options.Options.Create(new DRAFileIOOptions());

        ProcessData _processData;

        public ProcessData_SendWarningEmailTests()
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
        public void SendWarningEmail_CallsWarningEmailServiceWithLogsFromErrorResponse()
        {
            var expectedCorrelationId = "Some Correlation Id";

            var expectedException = new Exception("Some Error!");
            var expectedStudentId = "123456";
            var translationException = new TranslationException(expectedStudentId, expectedCorrelationId, expectedException);

            var errorResponse = new ErrorResponse(translationException);
            _processData.ExceptionLogs = new List<ErrorResponse>() { errorResponse };


            var emailsSent = _processData.SendWarningEmail(expectedCorrelationId);


            _emailService.Verify(e => e.SendCustomListAsync(
                It.Is(ContainsStudentTranslationError(expectedException, expectedStudentId)),
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                default
            ), Times.Once);

            Assert.True(emailsSent);
        }

        [Fact]
        public void SendWarningEmail_ReturnsFalseIfExceptionLogsIsEmpty()
        {
            var expectedCorrelationId = "Some Correlation Id";

            _processData.ExceptionLogs = new List<ErrorResponse>();


            var emailsSent = _processData.SendWarningEmail(expectedCorrelationId);


            Assert.False(emailsSent);
        }

        [Fact]
        public void SendWarningEmail_DoesNotSendEmailIfExceptionLogsIsEmpty()
        {
            var expectedCorrelationId = "Some Correlation Id";

            _processData.ExceptionLogs = new List<ErrorResponse>();


            var emailsSent = _processData.SendWarningEmail(expectedCorrelationId);


            _emailService.Verify(e => e.SendCustomListAsync(
                It.IsAny<List<CustomEmailWarningMessageModel>>(),
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                default
            ), Times.Never);
        }

        [Fact]
        public void SendWarningEmail_ThrowsIfEmailServiceThrows()
        {
            var expectedCorrelationId = "Some Correlation Id";

            var expectedException = new Exception("Some Error!");
            _processData.ExceptionLogs = new List<ErrorResponse>() { new ErrorResponse(new TranslationException("Student 123", expectedCorrelationId, expectedException)) };

            _emailService.Setup(e => e.SendCustomListAsync(It.IsAny<List<CustomEmailWarningMessageModel>>(), null, null, null, null, null, null, null, default)).Throws(new Exception("Email Service Error!"));


            var exception = Assert.Throws<Exception>(() => _processData.SendWarningEmail(expectedCorrelationId));

            
            Assert.Contains("Email Service Error!", exception.Message);
        }

        Expression<Func<List<CustomEmailWarningMessageModel>, bool>> ContainsStudentTranslationError(Exception expectedException, string expectedStudentId)
        {
            return l => l.Any(m => m.StudentId == expectedStudentId && m.Error.Contains(expectedException.Message));
        }
    }
}
