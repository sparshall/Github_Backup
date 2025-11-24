using System;
using System.Linq;
using EA.Mulesoft.Models;
using Xunit;
using Assert = Xunit.Assert;

namespace EA.Mulesoft.Tests
{
    public class BaseValidatorTests
    {
        private readonly BaseOptionsValidator _testObject;

        public BaseValidatorTests()
        {
            _testObject = new BaseOptionsValidator();
        }

        [Fact]
        public void ValidateBaseOptions_Returns_Error_When_Entry_Date_Is_Future_Date()
        {
            var options = new BaseRequestOptions
            {
                EntryDate = DateTimeOffset.UtcNow.AddYears(2)
            };

            var actual = _testObject.ValidateBaseOptions(options);

            Assert.Equal(1, actual.Count);

            Assert.Equal(BaseOptionsValidator.ENTRY_DATE_INVALID, actual.First());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void ValidateBaseOptions_Returns_Error_When_Page_Field_Is_Invalid(int value)
        {
            var options = new BaseRequestOptions
            {
                Page = value
            };

            var actual = _testObject.ValidateBaseOptions(options);

            Assert.Equal(1, actual.Count);

            Assert.Equal(BaseOptionsValidator.PAGE_INVALID, actual.Last());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void ValidateBaseOptions_Returns_Error_When_Count_Field_Is_Invalid(int value)
        {
            var options = new BaseRequestOptions
            {
                Count = value
            };

            var actual = _testObject.ValidateBaseOptions(options);

            Assert.Equal(1, actual.Count);

            Assert.Equal(BaseOptionsValidator.COUNT_INVALID, actual.Last());
        }
    }
}
