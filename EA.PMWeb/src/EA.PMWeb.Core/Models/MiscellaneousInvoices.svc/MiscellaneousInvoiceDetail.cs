using System;
using System.Collections.Generic;
using System.Text;

namespace EA.PMWeb.Models.MiscellaneousInvoices.svc
{
    public class MiscellaneousInvoiceDetail
    {
        public string ClientId { get; set; }
        public string CostCode { get; set; }
        public string CostType { get; set; }
        public string CurrencyCode { get; set; }
        public string Description { get; set; }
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
        public decimal Funded { get; set; }
        public string FundingCode { get; set; }
        public string ManufacturerCode { get; set; }
        public string MfrNumber { get; set; }
        public int MiscInvoiceSystemId { get; set; }
        public string Notes { get; set; }
        public string PhaseName { get; set; }
        public string ProjectLocationName { get; set; }
        public string ProjectNumber { get; set; }
        public decimal Quantity { get; set; }
        public int ReqCodeId { get; set; }
        public string ReqCodeType { get; set; }
        public int SystemId { get; set; }
        public string UOM { get; set; }
        public decimal UnitCost { get; set; }
        public string WBSCode { get; set; }
        public decimal _Adjustment1 { get; set; }
        public decimal _Adjustment2 { get; set; }
        public string _CostCodeDescription { get; set; }
        public string _Currency { get; set; }
        public decimal _ExtCost { get; set; }
        public string _FundingRecord { get; set; }
        public string _ItemCode { get; set; }
        public string _LastUpdateBy { get; set; }
        public DateTimeOffset _LastUpdateDate { get; set; }
        public int _LineNumber { get; set; }
        public string _ManufacturerName { get; set; }
        public string _PhaseDescription { get; set; }
        public string _ProjectLocationDescription { get; set; }
        public string _ProjectName { get; set; }
        public string _ReqCodeName { get; set; }
        public decimal _Tax { get; set; }
        public decimal _TotalCost { get; set; }
        public string _WBSName { get; set; }
    }
}
