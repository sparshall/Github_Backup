using AutoMapper;
using EA.PMWeb.Core.Models.Companies.svc;
using EA.PMWeb.Core.ViewModels;
using EA.PMWeb.Core.ViewModels.Commitments.svc;
using EA.PMWeb.Core.Models.Commitments.svc;
using EA.PMWeb.Core.Models.CostCode.svc;
using EA.PMWeb.Core.ViewModels.CostCode.svc;
using EA.PMWeb.ViewModels.MiscellaneousInvoices.svc;
using EA.PMWeb.Models.MiscellaneousInvoices.svc;
using EA.PMWeb.Models.ProgressInvoices.svc;
using EA.PMWeb.ViewModels.ProgressInvoices.svc;
using EA.PMWeb.Core.Models.ApPayments.svc;
using EA.PMWeb.Core.Models.JournalEntries.svc;
using EA.PMWeb.Core.Models.Location.svc;
using EA.PMWeb.Core.ViewModels.Location.svc;

namespace EA.PMWeb.Core.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Address, AddressViewModel>().ReverseMap();
            CreateMap<Contact, ContactViewModel>().ReverseMap();
            CreateMap<Department, DepartmentViewModel>().ReverseMap();
            CreateMap<Insurance, InsuranceViewModel>().ReverseMap();
            CreateMap<Company, CompanyViewModel>().ReverseMap();
            CreateMap<CommitmentInfo,CommitmentInfoViewModel>().ReverseMap();
            CreateMap<CommitmentDetailInfo,CommitmentDetailInfoViewModel>().ReverseMap();
            CreateMap<CommitmentCOInfo,CommitmentCOInfoViewModel>().ReverseMap();
            CreateMap<CommitmentCODetailInfo, CommitmentCODetailInfoViewModel>().ReverseMap();
            CreateMap<CostCodeDetailFullInfo, CostCodeDetailFullInfoViewModel>().ReverseMap();
            CreateMap<CostCodeLevelDetailInfo, CostCodeLevelDetailInfoViewModel>().ReverseMap();
            CreateMap<CostCodeInfo, CostCodeInfoViewModel>().ReverseMap();
            CreateMap<CostCodeDetailsInfo, CostCodeDetailsInfoViewModel>().ReverseMap();
            CreateMap<CostCodeLevelsInfo, CostCodeLevelsInfoViewModel>().ReverseMap();
            CreateMap<CostCodeLevelDetail, CostCodeLevelDetailViewModel>().ReverseMap();
            CreateMap<MiscellaneousInvoiceDetail, MiscellaneousInvoiceDetailViewModel>().ReverseMap();
            CreateMap<MiscellaneousInvoice, MiscellaneousInvoiceViewModel>().ReverseMap();
            CreateMap<ProgressInvoiceDetail, ProgressInvoiceDetailViewModel>().ReverseMap();
            CreateMap<ProgressInvoice, ProgressInvoiceViewModel>().ReverseMap();
            CreateMap<APPayment, APPaymentViewModel>().ReverseMap();
            CreateMap<JournalEntry, JournalEntryViewModel>().ReverseMap();
            CreateMap<Journalentrydetailinfo, JournalEntryDetailViewModel>().ReverseMap();
            CreateMap<BuildingInfo, BuildingInfoViewModel>().ReverseMap();
            CreateMap<FloorInfo, FloorInfoViewModel>().ReverseMap();
        }
    }
}