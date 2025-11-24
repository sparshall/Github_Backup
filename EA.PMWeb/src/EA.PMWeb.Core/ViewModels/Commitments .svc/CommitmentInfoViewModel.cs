using EA.PMWeb.Core.ViewModels.Commitments.svc;
using System;
using System.Collections.Generic;

namespace EA.PMWeb.Core.ViewModels.Commitments.svc
{
    public class CommitmentInfoViewModel
    {
        public bool AddMissingCompany { get; set; }
        public bool AllowOverBilling { get; set; }
        public string BillingTerms { get; set; }
        public string Category { get; set; }
        public string ClientId { get; set; }
        public List<CommitmentDetailInfoViewModel> CommitmentDetail { get; set; }
        public string CommitmentID { get; set; }
        public string CompanyCode { get; set; }
        public string CurrencyCode { get; set; }
        public int Days { get; set; }
        public string Description { get; set; }
        public DateTimeOffset? DueDate { get; set; }
        public DateTimeOffset? EffectiveDate { get; set; }
        public bool IsUseUnit { get; set; }
        public int PercentOfLineItem { get; set; }
        public decimal PercentOfRevisedValue { get; set; }
        public string ProjectNumber { get; set; }
        public string Reference { get; set; }
        public int RetentionOnServices { get; set; }
        public int RetentionOnStoredMaterials { get; set; }
        public int Revision { get; set; }
        public DateTimeOffset? ScheduledDeliveryDate { get; set; }
        public string ShipTo { get; set; }
        public string ShipVia { get; set; }
        public string Status { get; set; }
        public int SystemId { get; set; }
        public string Type { get; set; }
        public bool UpToLineItem { get; set; }
        public bool UpToRevisedValue { get; set; }
        public bool UseRevisedUnitsByDefault { get; set; }
        public decimal _ApprovedChanges { get; set; }
        public int _ApprovedChangesDays { get; set; }
        public decimal _BalanceDue { get; set; }
        public decimal _Billed { get; set; }
        public string _CompanyName { get; set; }
        public DateTimeOffset _CreateDate { get; set; }
        public int _CreatedUserId { get; set; }
        public string _CreatedUserName { get; set; }
        public string _CurrencyName { get; set; }
        public string _LastUpdateBy { get; set; }
        public DateTimeOffset _LastUpdateDate { get; set; }
        public decimal _OpenBalance { get; set; }
        public decimal _OriginalValue { get; set; }
        public int _OriginalValueDays { get; set; }
        public decimal _PaymentsApplied { get; set; }
        public decimal _PendingChanges { get; set; }
        public int _PendingChangesDays { get; set; }
        public string _ProcurementNumber { get; set; }
        public string _ProjectName { get; set; }
        public decimal _ProjectedValue { get; set; }
        public int _ProjectedValueDays { get; set; }
        public decimal _Retained { get; set; }
        public decimal _RevisedValue { get; set; }
        public int _RevisedValueDays { get; set; }
        public decimal _Unbilled { get; set; }

    }
}