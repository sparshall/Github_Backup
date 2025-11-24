using EA.Mulesoft.Models;


namespace EA.Mulesoft.Tests
{
    public class WorkerOptionsValidatorTests
    {
        private readonly IWorkerOptionsValidator _testObject;

        public WorkerOptionsValidatorTests()
        {
            _testObject = new WorkerOptionsValidator();
        }

        [Fact]
        public void ValidateWorkerRequestOptions_Returns_Base_Errors()
        {
            var options = new WorkerRequestOptions
            {
                DeltaFrom = DateTime.Now.AddDays(1),
                DeltaTo = DateTime.Now,
                EntryDate = DateTime.Now.AddDays(1)
            };
            var baseErrors = new List<string>
            {
                BaseOptionsValidator.ENTRY_DATE_INVALID,
                WorkerOptionsValidator.DELTA_RANGE_INVALID,
                WorkerOptionsValidator.DELTA_FROM_INVALID
            };

            var actual = _testObject.ValidateWorkerRequestOptions(options);

            Assert.Equal(baseErrors, actual);
            //CollectionAssert.AreEqual(baseErrors, actual.ToList());
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void ValidateWorkerRequestOptions_Appends_OrganizationId_To_Errors_List(string value)
        {
            var actual = _testObject.ValidateWorkerRequestOptions(new WorkerRequestOptions
            {
                OrganizationId = value
            });
            var errors = new List<string>
            {
                WorkerOptionsValidator.ORGANIZATION_ID_INVALID
            };
            Assert.Equal(errors, actual);
            //CollectionAssert.AreEqual(errors, actual.ToList());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("someValue")]
        public void ValidateWorkerRequestOptions_Does_Not_Add_OrganizationId_When_Valid(string value)
        {
            var actual = _testObject.ValidateWorkerRequestOptions(new WorkerRequestOptions
            {
                OrganizationId = value
            });
            var errors = new List<string>();

            Assert.Equal(errors, actual);
            //CollectionAssert.AreEqual(errors, actual.ToList());
        }
    }
}