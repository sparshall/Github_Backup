using System;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class SupplierServiceTests
    {
        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly ISupplierService _testObject;
        private readonly Mock<ISupplierHttpService> _mockWrapper;
        private readonly Mock<ILoggerWrapper<ISupplierService>> _mockLogger;

        public SupplierServiceTests()
        {
            _correlationIdManager = new CorrelationIdManager();
            _mockWrapper = new Mock<ISupplierHttpService>();
            _mockLogger = new Mock<ILoggerWrapper<ISupplierService>>();
            _testObject = new SupplierService(_mockLogger.Object, _mockWrapper.Object, _correlationIdManager);
        }

        [Fact]
        public async Task GetAllSuppliersAsync_Returns_Valid_Suppliers()
        {
            var options = new SupplierRequestOptions();
            var expected = new SuppliersResponse();

            _mockWrapper.Setup(x => x.GetAllSuppliersAsync(options)).ReturnsAsync(expected);

            var actual = await _testObject.GetAllSuppliers(options);

            _mockWrapper.Verify(x => x.GetAllSuppliersAsync(options), Times.Once);
            _mockWrapper.Verify(x => x.GetAllSuppliersAsync(It.IsAny<SupplierRequestOptions>()), Times.Once);

            Assert.Same(expected, actual);
        }

        [Fact]
        public async Task GetAllSuppliersAsync_Logs_Success_Message()
        {
            await _testObject.GetAllSuppliers(new SupplierRequestOptions());

            _mockLogger.Verify(x => x.Information(SupplierService.MULTIPLE_SUPPLIER_SUCCESS), Times.Once);
            _mockLogger.Verify(x => x.Information(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task GetAllSuppliersAsync_Returns_Null_When_GetAllSuppliersAsync_Throws_Exception()
        {
            var exception = new Exception("Something bad happened");
            _mockWrapper.Setup(x => x.GetAllSuppliersAsync(It.IsAny<SupplierRequestOptions>())).Throws(exception);

            var actual = await _testObject.GetAllSuppliers(new SupplierRequestOptions());

            _mockLogger.Verify(x => x.Fatal(SupplierService.MULTIPLE_SUPPLIER_FAIL, exception), Times.Once);
            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);

            Assert.Null(actual);
        }

        [Fact]
        public async Task GetSupplierByIdAsync_Returns_Valid_Supplier()
        {
            var id = "someId";
            var expected = new SupplierResponse();
            _mockWrapper.Setup(x => x.GetSupplierByIdAsync(id)).ReturnsAsync(expected);

            var actual = await _testObject.GetSupplierByIdAsync(id);

            Assert.Same(expected, actual);

            _mockWrapper.Verify(x => x.GetSupplierByIdAsync(id), Times.Once);
            _mockWrapper.Verify(x => x.GetSupplierByIdAsync(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task GetSupplierByIdAsync_Logs_Success_Message()
        {
            await _testObject.GetSupplierByIdAsync("doesnt matter");

            _mockLogger.Verify(x => x.Information(SupplierService.SINGLE_SUPPLIER_SUCCESS), Times.Once);
            _mockLogger.Verify(x => x.Information(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task GetSupplierByIdAsync_Returns_Null_When_GetSupplierByIdAsync_Throws_Exception()
        {
            var exception = new Exception("Something bad happened");
            _mockWrapper.Setup(x => x.GetSupplierByIdAsync(It.IsAny<string>())).Throws(exception);

            var actual = await _testObject.GetSupplierByIdAsync("Something");

            _mockLogger.Verify(x => x.Fatal(SupplierService.SINGLE_SUPPLIER_FAIL, exception), Times.Once);
            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);

            Assert.Null(actual);
        }
    }
}
