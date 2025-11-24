using EA.Mulesoft.Models;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class SupplierQueryStringHelperTests
    {
        private readonly SupplierQueryStringHelper _testObject;
        private readonly Mock<IBaseQueryStringHelper> _mockBaseQueryHelper;

        public SupplierQueryStringHelperTests()
        {
            _mockBaseQueryHelper = new Mock<IBaseQueryStringHelper>();
            _testObject = new SupplierQueryStringHelper(_mockBaseQueryHelper.Object);
        }

        [Fact]
        public void ConvertOptionsToQueryString_Maps_AllFields_ToQueryString()
        {
            var options = new SupplierRequestOptions
            {
                Page = 100,
                Count = 300,
                StatusCode = "active",
                SupplierCategory = "ADMINISTRATIVE_SERVICES",
                SupplierGroup = "PMWEB",
                DUNSNumber = "something"
            };
            var baseQueryString =
                "Page=100&Count=300";
            _mockBaseQueryHelper.Setup(x => x.ConvertBaseOptionsToQueryString(options)).Returns(baseQueryString);
            var actual = _testObject.ConvertOptionsToQueryString(options);

            Assert.Equal($"{baseQueryString}&StatusCode=active&SupplierCategory=ADMINISTRATIVE_SERVICES&SupplierGroup=PMWEB&DUNS_Number=something", System.Web.HttpUtility.UrlDecode(actual));
            _mockBaseQueryHelper.Verify(x => x.ConvertBaseOptionsToQueryString(options), Times.Once);
            _mockBaseQueryHelper.Verify(x => x.ConvertBaseOptionsToQueryString(It.IsAny<BaseRequestOptions>()), Times.Once);
        }

        [Fact]
        public void ConvertOptionsToQueryString_Returns_EmptyString_When_No_Params()
        {
            var actual = _testObject.ConvertOptionsToQueryString(new SupplierRequestOptions());
            Assert.Equal(string.Empty, actual);
        }
    }
}
