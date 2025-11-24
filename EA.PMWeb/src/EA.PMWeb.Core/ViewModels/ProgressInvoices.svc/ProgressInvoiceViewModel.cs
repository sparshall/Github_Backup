using System;
using System.Collections.Generic;
using System.Text;

namespace EA.PMWeb.ViewModels.ProgressInvoices.svc
{
    public class ProgressInvoiceViewModel
    {
        public string BillingTerms { get; set; }
        public string Category { get; set; }
        public string ClientId { get; set; }
        public string Comment { get; set; }
        public string Contact { get; set; }
        public string CostPeriod { get; set; }
        public string CurrencyCode { get; set; }
        public string Description { get; set; }
        public DateTimeOffset InvoiceDate { get; set; }
        public DateTimeOffset InvoiceDueDate { get; set; }
        public string InvoiceType { get; set; }
        public bool IsUseUnit { get; set; }
        public bool PaidInFull { get; set; }
        public List<ProgressInvoiceDetailViewModel> ProgressInvoiceDetail { get; set; }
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
        public DateTimeOffset _CreateDate { get; set; }
        public string _CurrencyName { get; set; }
        public decimal _CurrentPaymentDue { get; set; }
        public decimal _EarnedLessRetainage { get; set; }
        public int _InvoiceNumber { get; set; }
        public decimal _Invoiced { get; set; }
        public bool _IsProjectActive { get; set; }
        public bool _IsVoided { get; set; }
        public string _LastUpdateBy { get; set; }
        public DateTimeOffset _LastUpdateDate { get; set; }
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

}
