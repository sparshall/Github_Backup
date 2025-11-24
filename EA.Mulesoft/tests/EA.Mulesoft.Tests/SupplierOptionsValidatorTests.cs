using EA.Mulesoft.Models;
using Assert = Xunit.Assert;

namespace EA.Mulesoft.Tests
{
    public class SupplierOptionsValidatorTests
    {
        private readonly ISupplierOptionsValidator _testObject;

        public SupplierOptionsValidatorTests()
        {
            _testObject = new SupplierOptionsValidator();

            // willisj: This test is covered in the BaseValidatorTests.
            //_mockOptionsValidator.Setup(x => x.ValidateBaseOptions(It.IsAny<BaseRequestOptions>())).Returns(new List<string>());
        }

        [Fact]
        public void ValidateSupplierRequestOptions_Returns_EmptyList_When_No_Options_Provided()
        {
            Assert.Empty(_testObject.ValidateSupplierRequestOptions(new SupplierRequestOptions()));
        }

        [Fact]
        public void ValidateSupplierRequestOptions_Returns_Base_Errors()
        {
            var options = new SupplierRequestOptions
            {
                EntryDate = DateTime.Now.AddDays(1)
            };
            var baseErrors = new List<string>
            {
                BaseOptionsValidator.ENTRY_DATE_INVALID
            };

            var actual = _testObject.ValidateSupplierRequestOptions(options);

            Assert.Equal(baseErrors, actual);
            //CollectionAssert.AreEqual(baseErrors, actual.ToList());
        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        public void ValidateSupplierRequestOptions_Returns_Error_When_DUNSNumber_Field_Is_Invalid(string value)
        {
            var options = new SupplierRequestOptions
            {
                DUNSNumber = value
            };

            var actual = _testObject.ValidateSupplierRequestOptions(options);

            Assert.Equal(1, actual.Count);

            Assert.Equal(SupplierOptionsValidator.DUNSNUMBER_MISSING, actual.Last());
        }

        [Fact]
        public void IsSupplierIdValid_Returns_True_When_Has_Value()
        {
            Assert.True(_testObject.IsSupplierIdValid("some value"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void IsSupplierIdValid_Returns_False_When_Invalid(string value)
        {
            Assert.False(_testObject.IsSupplierIdValid(value));
        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        public void ValidateSupplierRequestOptions_Returns_Error_When_SupplierStatus_Field_Is_Invalid(string value)
        {
            var options = new SupplierRequestOptions
            {
                StatusCode = value
            };

            var actual = _testObject.ValidateSupplierRequestOptions(options);

            Assert.Equal(1, actual.Count);

            Assert.Equal(SupplierOptionsValidator.SUPPLIER_STATUS_MISSING, actual.Last());
        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        public void ValidateSupplierRequestOptions_Returns_Error_When_SupplierCategory_Field_Is_Invalid(string value)
        {
            var options = new SupplierRequestOptions
            {
                SupplierCategory = value
            };

            var actual = _testObject.ValidateSupplierRequestOptions(options);

            Assert.Equal(1, actual.Count);

            Assert.Equal(SupplierOptionsValidator.SUPPLIER_CATEGORY_MISSING, actual.Last());
        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        public void ValidateSupplierRequestOptions_Returns_Error_When_SupplierGroup_Field_Is_Invalid(string value)
        {
            var options = new SupplierRequestOptions
            {
                SupplierGroup = value
            };

            var actual = _testObject.ValidateSupplierRequestOptions(options);

            Assert.Equal(1, actual.Count);

            Assert.Equal(SupplierOptionsValidator.SUPPLIER_GROUP_MISSING, actual.Last());
        }
    }
}