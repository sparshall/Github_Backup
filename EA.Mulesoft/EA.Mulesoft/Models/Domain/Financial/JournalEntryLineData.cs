using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("JournalEntryLineData", Schema = BaseFinancial.SCHEMA)]
    public class JournalEntryLineData : BaseModel
    {
        public string JournalLineNumber { get; set; }

        public string ExcludeFromSpendReport { get; set; }

        public string LineCompany { get; set; }

        public IList<JournalEntryLineCompany> LineCompanyReference { get; set; }

        public DateTimeOffset? BudgetDate { get; set; }

        public string CurrencyType { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? CurrencyRate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? AmountDebit { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? AmountCredit { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? LedgerAmountDebit { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? LedgerAmountCredit { get; set; }

        public int? Quantity { get; set; }

        public string UnitOfMeasure { get; set; }

        public int? Quantity2 { get; set; }

        public string UnitOfMeasure2 { get; set; }

        public string Memo { get; set; }

        [JsonProperty("ExternalReference_id")]
        public string ExternalReferenceId { get; set; }

        public string LedgerAccount { get; set; }

        [JsonProperty("LedgerAccount_id")]
        public string LedgerAccountId { get; set; }

        [JsonProperty("LedgerAccountParent_id")]
        public string LedgerAccountParentId { get; set; }

        public string LedgerAccountParentType { get; set; }

        public IList<BalancingWorktag> Worktags { get; set; }
    }
}
