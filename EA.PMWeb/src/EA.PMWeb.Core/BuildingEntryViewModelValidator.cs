using EA.PMWeb.Core.ViewModels.Location.svc;
using FluentValidation;


namespace EA.PMWeb.Core
{
    public class BuildingEntryViewModelValidator : AbstractValidator<BuildingInfoViewModel>
    {
        public BuildingEntryViewModelValidator()
        {
            RuleSet("AddBuildingEntry", () =>
            {
                RuleFor(x => x.Code).NotEmpty().WithMessage("Code is required.");
            });

            RuleSet("UpdateBuildingEntry", () =>
            {
                RuleFor(x => x.Code).NotEmpty().WithMessage("Code is required.");
            });
        }
    }
}
