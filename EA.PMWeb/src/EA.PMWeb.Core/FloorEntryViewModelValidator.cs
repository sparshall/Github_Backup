using EA.PMWeb.Core.ViewModels.Location.svc;
using FluentValidation;

namespace EA.PMWeb.Core
{
    public class FloorEntryViewModelValidator : AbstractValidator<FloorInfoViewModel>
    {

        public FloorEntryViewModelValidator()
        {
            RuleSet("AddFloorEntry", () =>
            {
                    RuleFor(x => x.FloorID).NotEmpty().WithMessage("FloorID is required.");
            });

            RuleSet("UpdateFloorEntry", () =>
            {
                    RuleFor(x => x.FloorID).NotEmpty().WithMessage("FloorID is required.");
            });
        }

    }
}
