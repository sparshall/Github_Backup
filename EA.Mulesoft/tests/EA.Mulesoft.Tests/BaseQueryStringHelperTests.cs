using System;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class BaseQueryStringHelperTests
    {
        private readonly BaseQueryStringHelper _testObject;

        public BaseQueryStringHelperTests()
        {
            _testObject = new BaseQueryStringHelper();
        }

        [Fact]
        public void ConvertOptionsToQueryString_Maps_AllFields_ToQueryString()
        {
            var options = new BaseRequestOptions()
            {
                Page = 100,
                Count = 300
            };

            var actual = _testObject.ConvertBaseOptionsToQueryString(options);

            Assert.Equal(
                "Page=100&Count=300",
                System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Returns_DefaultValues_When_No_Params()
        {
            var actual = _testObject.ConvertBaseOptionsToQueryString(new SupplierRequestOptions());
            Assert.Equal("Page=1&Count=100", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Maps_Provided_Fields_And_Defaults()
        {
            var options = new SupplierRequestOptions
            {
                Count = 300,
                StatusCode = "active",
                SupplierGroup = "PMWEB"
            };

            var actual = _testObject.ConvertBaseOptionsToQueryString(options);

            Assert.Equal(
                "Page=1&Count=300",
                System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Does_Not_Reuse_Previous_Data()
        {
            var options = new SupplierRequestOptions
            {
                Count = 300,
                StatusCode = "active",
                SupplierGroup = "PMWEB"
            };

            var actual1 = _testObject.ConvertBaseOptionsToQueryString(options);
            var actual2 = _testObject.ConvertBaseOptionsToQueryString(options);

            Assert.Equal(
                "Page=1&Count=300",
                System.Web.HttpUtility.UrlDecode(actual1));
            Assert.Equal(
                "Page=1&Count=300",
                System.Web.HttpUtility.UrlDecode(actual2));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Maps_AllNonSupplierSpecificFields_ToQueryString()
        {
            var options = new BaseRequestOptions()
            {
                Page = 100,
                Count = 300,
                EntryDate = new DateTimeOffset(2019, 1, 1, 1, 1, 1, TimeSpan.Zero)
            };

            var actual = _testObject.ConvertBaseOptionsToQueryString(options);

            Assert.Equal(
                "Entry_Date=2019-01-01T01:01:01Z&Page=100&Count=300",
                System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertWorkerOptionsToQueryString_Maps_Provided_Fields_And_Defaults()
        {
            var options = new WorkerRequestOptions
            {
                DeltaFrom = new DateTimeOffset(2019, 1, 1, 1, 1, 1, TimeSpan.Zero),
                DeltaTo = new DateTimeOffset(2019, 1, 1, 1, 1, 1, TimeSpan.Zero),
                Count = 300,
                EntryDate = new DateTimeOffset(2019, 1, 1, 1, 1, 1, TimeSpan.Zero)
            };

            var actual = _testObject.ConvertBaseOptionsToQueryString(options);

            Assert.Equal(
                "Entry_Date=2019-01-01T01:01:01Z&Page=1&Count=300",
                System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertWorkerOptionsToQueryString_Returns_DefaultValues_When_No_Params()
        {
            var actual = _testObject.ConvertBaseOptionsToQueryString(new WorkerRequestOptions());
            Assert.Equal("Page=1&Count=100", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Theory]
        [InlineData("EntryDate", "Entry_Date")] // With JsonPropertyAttribute
        [InlineData("Page", "Page")] // Without JsonPropertyAttribute
        public void NameFromJsonProperty_Returns_Default_When_No_Attribute_Exists(string propertyName, string expected)
        {
            var options = new BaseRequestOptions();

            var actual = options.NameFromJsonProperty(propertyName);

            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("EnteryDate")] // Misspelled
        [InlineData("InvalidProperty")] // Completely invalid
        public void NameFromJsonProperty_Throws_ArgumentException_With_InvalidPropertyName(string propertyName)
        {
            var options = new BaseRequestOptions();

            Assert.Throws<ArgumentException>(() => options.NameFromJsonProperty(propertyName));
        }

        [Theory]
        [InlineData("")] // Empty is same as null
        [InlineData(null)]
        public void NameFromJsonProperty_Throws_ArgumentNullException_With_NullPropertyName(string propertyName)
        {
            var options = new BaseRequestOptions();

            Assert.Throws<ArgumentNullException>(() => options.NameFromJsonProperty(propertyName));
        }
    }
}
