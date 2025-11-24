using EA.PMWeb.Core.ViewModels;
using FluentValidation;

namespace EA.PMWeb.Core
{
    public class APPaymentViewModelValidator : AbstractValidator<APPaymentViewModel>
    {
        public APPaymentViewModelValidator()
        {
            RuleSet("AddAPPayment", () =>
            {
                RuleFor(x => x.ID).NotEmpty().WithMessage("ID is required.");
                RuleFor(x => x.ProjectNumber).NotEmpty().WithMessage("ProjectNumber is required.");
            });

            RuleSet("UpdateAPPayment", () =>
            {
                RuleFor(x => x.ID).NotEmpty().WithMessage("ID is required.");
                RuleFor(x => x.ProjectNumber).NotEmpty().WithMessage("ProjectNumber is required.");
            });
        }
    }
}