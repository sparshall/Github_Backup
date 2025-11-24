using System;
using System.Collections.Generic;
using System.Text;

namespace EA.PMWeb.Core.ViewModels.Commitments.svc
{
    public class CommitmentCODetailInfoViewModel
    {
        public decimal Adjustment1 { get; set; }
        public decimal Adjustment2 { get; set; }
        public decimal AmountApproved { get; set; }
        public decimal AmountRequested { get; set; }
        public string AssignedToCode { get; set; }
        public string ClientId { get; set; }
        public int CommitmentCOSystemId { get; set; }
        public int CommitmentLineId { get; set; }
        public string CostCode { get; set; }
        public string CostType { get; set; }
        public string CurrencyCode { get; set; }
        public string Description { get; set; }
        public int DetailId { get; set; }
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
        public string Period { get; set; }
        public string PhaseName { get; set; }
        public string ProjectLocationName { get; set; }
        public decimal Quantity { get; set; }
        public int SystemId { get; set; }
        public decimal Tax { get; set; }
        public string UOM { get; set; }
        public decimal UnitCostApproved { get; set; }
        public decimal UnitCostRequested { get; set; }
        public string WBSCode { get; set; }
        public string _AssignedToName { get; set; }
        public string _CENumber { get; set; }
        public int _ChangeEventDetailId { get; set; }
        public string _ChangeRequestID { get; set; }
        public string _CommitmentLine { get; set; }
        public string _CostCodeDescription { get; set; }
        public string _CurrencyName { get; set; }
        public decimal _Funded { get; set; }
        public string _ItemCode { get; set; }
        public string _LastUpdateBy { get; set; }
        public DateTimeOffset? _LastUpdateDate { get; set; }
        public int _LineNumber { get; set; }
        public string _PhaseDescription { get; set; }
        public string _ProjectLocationDescription { get; set; }
        public string _WBSName { get; set; }
    }
}
