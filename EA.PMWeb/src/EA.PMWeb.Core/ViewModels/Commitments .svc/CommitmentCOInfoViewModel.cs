using System;
using System.Collections.Generic;
using System.Text;

namespace EA.PMWeb.Core.ViewModels.Commitments.svc
{

    public class CommitmentCOInfoViewModel
    {
        public string AssignedToCode { get; set; }
        public string Category { get; set; }
        public string Cause { get; set; }
        public DateTimeOffset ChangeOrderDate { get; set; }
        public string ClientId { get; set; }
        public IList<CommitmentCODetailInfoViewModel> CommitmentCODetail { get; set; }
        public int CommitmentId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Days { get; set; }
        public string Description { get; set; }
        public DateTimeOffset EffectiveDate { get; set; }
        public bool IsUseUnit { get; set; }
        public string PostAs { get; set; }
        public string ProjectNumber { get; set; }
        public string RecordNumber { get; set; }
        public string Reference { get; set; }
        public string RequestedByCode { get; set; }
        public int Revision { get; set; }
        public string Status { get; set; }
        public int SystemId { get; set; }
        public string _AssignedToName { get; set; }
        public string _ChangeRequest { get; set; }
        public string _Commitment { get; set; }
        public string _CompanyCode { get; set; }
        public string _CompanyName { get; set; }
        public decimal _ContractToThisChange { get; set; }
        public decimal _ContractToThisChangeDays { get; set; }
        public DateTimeOffset _CreateDate { get; set; }
        public string _CurrencyName { get; set; }
        public string _LastUpdateBy { get; set; }
        public DateTimeOffset _LastUpdateDate { get; set; }
        public decimal _OriginalCommitmentAmount { get; set; }
        public decimal _OriginalCommitmentAmountDays { get; set; }
        public decimal _PriorApprovedChanges { get; set; }
        public decimal _PriorApprovedChangesDays { get; set; }
        public decimal _PriorRevisedContract { get; set; }
        public decimal _PriorRevisedContractDays { get; set; }
        public string _ProjectName { get; set; }
        public string _RequestedByName { get; set; }
        public decimal _TotalOfThisChange { get; set; }
        public decimal _TotalOfThisChangeDays { get; set; }
        public string _Type { get; set; }
    }

}
