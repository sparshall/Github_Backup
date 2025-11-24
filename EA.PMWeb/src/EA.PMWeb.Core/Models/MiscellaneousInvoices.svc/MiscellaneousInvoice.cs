using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace EA.PMWeb.Models.MiscellaneousInvoices.svc
{

    public class MiscellaneousInvoice
    {
        public string BillingTerms { get; set; }
        public string Category { get; set; }
        public string ClientId { get; set; }
        public string CompanyCode { get; set; }
        public string CostPeriod { get; set; }
        public string CurrencyCode { get; set; }
        public string Description { get; set; }
        public DateTimeOffset InvoiceDate { get; set; }
        public DateTimeOffset? InvoiceDueDate { get; set; }
        public List<MiscellaneousInvoiceDetail> MiscInvoiceDetail { get; set; }
        public string MiscInvoiceNumber { get; set; }
        public bool PaidInFull { get; set; }
        public bool PostToNonCommitmentCost { get; set; }
        public string ProgramCode { get; set; }
        public string ProjectNumber { get; set; }
        public string Reference { get; set; }
        public int Revision { get; set; }
        public string Status { get; set; }
        public int SystemId { get; set; }
        public string _CompanyName { get; set; }
        public DateTimeOffset _CreateDate { get; set; }
        public string _CurrencyName { get; set; }
        public decimal _InvoiceAmount { get; set; }
        public bool _IsProjectActive { get; set; }
        public string _LastUpdateBy { get; set; }
        public DateTimeOffset _LastUpdateDate { get; set; }
        public decimal _OpenBalance { get; set; }
        public decimal _PaymentsApplied { get; set; }
        public string _ProgramName { get; set; }
        public string _ProjectName { get; set; }
        public decimal _UnappliedPaymentsAvailable { get; set; }
    }

}
