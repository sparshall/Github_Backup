using EA.PMWeb.Core.ViewModels;
using FluentValidation;

namespace EA.PMWeb.Core
{
    public class CompanyViewModelValidator : AbstractValidator<CompanyViewModel>
    {
        public CompanyViewModelValidator()
        {
            RuleSet("UpdateCompany", () =>
            {
                RuleFor(x => x.SystemId).NotEmpty().WithMessage("SystemId cannot be null.");
                RuleFor(x => x.Addresses).Must(x => x?.Count > 0).WithMessage("At least one address is required.");
                RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
                RuleFor(x => x.BillingTerms).NotEmpty().WithMessage("Billing Terms are required.");
                RuleFor(x => x.Type).NotEmpty().WithMessage("Status Code is required.");
            });

            RuleSet("AddCompany", () =>
            {
                RuleFor(x => x.Addresses).Must(x => x?.Count > 0).WithMessage("At least one address is required.");
                RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
                RuleFor(x => x.BillingTerms).NotEmpty().WithMessage("Billing Terms are required.");
                RuleFor(x => x.Type).NotEmpty().WithMessage("Status Code is required.");
            });
        }
    }
}