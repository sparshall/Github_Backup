using System.Collections.Generic;
using EA.PMWeb.Core.Models.JournalEntries.svc;

namespace EA.PMWeb.Core.ViewModels
{
    public class PMWebJournalEntryResponse
    {
        public List<JournalEntry> JournalEntries { get; set; }
    }
}
