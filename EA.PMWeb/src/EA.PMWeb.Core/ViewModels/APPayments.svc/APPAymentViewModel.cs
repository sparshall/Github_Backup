using System;
using System.Collections.Generic;

namespace EA.PMWeb.Core.ViewModels
{
    public class APPaymentViewModel
    {
        public List<APPaymentdetailViewModel> APPaymentDetails { get; set; }
        public bool AppliedInFull { get; set; }
        public string Category { get; set; }
        public string ClientId { get; set; }
        public int CommitmentId { get; set; }
        public string CompanyCode { get; set; }
        public string CostCode { get; set; }
        public string CurrencyCode { get; set; }
        public string Description { get; set; }
        public string ID { get; set; }
        public string InvoiceNumber { get; set; }
        public int LinkedMiscellaneousInvoiceId { get; set; }
        public int LinkedProgressInvoiceId { get; set; }
        public string Notes { get; set; }
        public decimal OpenBalance { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTimeOffset? PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentNumber { get; set; }
        public string Period { get; set; }
        public string ProgramNumber { get; set; }
        public string ProjectNumber { get; set; }
        public string Reference { get; set; }
        public int Revision { get; set; }
        public string Status { get; set; }
        public int SystemId { get; set; }
        public string Type { get; set; }
        public string _Commitment { get; set; }
        public string _CompanyName { get; set; }
        public string _CostCodeDescription { get; set; }
        public DateTimeOffset? _CreateDate { get; set; }
        public string _Currency { get; set; }
        public string _LastUpdateBy { get; set; }
        public DateTimeOffset? _LastUpdateDate { get; set; }
        public string _LinkedMiscellaneousInvoice { get; set; }
        public string _LinkedProgressInvoice { get; set; }
        public string _PaymentBatch { get; set; }
        public string _ProgramName { get; set; }
        public string _ProjectName { get; set; }
    }
}