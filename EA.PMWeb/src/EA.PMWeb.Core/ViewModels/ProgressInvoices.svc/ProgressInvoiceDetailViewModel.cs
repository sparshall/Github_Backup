using System;
using System.Collections.Generic;
using System.Text;

namespace EA.PMWeb.ViewModels.ProgressInvoices.svc
{
    public class ProgressInvoiceDetailViewModel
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
