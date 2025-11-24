using EA.PMWeb.Core.ViewModels;
using FluentValidation;
using System;


namespace EA.PMWeb.Core
{
    public class JournalEntryViewModelValidator : AbstractValidator<JournalEntryViewModel>
    {
        public JournalEntryViewModelValidator()
        {
            RuleSet("AddJournalEntry", () =>
            {
                // RuleFor(x => x.SystemId).NotEmpty().WithMessage("SystemId is required.");
                RuleFor(x => x.ProjectNumber).NotEmpty().WithMessage("ProjectNumber is required.");
            });

            RuleSet("UpdateJournalEntry", () =>
            {
               // RuleFor(x => x.SystemId).NotEmpty().WithMessage("SystemId is required.");
                RuleFor(x => x.ProjectNumber).NotEmpty().WithMessage("ProjectNumber is required.");
            });
        }
    }
}
