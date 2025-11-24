using System;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public enum JournalStatus
    {
        CREATED,
        IN_PROGRESS,
        POSTED,
        RESERVED,
        CANCELED
    }

    public sealed class JournalRequestOptions
    {
        [JsonProperty("Acct_date_from")]
        public DateTimeOffset? AccountingDateFrom { get; set; }

        [JsonProperty("Acct_date_through")]
        public DateTimeOffset? AccountingDateTo { get; set; }

        [JsonProperty("Delta_from")]
        public DateTimeOffset? DeltaFrom { get; set; }

        [JsonProperty("Delta_through")]
        public DateTimeOffset? DeltaTo { get; set; }

        [JsonProperty("Book_id")]
        public string BookId { get; set; }

        [JsonProperty("Adjustment_Journal")]
        public bool IsAdjustmentJournal { get; set; } = false;

        [JsonProperty("Intercompany_Journal")]
        public bool IsIntercompanyJournal { get; set; } = false;

        [JsonProperty("Recurring_Journal")]
        public bool IsRecurringJournal { get; set; } = false;

        [JsonProperty("Reversed_Journal")]
        public bool IsReversedJournal { get; set; } = false;

        [JsonProperty("Threshold_Met")]
        public bool IsThresholdMet { get; set; } = false;

        [JsonProperty("JournalEntry_id")]
        public string JournalEntryId { get; set; }

        [JsonProperty("Journal_id")]
        public string JournalId { get; set; }

        [JsonProperty("JournalSource_id")]
        public string JournalSourceId { get; set; }

        [JsonProperty("Journal_Status", NullValueHandling = NullValueHandling.Ignore)]
        public JournalStatus? JournalStatus { get; set; }

        [JsonProperty("LedgerAccount_id")]
        public string LedgerAccountId { get; set; }

        [JsonProperty("Use_RaaS")]
        public bool UseReport { get; set; } = false;

        public string Worktag { get; set; }
    }
}
