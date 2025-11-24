using System;
using EA.PMWeb.Core.ViewModels;
using FluentValidation.TestHelper;
using Xunit;

namespace EA.PMWeb.Core.Tests
{
    public class CompanyViewModelValidatorTests
    {
        private readonly CompanyViewModelValidator _testObject;
        public CompanyViewModelValidatorTests()
        {
            _testObject = new CompanyViewModelValidator();
        }

        [Fact]
        public void CompanyViewModelValidation_Validates_UpdateCompany()
        {
            var companyViewModel = new CompanyViewModel()
            {
                SystemId = 0,
                Name = "",
                Addresses = null,
                BillingTerms = string.Empty,
                Type = null
            };

            _testObject.ShouldHaveValidationErrorFor(x => x.SystemId, companyViewModel, "UpdateCompany");
            _testObject.ShouldHaveValidationErrorFor(x => x.Addresses, companyViewModel, "UpdateCompany");
            _testObject.ShouldHaveValidationErrorFor(x => x.Name, companyViewModel, "UpdateCompany");
            _testObject.ShouldHaveValidationErrorFor(x => x.BillingTerms, companyViewModel, "UpdateCompany");
            _testObject.ShouldHaveValidationErrorFor(x => x.Type, companyViewModel, "UpdateCompany");
        }

        [Fact]
        public void CompanyViewModelValidation_Validates_AddCompany()
        {
            var companyViewModel = new CompanyViewModel()
            {
                SystemId = 0,
                Name = "",
                Addresses = null,
                BillingTerms = string.Empty,
                Type = null
            };

            _testObject.ShouldHaveValidationErrorFor(x => x.Addresses, companyViewModel, "AddCompany");
            _testObject.ShouldHaveValidationErrorFor(x => x.Name, companyViewModel, "AddCompany");
            _testObject.ShouldHaveValidationErrorFor(x => x.BillingTerms, companyViewModel, "AddCompany");
            _testObject.ShouldHaveValidationErrorFor(x => x.Type, companyViewModel, "AddCompany");
        }
    }
}
