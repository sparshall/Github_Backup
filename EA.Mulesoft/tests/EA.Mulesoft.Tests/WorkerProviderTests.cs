using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.CustomExceptions;
using EA.Mulesoft.Models.Domain;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class WorkerProviderTests : BaseTestSetup<Worker>
    {
        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly WorkerProvider _testObject;
        private readonly Mock<IWorkerService> _mockWorkerService;
        private readonly Mock<IWorkerOptionsValidator> _mockWorkerValidator;

        public WorkerProviderTests()
        {
            _correlationIdManager = new CorrelationIdManager();
            _mockWorkerService = new Mock<IWorkerService>();
            _mockWorkerValidator = new Mock<IWorkerOptionsValidator>();
            _testObject = new WorkerProvider(_mockWorkerService.Object, _mockWorkerValidator.Object, _correlationIdManager);
        }

        [Fact]
        public void GetCorrelationId_Throws_ArgumentNullException_When_Not_Set()
        {
            Assert.Throws<ArgumentNullException>(() => _correlationIdManager.CorrelationId);
        }

        [Fact]
        public async Task GetWorkerAsync_Throws_MulesoftValidationException_When_Errors_Present()
        {
            var context = SetupDbContext(true);

            var options = new WorkerRequestOptions();
            var expectedMessage = $"{WorkerProvider.OPTIONS_INVALID} thing 1 thing 2";
            var errors = new List<string>
            {
                "thing 1",
                "thing 2"
            };
            _mockWorkerValidator.Setup(x => x.ValidateWorkerRequestOptions(options)).Returns(errors);

            var exception = await Assert.ThrowsAsync<MulesoftValidationException>(() => _testObject.GetWorkersAsync(options, context));

            Assert.Equal(expectedMessage, exception.Message);
        }

        [Theory]
        [InlineData("B7876C13-35B4-456A-BA76-6747D8437F8E")]
        public void SetCorrelationId_Updates_Singleton(string correlationId)
        {
            _testObject.SetCorrelationId(correlationId);

            Assert.Equal(correlationId, _correlationIdManager.CorrelationId);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void SetCorrelationId_Throws_ArgumentException_WithNullValue(string correlationId)
        {
            Assert.Throws<ArgumentException>(() => _testObject.SetCorrelationId(correlationId));
        }
    }
}
