using System;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class FinancialQueryStringHelperTests
    {
        private readonly IFinancialQueryStringHelper _testObject;
        private readonly Mock<IBaseQueryStringHelper> _mockBaseQueryHelper;

        public FinancialQueryStringHelperTests()
        {
            _mockBaseQueryHelper = new Mock<IBaseQueryStringHelper>();
            _testObject = new FinancialQueryStringHelper(_mockBaseQueryHelper.Object);
        }

        [Fact]
        public void ConvertOptionsToQueryString_Maps_AllFields_ToQueryString()
        {
            var options = new IsdOutboundRequestOptions
            {
                Page = 100,
                Count = 300,
                AsOfEntryDate = DateTime.UtcNow,
                IsdId = "SD00000014,SD00000012"
            };
            var baseQueryString =
                "Page=100&Count=300";
            _mockBaseQueryHelper.Setup(x => x.ConvertBaseOptionsToQueryString(options)).Returns(baseQueryString);
            var actual = _testObject.ConvertOptionsToQueryString(options);

            Assert.Equal($"{baseQueryString}&AsOfEntryDate={options.AsOfEntryDate.Value.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT)}&ISD_id=SD00000014,SD00000012", System.Web.HttpUtility.UrlDecode(actual));
            _mockBaseQueryHelper.Verify(x => x.ConvertBaseOptionsToQueryString(options), Times.Once);
            _mockBaseQueryHelper.Verify(x => x.ConvertBaseOptionsToQueryString(It.IsAny<BaseRequestOptions>()), Times.Once);
        }
    }
}
