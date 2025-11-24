using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EA.PMWeb.Core.Models.Companies.svc;
using EA.PMWeb.Core.ViewModels;
using EA.PMWeb.Core.ViewModels.Commitments.svc;
using EA.PMWeb.Core.ViewModels.CostCode.svc;
using EA.PMWeb.Core.ViewModels.Location.svc;
using EA.PMWeb.ViewModels.MiscellaneousInvoices.svc;
using EA.PMWeb.ViewModels.ProgressInvoices.svc;

namespace EA.PMWeb.Core
{
    public interface IPMWebProvider
    {
        Task<CompanyViewModel> GetCompanyById(string companyId);

        Task<IList<ResultInfoViewModel>> AddCompanyAsync(CompanyViewModel companyViewModel);

        Task<IList<ResultInfoViewModel>> AddCompanyAddressesAsync(List<AddressViewModel> addresses);

        Task<IList<ResultInfoViewModel>> UpdateCompany(CompanyViewModel companyViewModel);

        Task<IList<ResultInfoViewModel>> DeleteCompanyAsync(string id);

        Task<IList<CommitmentInfoViewModel>> GetCommitmentsByLastUpdateDateAsync(DateTime lastUpdateDate);

        Task<IList<CommitmentInfoViewModel>> GetCommitmentsByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status);

        Task<IList<CommitmentCOInfoViewModel>> GetCommitmentCOsByLastUpdateDateAsync(DateTime lastUpdateDate);

        Task<IList<CommitmentCOInfoViewModel>> GetCommitmentCOsByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status);

        Task<CostCodeDetailFullInfoViewModel> GetCostCodeDetailFullInfoAsync(string projectNumber, string costCode);

        Task<CostCodeInfoViewModel> GetCostCodeByProjectNumberAsync(string projectNumber);

        Task<IList<MiscellaneousInvoiceViewModel>> GetMiscellaneousInvoicesByLastUpdateDateAsync(DateTime lastUpdateDate);

        Task<IList<MiscellaneousInvoiceViewModel>> GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status);

        Task<MiscellaneousInvoiceViewModel> GetMiscellaneousByIdAsync(int miscId);

        Task<IList<ProgressInvoiceViewModel>> GetProgressInvoicesByLastUpdateDateAsync(DateTime lastUpdateDate);

        Task<IList<ProgressInvoiceViewModel>> GetProgressInvoicesByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status);

        Task<ProgressInvoiceViewModel> GetProgressInvoiceByIdAsync(int progressInvoiceId);

        Task<APPaymentViewModel> GetAPPaymentById(string aPPaymentId, string referenceId = null);

        Task<IList<ResultInfoViewModel>> AddAPPaymentAsync(APPaymentViewModel aPPaymentViewModel);

        Task<IList<ResultInfoViewModel>> UpdateAPPaymentAsync(APPaymentViewModel aPPaymentViewModel);

        Task<JournalEntryViewModel> GetJournalEntryById(string journalLineWid);

        Task<IList<ResultInfoViewModel>> AddJournalEntriesAsync(JournalEntryViewModel journalViewModel);

        Task<IList<ResultInfoViewModel>> UpdateJournalEntriesAsync(JournalEntryViewModel journalViewModel);

        Task<BuildingInfoViewModel> GetBuildingById(string buildingId);

        Task<IList<ResultInfoViewModel>> AddBuildingEntriesAsync(BuildingInfoViewModel buildingViewModel);

        Task<IList<ResultInfoViewModel>> UpdateBuildingEntriesAsync(BuildingInfoViewModel buildingViewModel);

        Task<FloorInfoViewModel> GetFloorById(string floorId);

        Task<IList<ResultInfoViewModel>> AddFloorEntriesAsync(FloorInfoViewModel floorViewModel);

        Task<IList<ResultInfoViewModel>> UpdateFloorEntriesAsync(FloorInfoViewModel floorViewModel);

        Task<bool> CheckAPPaymentServiceAlive();

        Task<bool> CheckJournalEntriesServiceAlive();

        Task<bool> CheckBuildingServiceAlive();

        Task<bool> CheckFloorServiceAlive();
    }

    public class PMWebProvider : IPMWebProvider
    {
        private readonly IPMWebService _pmWebService;
        private readonly IPMWebRequestValidator _pmWebRequestValidator;

        public PMWebProvider(IPMWebService pmWebService, IPMWebRequestValidator pmWebRequestValidator)
        {
            _pmWebService = pmWebService;
            _pmWebRequestValidator = pmWebRequestValidator;
        }

        #region Company

        public async Task<CompanyViewModel> GetCompanyById(string companyId)
        {
            _pmWebRequestValidator.ValidateCompanyId(companyId);
            return await _pmWebService.GetCompanyById(companyId);
        }

        public async Task<IList<ResultInfoViewModel>> AddCompanyAsync(CompanyViewModel companyViewModel)
        {
            _pmWebRequestValidator.ValidateAddCompanyViewModel(companyViewModel);
            var result = await _pmWebService.AddCompanyAsync(companyViewModel);
            return result;
        }

        public async Task<IList<ResultInfoViewModel>> UpdateCompany(CompanyViewModel companyViewModel)
        {
            _pmWebRequestValidator.ValidateUpdateCompanyViewModel(companyViewModel);
            var resultInfoViewModel = await _pmWebService.UpdateCompany(companyViewModel);
            return resultInfoViewModel;
        }

        public async Task<IList<ResultInfoViewModel>> DeleteCompanyAsync(string id)
        {
            return await _pmWebService.DeleteCompany(id);
        }

        public async Task<IList<ResultInfoViewModel>> AddCompanyAddressesAsync(List<AddressViewModel> addresses)
        {
            return await _pmWebService.AddCompanyAddressesAsync(addresses);
        }

        #endregion Company

        #region Commitment

        public async Task<IList<CommitmentInfoViewModel>> GetCommitmentsByLastUpdateDateAsync(DateTime lastUpdateDate)
        {
            var result = await _pmWebService.GetCommitmentsByLastUpdateDateAsync(lastUpdateDate);
            return result;

        }

        public async Task<IList<CommitmentCOInfoViewModel>> GetCommitmentCOsByLastUpdateDateAsync(DateTime lastUpdateDate)
        {
            var result = await _pmWebService.GetCommitmentCOsByLastUpdateDateAsync(lastUpdateDate);
            return result;
        }

        public async Task<IList<CommitmentInfoViewModel>> GetCommitmentsByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status)
        {
            var result = await _pmWebService.GetCommitmentsByLastUpdateDateAndStatusAsync(lastUpdateDate, status);
            return result;

        }

        #endregion Commitment

        #region CommitmentCO

        public async Task<IList<CommitmentCOInfoViewModel>> GetCommitmentCOsByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status)
        {
            var result = await _pmWebService.GetCommitmentCOsByLastUpdateDateAndStatusAsync(lastUpdateDate, status);
            return result;
        }

        #endregion CommitmentCO

        #region Cost Code

        public async Task<CostCodeDetailFullInfoViewModel> GetCostCodeDetailFullInfoAsync(string projectNumber, string costCode)
        {
            var result = await _pmWebService.GetCostCodeDetailFullInfoAsync(projectNumber, costCode);
            return result;

        }

        public async Task<CostCodeInfoViewModel> GetCostCodeByProjectNumberAsync(string projectNumber)
        {
            var result = await _pmWebService.GetCostCodeByProjectNumberAsync(projectNumber);
            return result;
        }

        #endregion Cost Code

        #region MiscellaneousInvoices

        public async Task<IList<MiscellaneousInvoiceViewModel>> GetMiscellaneousInvoicesByLastUpdateDateAsync(DateTime lastUpdateDate)
        {
            var result = await _pmWebService.GetMiscellaneousInvoicesByLastUpdateDateAsync(lastUpdateDate);
            return result;

        }

        public async Task<IList<MiscellaneousInvoiceViewModel>> GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status)
        {
            var result = await _pmWebService.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, status);
            return result;

        }

        public async Task<MiscellaneousInvoiceViewModel> GetMiscellaneousByIdAsync(int miscId)
        {
            var result = await _pmWebService.GetMiscellaneousByIdAsync(miscId);
            return result;

        }

        #endregion MiscellaneousInvoices

        #region ProgressInvoices

        public async Task<IList<ProgressInvoiceViewModel>> GetProgressInvoicesByLastUpdateDateAsync(DateTime lastUpdateDate)
        {
            var result = await _pmWebService.GetProgressInvoicesByLastUpdateDateAsync(lastUpdateDate);
            return result;

        }

        public async Task<IList<ProgressInvoiceViewModel>> GetProgressInvoicesByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status)
        {
            var result = await _pmWebService.GetProgressInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, status);
            return result;

        }

        public async Task<ProgressInvoiceViewModel> GetProgressInvoiceByIdAsync(int progressInvoiceId)
        {
            var result = await _pmWebService.GetProgressInvoiceByIdAsync(progressInvoiceId);
            return result;

        }

        #endregion ProgressInvoices

        #region APPayment

        public async Task<APPaymentViewModel> GetAPPaymentById(string aPPaymentId, string referenceId = null)
        {
            _pmWebRequestValidator.ValidateAPPaymentId(aPPaymentId);
            return await _pmWebService.GetAPPaymentById(aPPaymentId, referenceId);
        }

        public async Task<IList<ResultInfoViewModel>> AddAPPaymentAsync(APPaymentViewModel aPPaymentViewModel)
        {
            _pmWebRequestValidator.ValidateAddAPPaymentViewModel(aPPaymentViewModel);
            var result = await _pmWebService.AddAPPaymentAsync(aPPaymentViewModel);
            return result;
        }

        public async Task<IList<ResultInfoViewModel>> UpdateAPPaymentAsync(APPaymentViewModel aPPaymentViewModel)
        {
            _pmWebRequestValidator.ValidateUpdateAPPaymentViewModel(aPPaymentViewModel);
            var result = await _pmWebService.UpdateAPPaymentAsync(aPPaymentViewModel);
            return result;
        }

        public async Task<bool> CheckAPPaymentServiceAlive()
        {
            return await _pmWebService.CheckAPPaymentServiceAlive();
        }

        #endregion

        #region JournalEntry

        public async Task<JournalEntryViewModel> GetJournalEntryById(string journalLineWid)
        {
            _pmWebRequestValidator.ValidateJournalEntryId(journalLineWid);
            return await _pmWebService.GetJournalEntryById(journalLineWid);
        }

        public async Task<IList<ResultInfoViewModel>> AddJournalEntriesAsync(JournalEntryViewModel journalViewModel)
        {
            _pmWebRequestValidator.ValidateAddJournalEntryViewModel(journalViewModel);
            var result = await _pmWebService.AddJournalEntriesAsync(journalViewModel);
            return result;
        }

        public async Task<IList<ResultInfoViewModel>> UpdateJournalEntriesAsync(JournalEntryViewModel journalViewModel)
        {
            _pmWebRequestValidator.ValidateUpdateJournalEntryViewModel(journalViewModel);
            var result = await _pmWebService.UpdateJournalEntriesAsync(journalViewModel);
            return result;
        }

        #endregion

        public async Task<bool> CheckJournalEntriesServiceAlive()
        {
            return await _pmWebService.CheckJournalEntriesServiceAlive();
        }

        #region BuildingEntry

        public async Task<BuildingInfoViewModel> GetBuildingById(string buildingId)
        {
            _pmWebRequestValidator.ValidateBuildingEntryId(buildingId);
            return await _pmWebService.GetBuildingById(buildingId);
        }

        public async Task<IList<ResultInfoViewModel>> AddBuildingEntriesAsync(BuildingInfoViewModel buildingViewModel)
        {
            _pmWebRequestValidator.ValidateAddBuildingEntryViewModel(buildingViewModel);
            var result = await _pmWebService.AddBuildingAsync(buildingViewModel);
            return result;
        }

        public async Task<IList<ResultInfoViewModel>> UpdateBuildingEntriesAsync(BuildingInfoViewModel buildingViewModel)
        {
            _pmWebRequestValidator.ValidateUpdateBuildingEntryViewModel(buildingViewModel);
            var result = await _pmWebService.UpdateBuildingsAsync(buildingViewModel);
            return result;
        }

        public async Task<bool> CheckBuildingServiceAlive()
        {
            return await _pmWebService.CheckBuildingServiceAlive();
        }

        #endregion

        #region FloorEntry

        public async Task<FloorInfoViewModel> GetFloorById(string floorId)
        {
            _pmWebRequestValidator.ValidateGetFloorEntryId(floorId);
            return await _pmWebService.GetFloorById(floorId);
        }

        public async Task<IList<ResultInfoViewModel>> AddFloorEntriesAsync(FloorInfoViewModel floorViewModel)
        {
            _pmWebRequestValidator.ValidateAddFloorEntryViewModel(floorViewModel);
            var result = await _pmWebService.AddFloorsAsync(floorViewModel);
            return result;
        }

        public async Task<IList<ResultInfoViewModel>> UpdateFloorEntriesAsync(FloorInfoViewModel floorViewModel)
        {
            _pmWebRequestValidator.ValidateUpdateFloorEntryViewModel(floorViewModel);
            var result = await _pmWebService.UpdateFloorsAsync(floorViewModel);
            return result;
        }

        public async Task<bool> CheckFloorServiceAlive()
        {
            return await _pmWebService.CheckFloorServiceAlive();
        }

        #endregion
    }
}
