using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("Journals", Schema = BaseFinancial.SCHEMA)]
    public class Journal : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamjournal";

        [JsonProperty("Journal_id")]
        public string JournalId { get; set; }

        [JsonProperty("JournalEntry_id")]
        public string JournalEntryId { get; set; }

        public string JournalEntry { get; set; }

        public string JournalSequenceNumber { get; set; }

        public string Status { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? AccountingDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? TransactionDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? CreationDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? LastUpdateDate { get; set; }

        [JsonProperty("OperationalTransaction_id")]
        public string OperationalTransactionId { get; set; }

        public string OperationalTransactionType { get; set; }

        public string OperationalTransaction { get; set; }

        [JsonProperty("Company_id")]
        public string CompanyId { get; set; }

        public string Company { get; set; }

        public string CurrencyType { get; set; }

        [JsonProperty("LedgerReference_id")]
        public string LedgerReferenceId { get; set; }

        public string LedgerReference { get; set; }

        [JsonProperty("BookCode_id")]
        public string BookCodeId { get; set; }

        public string BookCode { get; set; }

        [JsonProperty("JournalSource_id")]
        public string JournalSourceId { get; set; }

        public string JournalSource { get; set; }

        public BalancingWorktag BalancingWorktag { get; set; }

        public string RecordQuantity { get; set; }

        public string TotalLedgerDebits { get; set; }

        public string TotalLedgerCredits { get; set; }

        public string Memo { get; set; }

        [JsonProperty("ExternalReference_id")]
        public string ExternalReferenceId { get; set; }

        public string LedgerPeriod { get; set; }

        public JournalPerson OriginatedBy { get; set; }

        public IList<JournalPerson> ApprovedBy { get; set; }

        public IList<JournalEntryLineData> JournalEntryLineData { get; set; }

        public string Description { get; set; }

        public string ExpenseReport { get; set; }

        public string ProjectNumber { get; set; }

        public string CostCode { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }
    }
}
