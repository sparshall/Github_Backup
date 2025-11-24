using System.Text;
using EA.PMWeb.Core.ViewModels;
using EA.PMWeb.Core.ViewModels.Location.svc;
using FluentValidation;

namespace EA.PMWeb.Core
{
    public interface IPMWebRequestValidator
    {
        void ValidateCompanyId(string companyId);
        void ValidateUpdateCompanyViewModel(CompanyViewModel companyViewModel);
        void ValidateAddCompanyViewModel(CompanyViewModel companyViewModel);
        void ValidateAPPaymentId(string aPPaymentId);
        void ValidateAddAPPaymentViewModel(APPaymentViewModel aPPaymentViewModel);
        void ValidateUpdateAPPaymentViewModel(APPaymentViewModel aPPaymentViewModel);
        void ValidateJournalEntryId(string journalId);
        void ValidateAddJournalEntryViewModel(JournalEntryViewModel journalViewModel);
        void ValidateUpdateJournalEntryViewModel(JournalEntryViewModel journalViewModel);
        void ValidateBuildingEntryId(string buildingId);
        void ValidateAddBuildingEntryViewModel(BuildingInfoViewModel buildingViewModel);
        void ValidateUpdateBuildingEntryViewModel(BuildingInfoViewModel buildingViewModel);
        void ValidateGetFloorEntryId(string floorId);
        void ValidateAddFloorEntryViewModel(FloorInfoViewModel floorViewModel);
        void ValidateUpdateFloorEntryViewModel(FloorInfoViewModel floorViewModel);
    }

    public class IpmWebRequestValidator : IPMWebRequestValidator
    {
        private readonly IValidator<CompanyViewModel> _companyValidator;
        private readonly IValidator<APPaymentViewModel> _aPPaymentValidator;
        private readonly IValidator<JournalEntryViewModel> _journalValidator;
        private readonly IValidator<BuildingInfoViewModel> _buildingValidator;
        private readonly IValidator<FloorInfoViewModel> _floorValidator;
        public IpmWebRequestValidator(IValidator<CompanyViewModel> companyValidator, 
            IValidator<APPaymentViewModel> aPPaymentValidator, 
            IValidator<JournalEntryViewModel> journalValidator, 
            IValidator<BuildingInfoViewModel> buildingValidator,
            IValidator<FloorInfoViewModel> floorValidator)
        {
            _companyValidator = companyValidator;
            _aPPaymentValidator = aPPaymentValidator;
            _journalValidator = journalValidator;
            _buildingValidator = buildingValidator;
            _floorValidator = floorValidator;
        }

        public void ValidateCompanyId(string companyId)
        {
            if (string.IsNullOrWhiteSpace(companyId))
            {
                throw new PMWebValidationException("CompanyId cannot be null or empty");
            }
        }

        public void ValidateUpdateCompanyViewModel(CompanyViewModel companyViewModel)
        {
            var validationResult = _companyValidator.Validate(companyViewModel, ruleSet: "UpdateCompany");
            if (!validationResult.IsValid)
            {
                StringBuilder errorList = new StringBuilder();
                foreach (var validationResultError in validationResult.Errors)
                {
                    errorList.AppendLine(validationResultError.ErrorMessage);
                }
                throw new PMWebValidationException(errorList.ToString());
            }
        }

        public void ValidateAddCompanyViewModel(CompanyViewModel companyViewModel)
        {
            var validationResult = _companyValidator.Validate(companyViewModel, ruleSet: "AddCompany");
            if (!validationResult.IsValid)
            {
                StringBuilder errorList = new StringBuilder();
                foreach (var validationResultError in validationResult.Errors)
                {
                    errorList.AppendLine(validationResultError.ErrorMessage);
                }
                throw new PMWebValidationException(errorList.ToString());
            }
        }
        public void ValidateAPPaymentId(string aPPaymentId)
        {
            if (string.IsNullOrWhiteSpace(aPPaymentId))
            {
                throw new PMWebValidationException("APPaymentId cannot be null or empty");
            }
        }

        public void ValidateAddAPPaymentViewModel(APPaymentViewModel aPPaymentViewModel)
        {
            var validationResult = _aPPaymentValidator.Validate(aPPaymentViewModel, ruleSet: "AddAPPayment");
            if (!validationResult.IsValid)
            {
                StringBuilder errorList = new StringBuilder();
                foreach (var validationResultError in validationResult.Errors)
                {
                    errorList.AppendLine(validationResultError.ErrorMessage);
                }
                throw new PMWebValidationException(errorList.ToString());
            }
        }

        public void ValidateUpdateAPPaymentViewModel(APPaymentViewModel aPPaymentViewModel)
        {
            var validationResult = _aPPaymentValidator.Validate(aPPaymentViewModel, ruleSet: "UpdateAPPayment");
            if (!validationResult.IsValid)
            {
                StringBuilder errorList = new StringBuilder();
                foreach (var validationResultError in validationResult.Errors)
                {
                    errorList.AppendLine(validationResultError.ErrorMessage);
                }
                throw new PMWebValidationException(errorList.ToString());
            }
        }

        public void ValidateJournalEntryId(string journalId)
        {
            if (string.IsNullOrWhiteSpace(journalId))
            {
                throw new PMWebValidationException("JournalEntryId cannot be null or empty");
            }
        }

        public void ValidateAddJournalEntryViewModel(JournalEntryViewModel journalViewModel)
        {
            var validationResult = _journalValidator.Validate(journalViewModel, ruleSet: "AddJournal");
            if (!validationResult.IsValid)
            {
                StringBuilder errorList = new StringBuilder();
                foreach (var validationResultError in validationResult.Errors)
                {
                    errorList.AppendLine(validationResultError.ErrorMessage);
                }
                throw new PMWebValidationException(errorList.ToString());
            }
        }

        public void ValidateUpdateJournalEntryViewModel(JournalEntryViewModel journalViewModel)
        {
            var validationResult = _journalValidator.Validate(journalViewModel, ruleSet: "UpdateJournal");
            if (!validationResult.IsValid)
            {
                StringBuilder errorList = new StringBuilder();
                foreach (var validationResultError in validationResult.Errors)
                {
                    errorList.AppendLine(validationResultError.ErrorMessage);
                }
                throw new PMWebValidationException(errorList.ToString());
            }
        }

        public void ValidateBuildingEntryId(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                throw new PMWebValidationException("BuildingId cannot be null or empty");
            }
        }

        public void ValidateAddBuildingEntryViewModel(BuildingInfoViewModel buildingViewModel)
        {
            var validationResult = _buildingValidator.Validate(buildingViewModel, ruleSet: "AddBuilding");
            if (!validationResult.IsValid)
            {
                StringBuilder errorList = new StringBuilder();
                foreach (var validationResultError in validationResult.Errors)
                {
                    errorList.AppendLine(validationResultError.ErrorMessage);
                }
                throw new PMWebValidationException(errorList.ToString());
            }
        }

        public void ValidateUpdateBuildingEntryViewModel(BuildingInfoViewModel buildingViewModel)
        {
            var validationResult = _buildingValidator.Validate(buildingViewModel, ruleSet: "UpdateBuilding");
            if (!validationResult.IsValid)
            {
                StringBuilder errorList = new StringBuilder();
                foreach (var validationResultError in validationResult.Errors)
                {
                    errorList.AppendLine(validationResultError.ErrorMessage);
                }
                throw new PMWebValidationException(errorList.ToString());
            }
        }

        public void ValidateGetFloorEntryId(string floorId)
        {
            if (string.IsNullOrWhiteSpace(floorId))
            {
                throw new PMWebValidationException("floorId cannot be null or empty");
            }
        }

        public void ValidateAddFloorEntryViewModel(FloorInfoViewModel floorViewModel)
        {
            var validationResult = _floorValidator.Validate(floorViewModel, ruleSet: "AddFloor");
            if (!validationResult.IsValid)
            {
                StringBuilder errorList = new StringBuilder();
                foreach (var validationResultError in validationResult.Errors)
                {
                    errorList.AppendLine(validationResultError.ErrorMessage);
                }
                throw new PMWebValidationException(errorList.ToString());
            }
        }

        public void ValidateUpdateFloorEntryViewModel(FloorInfoViewModel floorViewModel)
        {
            var validationResult = _floorValidator.Validate(floorViewModel, ruleSet: "UpdateFloor");
            if (!validationResult.IsValid)
            {
                StringBuilder errorList = new StringBuilder();
                foreach (var validationResultError in validationResult.Errors)
                {
                    errorList.AppendLine(validationResultError.ErrorMessage);
                }
                throw new PMWebValidationException(errorList.ToString());
            }
        }
    }
}