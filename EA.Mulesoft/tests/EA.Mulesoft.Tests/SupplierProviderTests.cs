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
    public class SupplierProviderTests
    {
        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly SupplierProvider _testObject;
        private readonly Mock<ISupplierService> _mockSupplierService;
        private readonly Mock<ISupplierOptionsValidator> _mockValidator;

        public SupplierProviderTests()
        {
            _correlationIdManager = new CorrelationIdManager();
            _mockValidator = new Mock<ISupplierOptionsValidator>();
            _mockSupplierService = new Mock<ISupplierService>();
            _testObject = new SupplierProvider(_mockSupplierService.Object, _mockValidator.Object, _correlationIdManager);

            _mockValidator.Setup(x => x.ValidateSupplierRequestOptions(It.IsAny<SupplierRequestOptions>())).Returns(new List<string>());
        }

        [Fact]
        public async Task GetAllSuppliersAsync_Returns_SuppliersFromSupplierService()
        {
            var expected = new SuppliersResponse();
            var request = new SupplierRequestOptions();
            _mockSupplierService.Setup(x => x.GetAllSuppliers(request))
                .ReturnsAsync(expected);

            var actual = await _testObject.GetAllSuppliersAsync(request);

            Assert.Same(expected, actual);
            _mockSupplierService.Verify(x => x.GetAllSuppliers(request), Times.Once);
            _mockSupplierService.Verify(x => x.GetAllSuppliers(It.IsAny<SupplierRequestOptions>()), Times.Once);
        }

        [Fact]
        public async Task GetAllSuppliersAsync_DoesNotThrow_WhenNoErrors()
        {
            var options = new SupplierRequestOptions();
            _mockValidator.Setup(x => x.ValidateSupplierRequestOptions(options)).Returns(new List<string>());

            try
            {
                await _testObject.GetAllSuppliersAsync(options);

                _mockValidator.Verify(x => x.ValidateSupplierRequestOptions(options), Times.Once);
                _mockValidator.Verify(x => x.ValidateSupplierRequestOptions(It.IsAny<SupplierRequestOptions>()),
                    Times.Once);
            }
            catch (MulesoftValidationException)
            {
                Assert.True(false, "GetAllSuppliersAsync should not have thrown an exception");
            }
        }

        [Fact]
        public async Task GetAllSuppliersAsync_Should_Throw_MulesoftValidationException_When_Errors_Returned()
        {
            var errors = new List<string> { "someField 1", "someField 2" };
            var expected = $"{SupplierProvider.OPTIONS_INVALID} someField 1 someField 2";
            _mockValidator.Setup(x => x.ValidateSupplierRequestOptions(It.IsAny<SupplierRequestOptions>()))
                .Returns(errors);

            var exception = await Assert.ThrowsAsync<MulesoftValidationException>(() =>
                _testObject.GetAllSuppliersAsync(new SupplierRequestOptions()));

            Assert.Equal(expected, exception.Message);
        }

        [Fact]
        public async Task GetSupplierBySupplierIdAsync_Returns_Supplier_From_Service()
        {
            var id = "someId";
            var expected = new SupplierResponse();
            _mockValidator.Setup(x => x.IsSupplierIdValid(id)).Returns(true);
            _mockSupplierService.Setup(x => x.GetSupplierByIdAsync(id)).ReturnsAsync(expected);

            var actual = await _testObject.GetSupplierBySupplierIdAsync(id);

            Assert.Same(expected, actual);

            _mockValidator.Verify(x => x.IsSupplierIdValid(id), Times.Once);
            _mockValidator.Verify(x => x.IsSupplierIdValid(It.IsAny<string>()), Times.Once);

            _mockSupplierService.Verify(x => x.GetSupplierByIdAsync(id), Times.Once);
            _mockSupplierService.Verify(x => x.GetSupplierByIdAsync(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task GetSupplierBySupplierIdAsync_Throws_MulesoftValidationException_When_IsValid_Returns_False()
        {
            _mockValidator.Setup(x => x.IsSupplierIdValid(It.IsAny<string>())).Returns(false);
            var expected = SupplierProvider.SUPPLIER_ID_MISSING;

            var exception =
                await Assert.ThrowsAsync<MulesoftValidationException>(() =>
                    _testObject.GetSupplierBySupplierIdAsync("something"));

            Assert.Equal(expected, exception.Message);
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
