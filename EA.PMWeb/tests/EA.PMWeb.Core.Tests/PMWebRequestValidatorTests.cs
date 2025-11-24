using System.Threading.Tasks;
using EA.PMWeb.Core.ViewModels;
using EA.PMWeb.Core.ViewModels.Location.svc;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Xunit;

namespace EA.PMWeb.Core.Tests
{
    public class PMWebRequestValidatorTests
    {
        private readonly Mock<IValidator<CompanyViewModel>> _companyVMValidator;
        private readonly Mock<IValidator<APPaymentViewModel>> _aPPaymentVMValidator;
        private readonly Mock<IValidator<JournalEntryViewModel>> _journalEntryVMValidator;
        private readonly Mock<IValidator<BuildingInfoViewModel>> _buildingEntryVMValidator;
        private readonly Mock<IValidator<FloorInfoViewModel>> _floorEntryVMValidator;
        private readonly IpmWebRequestValidator _testObject;

        public PMWebRequestValidatorTests()
        {
            _companyVMValidator = new Mock<IValidator<CompanyViewModel>>();
            _aPPaymentVMValidator = new Mock<IValidator<APPaymentViewModel>>();
            _journalEntryVMValidator = new Mock<IValidator<JournalEntryViewModel>>();
            _buildingEntryVMValidator = new Mock<IValidator<BuildingInfoViewModel>>();
            _floorEntryVMValidator = new Mock<IValidator<FloorInfoViewModel>>();
            _testObject = new IpmWebRequestValidator(_companyVMValidator.Object, _aPPaymentVMValidator.Object, _journalEntryVMValidator.Object, _buildingEntryVMValidator.Object, _floorEntryVMValidator.Object);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void ValidateCompanyIdAsync_Throws_Exception_When_CompanyId_IsNull(string input)
        {
             Assert.Throws<PMWebValidationException>(() => _testObject.ValidateCompanyId(input));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void ValidateCompanyIdAsync_Sets_Message_On_Exception(string input)
        {
            var thrownException =  Assert.Throws<PMWebValidationException>(() => _testObject.ValidateCompanyId(input));
            Assert.Equal("CompanyId cannot be null or empty", thrownException.Message);
        }

        [Theory]
        [InlineData("SystemId", "SystemId cannot be null.")]
        [InlineData("Addresses", "At least one address is required.")]
        [InlineData("Name", "Name is required.")]
        [InlineData("BillingTerms", "Billing Terms are required.")]
        [InlineData("IsActive", "Status Code is required.")]
        public void ValidateUpdateCompanyViewModel_Fails_When_Required_Fields_Are_NullOrEmpty(string propertyName, string message)
        {
            var companyViewModel = new CompanyViewModel();
            var validationResult = new ValidationResult { Errors = { new ValidationFailure(propertyName, message) } };
            _companyVMValidator.Setup(x => x.Validate(It.IsAny<ValidationContext>())).Returns(validationResult);

            var thrownException = Assert.Throws<PMWebValidationException>(() => _testObject.ValidateUpdateCompanyViewModel(companyViewModel));
            Assert.Contains(message, thrownException.Message);
        }

        [Theory]
        [InlineData("SystemId", "SystemId cannot be null.")]
        [InlineData("Addresses", "At least one address is required.")]
        [InlineData("Name", "Name is required.")]
        [InlineData("BillingTerms", "Billing Terms are required.")]
        [InlineData("Type", "Status Code is required.")]
        public void ValidateAddCompanyViewModel_Fails_When_Required_Fields_Are_NullOrEmpty(string propertyName, string message)
        {
            var companyViewModel = new CompanyViewModel();
            var validationResult = new ValidationResult { Errors = { new ValidationFailure(propertyName, message) } };
            _companyVMValidator.Setup(x => x.Validate(It.IsAny<ValidationContext>())).Returns(validationResult);

            var thrownException = Assert.Throws<PMWebValidationException>(() => _testObject.ValidateAddCompanyViewModel(companyViewModel));
            Assert.Contains(message, thrownException.Message);
        }

        [Theory]
        [InlineData("ID", "ID is required.")]
        [InlineData("ProjectNumber", "ProjectNumber is required.")]
        public void ValidateAddAPPaymentViewModel_Fails_When_Required_Fields_Are_NullOrEmpty(string propertyName, string message)
        {
            var aPPaymentViewModel = new APPaymentViewModel();
            var validationResult = new ValidationResult { Errors = { new ValidationFailure(propertyName, message) } };
            _aPPaymentVMValidator.Setup(x => x.Validate(It.IsAny<ValidationContext>())).Returns(validationResult);

            var thrownException = Assert.Throws<PMWebValidationException>(() => _testObject.ValidateAddAPPaymentViewModel(aPPaymentViewModel));
            Assert.Contains(message, thrownException.Message);
        }

        [Theory]
        [InlineData("ID", "ID is required.")]
        [InlineData("ProjectNumber", "ProjectNumber is required.")]
        public void ValidateUpdateAPPaymentViewModel_Fails_When_Required_Fields_Are_NullOrEmpty(string propertyName, string message)
        {
            var aPPaymentViewModel = new APPaymentViewModel();
            var validationResult = new ValidationResult { Errors = { new ValidationFailure(propertyName, message) } };
            _aPPaymentVMValidator.Setup(x => x.Validate(It.IsAny<ValidationContext>())).Returns(validationResult);

            var thrownException = Assert.Throws<PMWebValidationException>(() => _testObject.ValidateUpdateAPPaymentViewModel(aPPaymentViewModel));
            Assert.Contains(message, thrownException.Message);
        }

        [Theory]
        [InlineData("SystemId ", "SystemId  is required.")]
        [InlineData("ProjectNumber", "ProjectNumber is required.")]
        public void ValidateAddJournalEntryViewModel_Fails_When_Required_Fields_Are_NullOrEmpty(string propertyName, string message)
        {
            var journalViewModel = new JournalEntryViewModel();
            var validationResult = new ValidationResult { Errors = { new ValidationFailure(propertyName, message) } };
            _journalEntryVMValidator.Setup(x => x.Validate(It.IsAny<ValidationContext>())).Returns(validationResult);

            var thrownException = Assert.Throws<PMWebValidationException>(() => _testObject.ValidateAddJournalEntryViewModel(journalViewModel));
            Assert.Contains(message, thrownException.Message);
        }

        [Theory]
        [InlineData("SystemId ", "SystemId  is required.")]
        [InlineData("ProjectNumber", "ProjectNumber is required.")]
        public void ValidateUpdateJournalEntryViewModel_Fails_When_Required_Fields_Are_NullOrEmpty(string propertyName, string message)
        {
            var journalViewModel = new JournalEntryViewModel();
            var validationResult = new ValidationResult { Errors = { new ValidationFailure(propertyName, message) } };
            _journalEntryVMValidator.Setup(x => x.Validate(It.IsAny<ValidationContext>())).Returns(validationResult);

            var thrownException = Assert.Throws<PMWebValidationException>(() => _testObject.ValidateUpdateJournalEntryViewModel(journalViewModel));
            Assert.Contains(message, thrownException.Message);
        }

        //[Theory]
        //[InlineData("Code ", "Code  is required.")]
        //[InlineData("ProjectNumber", "ProjectNumber is required.")]
        //public void ValidateAddBuildingEntryViewModel_Fails_When_Required_Fields_Are_NullOrEmpty(string propertyName, string message)
        //{
        //    var buildingViewModel = new BuildingInfoViewModel();
        //    var validationResult = new ValidationResult { Errors = { new ValidationFailure(propertyName, message) } };
        //    _buildingEntryVMValidator.Setup(x => x.Validate(It.IsAny<ValidationContext>())).Returns(validationResult);

        //    var thrownException = Assert.Throws<PMWebValidationException>(() => _testObject.ValidateAddBuildingEntryViewModel(buildingViewModel));
        //    Assert.Contains(message, thrownException.Message);
        //}

        //[Theory]
        //[InlineData("Code ", "Code  is required.")]
        //[InlineData("ProjectNumber", "ProjectNumber is required.")]
        //public void ValidateUpdateBuildingEntryViewModel_Fails_When_Required_Fields_Are_NullOrEmpty(string propertyName, string message)
        //{
        //    var buildinglViewModel = new BuildingInfoViewModel();
        //    var validationResult = new ValidationResult { Errors = { new ValidationFailure(propertyName, message) } };
        //    _buildingEntryVMValidator.Setup(x => x.Validate(It.IsAny<ValidationContext>())).Returns(validationResult);

        //    var thrownException = Assert.Throws<PMWebValidationException>(() => _testObject.ValidateUpdateBuildingEntryViewModel(buildinglViewModel));
        //    Assert.Contains(message, thrownException.Message);
        //}

        //[Theory]
        //[InlineData("LocationId ", "LocationId  is required.")]
        //[InlineData("ProjectNumber", "ProjectNumber is required.")]
        //public void ValidateAddFloorEntryViewModel_Fails_When_Required_Fields_Are_NullOrEmpty(string propertyName, string message)
        //{
        //    var floorViewModel = new FloorInfoViewModel();
        //    var validationResult = new ValidationResult { Errors = { new ValidationFailure(propertyName, message) } };
        //    _buildingEntryVMValidator.Setup(x => x.Validate(It.IsAny<ValidationContext>())).Returns(validationResult);

        //    var thrownException = Assert.Throws<PMWebValidationException>(() => _testObject.ValidateAddFloorEntryViewModel(floorViewModel));
        //    Assert.Contains(message, thrownException.Message);
        //}

        //[Theory]
        //[InlineData("LocationId ", "LocationId  is required.")]
        //[InlineData("ProjectNumber", "ProjectNumber is required.")]
        //public void ValidateUpdateFloorEntryViewModel_Fails_When_Required_Fields_Are_NullOrEmpty(string propertyName, string message)
        //{
        //    var floorViewModel = new FloorInfoViewModel();
        //    var validationResult = new ValidationResult { Errors = { new ValidationFailure(propertyName, message) } };
        //    _buildingEntryVMValidator.Setup(x => x.Validate(It.IsAny<ValidationContext>())).Returns(validationResult);

        //    var thrownException = Assert.Throws<PMWebValidationException>(() => _testObject.ValidateUpdateFloorEntryViewModel(floorViewModel));
        //    Assert.Contains(message, thrownException.Message);
        //}
    }
}
