using System;
using System.Collections.Generic;
using System.Text;

namespace EA.PMWeb.Models.ProgressInvoices.svc
{
    public class ProgressInvoice
    {
        public string BillingTerms { get; set; }
        public string Category { get; set; }
        public string ClientId { get; set; }
        public string Comment { get; set; }
        public string Contact { get; set; }
        public string CostPeriod { get; set; }
        public string CurrencyCode { get; set; }
        public string Description { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime? InvoiceDueDate { get; set; }
        public string InvoiceType { get; set; }
        public bool IsUseUnit { get; set; }
        public bool PaidInFull { get; set; }
        public List<ProgressInvoiceDetail> ProgressInvoiceDetail { get; set; }
        public string RecordNumber { get; set; }
        public string Reference { get; set; }
        public int RevisionNumber { get; set; }
        public bool Signed { get; set; }
        public string Status { get; set; }
        public int SystemId { get; set; }
        public decimal _ApprovedChanges { get; set; }
        public decimal _BalToFinish { get; set; }
        public string _Commitment { get; set; }
        public int _CommitmentId { get; set; }
        public string _CompanyCode { get; set; }
        public string _CompanyName { get; set; }
        public DateTime _CreateDate { get; set; }
        public string _CurrencyName { get; set; }
        public decimal _CurrentPaymentDue { get; set; }
        public decimal _EarnedLessRetainage { get; set; }
        public int _InvoiceNumber { get; set; }
        public decimal _Invoiced { get; set; }
        public bool _IsProjectActive { get; set; }
        public bool _IsVoided { get; set; }
        public string _LastUpdateBy { get; set; }
        public DateTime _LastUpdateDate { get; set; }
        public decimal _LessPriorInvoices { get; set; }
        public decimal _OpenBalance { get; set; }
        public decimal _OriginalValue { get; set; }
        public decimal _PaymentsApplied { get; set; }
        public string _ProjectName { get; set; }
        public string _ProjectNumber { get; set; }
        public decimal _Retained { get; set; }
        public decimal _RevisedValue { get; set; }
        public decimal _UnappliedPaymentsAvailable { get; set; }
    }

    public class ProgressInvoiceDetail
    {
        public string AssignedToCode { get; set; }
        public string CCONumber { get; set; }
        public string ClientId { get; set; }
        public string CostType { get; set; }
        public string CurrencyCode { get; set; }
        public decimal CurrentInvoice { get; set; }
        public decimal CurrentQuantity { get; set; }
        public string Field1 { get; set; }
        public string Field10 { get; set; }
        public string Field2 { get; set; }
        public string Field3 { get; set; }
        public string Field4 { get; set; }
        public string Field5 { get; set; }
        public string Field6 { get; set; }
        public string Field7 { get; set; }
        public string Field8 { get; set; }
        public string Field9 { get; set; }
        public string Notes { get; set; }
        public string PhaseName { get; set; }
        public int ProgressInvoiceSystemId { get; set; }
        public string ProjectLocationName { get; set; }
        public int ReqCodeId { get; set; }
        public string ReqCodeType { get; set; }
        public int SystemId { get; set; }
        public string TaskName { get; set; }
        public decimal TotalMaterialsRetainAmount { get; set; }
        public decimal TotalServicesRetainAmount { get; set; }
        public decimal TotalStoredMaterial { get; set; }
        public string WBSCode { get; set; }
        public decimal _Adjustment1 { get; set; }
        public decimal _Adjustment2 { get; set; }
        public string _AssignedToName { get; set; }
        public decimal _BalanceToInvoice { get; set; }
        public int _ChangeEventDetailId { get; set; }
        public int _CommitmentCODetailId { get; set; }
        public int _CommitmentDetailId { get; set; }
        public string _CostCode { get; set; }
        public string _CostCodeDescription { get; set; }
        public string _CurrencyName { get; set; }
        public decimal _CurrentMaterialsRetainAmount { get; set; }
        public decimal _CurrentServicesRetainAmount { get; set; }
        public decimal _CurrentStoredMaterial { get; set; }
        public decimal _CurrentTotalDue { get; set; }
        public string _Description { get; set; }
        public decimal _Funded { get; set; }
        public int _LineNumber { get; set; }
        public decimal _PercentageComplete { get; set; }
        public decimal _PercentageMaterialsRetain { get; set; }
        public decimal _PercentageServicesRetain { get; set; }
        public string _PhaseDescription { get; set; }
        public string _PostAs { get; set; }
        public decimal _PriorInvoices { get; set; }
        public decimal _PriorMaterialsRetainAmount { get; set; }
        public decimal _PriorQuantity { get; set; }
        public decimal _PriorServicesRetainAmount { get; set; }
        public decimal _PriorStoredMaterial { get; set; }
        public string _ProjectLocationDescription { get; set; }
        public string _ReqCodeName { get; set; }
        public decimal _ScheduledQuantity { get; set; }
        public decimal _ScheduledValue { get; set; }
        public decimal _Tax { get; set; }
        public decimal _TotalInvoiced { get; set; }
        public decimal _TotalQuantity { get; set; }
        public decimal _TotalRetained { get; set; }
        public decimal _TotalServices { get; set; }
        public decimal _TotalThisInvoice { get; set; }
        public string _UOM { get; set; }
        public decimal _UnitCost { get; set; }
        public string _WBSDescription { get; set; }
    }
}
