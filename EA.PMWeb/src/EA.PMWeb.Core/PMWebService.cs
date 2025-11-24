using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using EA.PMWeb.Core.Models.ApPayments.svc;
using EA.PMWeb.Core.Models.Companies.svc;
using EA.PMWeb.Core.Models.JournalEntries.svc;
using EA.PMWeb.Core.Models.Location.svc;
using EA.PMWeb.Core.ViewModels;
using EA.PMWeb.Core.ViewModels.Commitments.svc;
using EA.PMWeb.Core.ViewModels.CostCode.svc;
using EA.PMWeb.Core.ViewModels.Location.svc;
using EA.PMWeb.ViewModels.MiscellaneousInvoices.svc;
using EA.PMWeb.ViewModels.ProgressInvoices.svc;

namespace EA.PMWeb.Core
{
    public interface IPMWebService
    {
        Task<CompanyViewModel> GetCompanyById(string companyId);

        Task<IList<ResultInfoViewModel>> AddCompanyAsync(CompanyViewModel companyViewModel);

        Task<IList<ResultInfoViewModel>> AddCompanyAddressesAsync(List<AddressViewModel> addressrd);

        Task<IList<ResultInfoViewModel>> UpdateCompany(CompanyViewModel companyViewModel);

        Task<IList<ResultInfoViewModel>> DeleteCompany(string id);

        Task<IList<CommitmentInfoViewModel>> GetCommitmentsByLastUpdateDateAsync(DateTime lastUpdateDate);

        Task<IList<CommitmentCOInfoViewModel>> GetCommitmentCOsByLastUpdateDateAsync(DateTime lastUpdateDate);

        Task<IList<CommitmentInfoViewModel>> GetCommitmentsByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status);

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

        Task<IList<ResultInfoViewModel>> AddBuildingAsync(BuildingInfoViewModel buildingViewModel);

        Task<IList<ResultInfoViewModel>> UpdateBuildingsAsync(BuildingInfoViewModel buildingViewModel);

        Task<FloorInfoViewModel> GetFloorById(string floorId);

        Task<IList<ResultInfoViewModel>> AddFloorsAsync(FloorInfoViewModel floorViewModel);

        Task<IList<ResultInfoViewModel>> UpdateFloorsAsync(FloorInfoViewModel floorViewModel);

        Task<bool> CheckAPPaymentServiceAlive();

        Task<bool> CheckJournalEntriesServiceAlive();

        Task<bool> CheckBuildingServiceAlive();

        Task<bool> CheckFloorServiceAlive();
    }

    public class PMWebService : IPMWebService
    {
        private readonly IPMWebClientWrapper _pmWebClientWrapper;
        private readonly IMapper _mapper;
        private readonly ILoggerWrapper _logger;

        public PMWebService(ILoggerWrapper logger, IPMWebClientWrapper pmWebClientWrapper, IMapper mapper)
        {
            _pmWebClientWrapper = pmWebClientWrapper;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IList<ResultInfoViewModel>> AddCompanyAsync(CompanyViewModel companyViewModel)
        {
            try
            {
                var company = _mapper.Map<Company>(companyViewModel);
                var result = await _pmWebClientWrapper.AddCompanyAsync(company);
                var resultVM = _mapper.Map<IList<ResultInfoViewModel>>(result);
                return resultVM;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to add company", e);
                return null;
            }
        }

        public async Task<CompanyViewModel> GetCompanyById(string companyId)
        {
            try
            {
                var result = await _pmWebClientWrapper.GetCompanyByIdAsync(companyId);
                var mapToViewModel = _mapper.Map<CompanyViewModel>(result.Company.FirstOrDefault());
                _logger.Information("Successfully retrieved Company From PMWeb");
                return mapToViewModel;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to get company from PMWeb", e);
                return null;
            }
        }

        public async Task<IList<ResultInfoViewModel>> UpdateCompany(CompanyViewModel companyViewModel)
        {
            try
            {
                var mappedCompany = _mapper.Map<Company>(companyViewModel);
                var returnInfo = new ResultInfoViewModel();
                var resultInfoViewModels = await _pmWebClientWrapper.UpdateCompany(mappedCompany);
                _logger.Information("Successfully sent company update to PMWeb");

                return resultInfoViewModels;
            }
            catch (Exception e)
            {
                var message = $"Update Failed for CompanyId: {companyViewModel.CompanyID}";
                _logger.Fatal(message, e);
                return null;
            }
        }

        public async Task<IList<ResultInfoViewModel>> DeleteCompany(string id)
        {
            try
            {
                var responseFromWrapper = _pmWebClientWrapper.GetCompanyByIdAsync(id);
                var company = responseFromWrapper.Result.Company.First();
                company.IsActive = false;
                return await _pmWebClientWrapper.UpdateCompany(company);
            }
            catch (Exception e)
            {
                _logger.Fatal("Unknown Company Id", e);
                return null;
            }
        }

        public async Task<IList<ResultInfoViewModel>> AddCompanyAddressesAsync(List<AddressViewModel> addressVMs)
        {
            try
            {
                var addresses = _mapper.Map<List<Address>>(addressVMs);
                var result = await _pmWebClientWrapper.AddCompanyAddressesAsync(addresses);
                var resultVM = _mapper.Map<List<ResultInfoViewModel>>(result);
                return resultVM;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to add addresses for company", e);
                return null;
            }

        }

        #region Commitment

        public async Task<IList<CommitmentInfoViewModel>> GetCommitmentsByLastUpdateDateAsync(DateTime lastUpdateDate)
        {
            var result = await _pmWebClientWrapper.GetCommitmentsByLastUpdateDateAsync(lastUpdateDate);
            _logger.Information("Successfully retrieved Commitments From PMWeb");
            var mappedResults = _mapper.Map<IList<CommitmentInfoViewModel>>(result);
            _logger.Information("Successfully mapped Commitments From PMWeb");
            return mappedResults;
        }

        public async Task<IList<CommitmentInfoViewModel>> GetCommitmentsByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status)
        {
            var result = await _pmWebClientWrapper.GetCommitmentsByLastUpdateDateAndStatusAsync(lastUpdateDate, status);
            _logger.Information("Successfully retrieved Commitments From PMWeb");
            var mappedResults = _mapper.Map<IList<CommitmentInfoViewModel>>(result);
            _logger.Information("Successfully mapped Commitments From PMWeb");
            return mappedResults;

        }

        #endregion Commitment

        #region Change Orders

        public async Task<IList<CommitmentCOInfoViewModel>> GetCommitmentCOsByLastUpdateDateAsync(DateTime lastUpdateDate)
        {
            var result = await _pmWebClientWrapper.GetCommitmentCOsByLastUpdateDateAsync(lastUpdateDate);
            _logger.Information("Successfully retrieved CommitmentCOs From PMWeb");
            var mappedResults = _mapper.Map<IList<CommitmentCOInfoViewModel>>(result);
            _logger.Information("Successfully mapped CommitmentCOs From PMWeb");
            return mappedResults;
        }

        public async Task<IList<CommitmentCOInfoViewModel>> GetCommitmentCOsByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status)
        {
            var result = await _pmWebClientWrapper.GetCommitmentCOsByLastUpdateDateAndStatusAsync(lastUpdateDate, status);
            _logger.Information("Successfully retrieved CommitmentCOs From PMWeb");
            var mappedResults = _mapper.Map<IList<CommitmentCOInfoViewModel>>(result);
            _logger.Information("Successfully mapped CommitmentCOs From PMWeb");
            return mappedResults;

        }

        #endregion Change Orders

        #region Cost Codes

        public async Task<CostCodeDetailFullInfoViewModel> GetCostCodeDetailFullInfoAsync(string projectNumber, string costCode)
        {
            var result = await _pmWebClientWrapper.GetCostCodeDetailFullInfoAsync(projectNumber, costCode);
            _logger.Information("Successfully retrieved CostCodeDetailFullInfo From PMWeb");
            var mappedResults = _mapper.Map<CostCodeDetailFullInfoViewModel>(result);
            _logger.Information("Successfully mapped CostCodeDetailFullInfoViewModel From PMWeb");
            return mappedResults;
        }

        public async Task<CostCodeInfoViewModel> GetCostCodeByProjectNumberAsync(string projectNumber)
        {
            var result = await _pmWebClientWrapper.GetCostCodeByProjectNumberAsync(projectNumber);
            _logger.Information("Successfully retrieved CostCodeInfo From PMWeb");
            var mappedResults = _mapper.Map<CostCodeInfoViewModel>(result);
            _logger.Information("Successfully mapped CostCodeInfoViewModel From PMWeb");
            return mappedResults;
        }

        #endregion Cost Codes

        #region MiscellaneousInvoices

        public async Task<IList<MiscellaneousInvoiceViewModel>> GetMiscellaneousInvoicesByLastUpdateDateAsync(DateTime lastUpdateDate)
        {
            var result = await _pmWebClientWrapper.GetMiscellaneousInvoicesByLastUpdateDateAsync(lastUpdateDate);
            _logger.Information("Successfully retrieved MiscellaneousInvoices From PMWeb");
            var mappedResults = _mapper.Map<IList<MiscellaneousInvoiceViewModel>>(result);
            _logger.Information("Successfully mapped MiscellaneousInvoices From PMWeb");
            return mappedResults;
        }

        public async Task<IList<MiscellaneousInvoiceViewModel>> GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status)
        {
            var result = await _pmWebClientWrapper.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, status);
            _logger.Information("Successfully retrieved MiscellaneousInvoices From PMWeb");
            var mappedResults = _mapper.Map<IList<MiscellaneousInvoiceViewModel>>(result);
            _logger.Information("Successfully mapped MiscellaneousInvoices From PMWeb");
            return mappedResults;
        }

        public async Task<MiscellaneousInvoiceViewModel> GetMiscellaneousByIdAsync(int miscId)
        {
            var result = await _pmWebClientWrapper.GetMiscellaneousByIdAsync(miscId);
            _logger.Information("Successfully retrieved MiscellaneousInvoices From PMWeb");
            var mappedResults = _mapper.Map<MiscellaneousInvoiceViewModel>(result);
            _logger.Information("Successfully mapped MiscellaneousInvoices From PMWeb");
            return mappedResults;
        }

        #endregion MiscellaneousInvoices

        #region ProgressInvoices

        public async Task<IList<ProgressInvoiceViewModel>> GetProgressInvoicesByLastUpdateDateAsync(DateTime lastUpdateDate)
        {
            var result = await _pmWebClientWrapper.GetProgressInvoicesByLastUpdateDateAsync(lastUpdateDate);
            _logger.Information("Successfully retrieved ProgressInvoices From PMWeb");
            var mappedResults = _mapper.Map<IList<ProgressInvoiceViewModel>>(result);
            _logger.Information("Successfully mapped ProgressInvoices From PMWeb");
            return mappedResults;
        }

        public async Task<IList<ProgressInvoiceViewModel>> GetProgressInvoicesByLastUpdateDateAndStatusAsync(DateTime lastUpdateDate, string status)
        {
            var result = await _pmWebClientWrapper.GetProgressInvoicesByLastUpdateDateAndStatusAsync(lastUpdateDate, status);
            _logger.Information("Successfully retrieved ProgressInvoices From PMWeb");
            var mappedResults = _mapper.Map<IList<ProgressInvoiceViewModel>>(result);
            _logger.Information("Successfully mapped ProgressInvoices From PMWeb");
            return mappedResults;

        }

        public async Task<ProgressInvoiceViewModel> GetProgressInvoiceByIdAsync(int progressInvoiceId)
        {
            var result = await _pmWebClientWrapper.GetProgressInvoiceByIdAsync(progressInvoiceId);
            _logger.Information("Successfully retrieved ProgressInvoices From PMWeb");
            var mappedResults = _mapper.Map<ProgressInvoiceViewModel>(result);
            _logger.Information("Successfully mapped ProgressInvoices From PMWeb");
            return mappedResults;

        }

        #endregion ProgressInvoices

        #region Payment

        public async Task<APPaymentViewModel> GetAPPaymentById(string aPPaymentId, string referenceId = null)
        {
            try
            {
                var result = await _pmWebClientWrapper.GetAPPaymentByIdAsync(aPPaymentId, referenceId);

                var paymentResult = result.APPayments?.FirstOrDefault(x =>
                                                                        string.Equals(x.ID, aPPaymentId, StringComparison.OrdinalIgnoreCase) &&
                                                                        string.Equals(x.Reference, referenceId ?? x.Reference, StringComparison.OrdinalIgnoreCase)
                                                                    );
                if (paymentResult == null)
                {
                    return null;
                }

                var mapToViewModel = _mapper.Map<APPaymentViewModel>(paymentResult);
                _logger.Information($"Successfully retrieved APPayment (ID: {mapToViewModel.ID}, Reference: {mapToViewModel.Reference}) from PMWeb");
                return mapToViewModel;
            }
            catch (Exception e)
            {
                _logger.Information($"Failed to get APPayment from PMWeb: {e.Message}");
                return null;
            }
        }

        public async Task<IList<ResultInfoViewModel>> AddAPPaymentAsync(APPaymentViewModel aPPaymentViewModel)
        {
            try
            {
                var aPPayment = _mapper.Map<APPayment>(aPPaymentViewModel);
                var result = await _pmWebClientWrapper.AddAPPaymentAsync(aPPayment);
                var resultVM = _mapper.Map<IList<ResultInfoViewModel>>(result);
                return resultVM;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to add APPayment", e);
                return null;
            }
        }

        public async Task<IList<ResultInfoViewModel>> UpdateAPPaymentAsync(APPaymentViewModel aPPaymentViewModel)
        {
            try
            {
                var aPPayment = _mapper.Map<APPayment>(aPPaymentViewModel);
                var result = await _pmWebClientWrapper.UpdateAPPaymentAsync(aPPayment);
                var resultVM = _mapper.Map<IList<ResultInfoViewModel>>(result);
                return resultVM;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to update APPayment", e);
                return null;
            }
        }

        public async Task<bool> CheckAPPaymentServiceAlive()
        {
            return await _pmWebClientWrapper.CheckAPPaymentServiceAlive();
        }

        #endregion

        #region Journal Entry

        public async Task<JournalEntryViewModel> GetJournalEntryById(string journalLineWid)
        {
            try
            {
                var result = await _pmWebClientWrapper.GetJournalEntryByIdAsync(journalLineWid);
                var mapToViewModel = _mapper.Map<JournalEntryViewModel>(result.JournalEntries.FirstOrDefault());
                _logger.Information("Successfully retrieved Journals Entry From PMWeb");
                return mapToViewModel;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to get Journals Entry from PMWeb", e);
                return null;
            }
        }

        public async Task<IList<ResultInfoViewModel>> AddJournalEntriesAsync(JournalEntryViewModel journalViewModel)
        {
            try
            {
                var journal = _mapper.Map<JournalEntry>(journalViewModel);
                var result = await _pmWebClientWrapper.AddJournalEntriesAsync(journal);
                var resultVM = _mapper.Map<IList<ResultInfoViewModel>>(result);
                return resultVM;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to add Journals Entry", e);
                return null;
            }
        }

        public async Task<IList<ResultInfoViewModel>> UpdateJournalEntriesAsync(JournalEntryViewModel journalViewModel)
        {
            try
            {
                var journal = _mapper.Map<JournalEntry>(journalViewModel);
                var result = await _pmWebClientWrapper.UpdateJournalEntriesAsync(journal);
                var resultVM = _mapper.Map<IList<ResultInfoViewModel>>(result);
                return resultVM;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to update Journals Entry", e);
                return null;
            }
        }

        #endregion

        public async Task<bool> CheckJournalEntriesServiceAlive()
        {
            return await _pmWebClientWrapper.CheckJournalEntriesServiceAlive();
        }

        #region Building Entry

        public async Task<BuildingInfoViewModel> GetBuildingById(string buildingId)
        {
            try
            {
                var result = await _pmWebClientWrapper.GetBuildingsAsync(buildingId);
                var mapToViewModel = _mapper.Map<BuildingInfoViewModel>(result.BuildingInfos.FirstOrDefault());
                _logger.Information("Successfully retrieved Building Entries From PMWeb");
                return mapToViewModel;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to get Buildings Entry from PMWeb", e);
                return null;
            }
        }

        public async Task<IList<ResultInfoViewModel>> AddBuildingAsync(BuildingInfoViewModel buildingViewModel)
        {
            try
            {
                var building = _mapper.Map<BuildingInfo>(buildingViewModel);
                var result = await _pmWebClientWrapper.AddBuildingsAsync(building);
                var resultVM = _mapper.Map<IList<ResultInfoViewModel>>(result);
                return resultVM;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to add Building Entry", e);
                return null;
            }
        }

        public async Task<IList<ResultInfoViewModel>> UpdateBuildingsAsync(BuildingInfoViewModel buildingViewModel)
        {
            try
            {
                var building = _mapper.Map<BuildingInfo>(buildingViewModel);
                var result = await _pmWebClientWrapper.UpdateBuildingsAsync(building);
                var resultVM = _mapper.Map<IList<ResultInfoViewModel>>(result);
                return resultVM;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to update Building Entry", e);
                return null;
            }
        }

        public async Task<bool> CheckBuildingServiceAlive()
        {
            return await _pmWebClientWrapper.CheckBuildingServiceAlive();
        }

        #endregion

        #region Floor Entry

        public async Task<FloorInfoViewModel> GetFloorById(string floorId)
        {
            try
            {
                var result = await _pmWebClientWrapper.GetFloorsAsync(floorId);
                var mapToViewModel = _mapper.Map<FloorInfoViewModel>(result.FloorInfos.FirstOrDefault());
                _logger.Information("Successfully retrieved Floors Entries From PMWeb");
                return mapToViewModel;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to get Floors Entry from PMWeb", e);
                return null;
            }
        }

        public async Task<IList<ResultInfoViewModel>> AddFloorsAsync(FloorInfoViewModel floorViewModel)
        {
            try
            {
                var floor = _mapper.Map<FloorInfo>(floorViewModel);
                var result = await _pmWebClientWrapper.AddFloorsAsync(floor);
                var resultVM = _mapper.Map<IList<ResultInfoViewModel>>(result);
                return resultVM;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to add Floor Entry", e);
                return null;
            }
        }

        public async Task<IList<ResultInfoViewModel>> UpdateFloorsAsync(FloorInfoViewModel floorViewModel)
        {
            try
            {
                var floor = _mapper.Map<FloorInfo>(floorViewModel);
                var result = await _pmWebClientWrapper.UpdateFloorsAsync(floor);
                var resultVM = _mapper.Map<IList<ResultInfoViewModel>>(result);
                return resultVM;
            }
            catch (Exception e)
            {
                _logger.Fatal("Failed to update Floor Entry", e);
                return null;
            }
        }

        public async Task<bool> CheckFloorServiceAlive()
        {
            return await _pmWebClientWrapper.CheckFloorServiceAlive();
        }

        #endregion
    }
}
