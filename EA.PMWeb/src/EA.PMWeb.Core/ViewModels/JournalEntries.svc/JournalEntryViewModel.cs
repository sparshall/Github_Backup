using System;
using System.Collections.Generic;
using System.Text;

namespace EA.PMWeb.Core.ViewModels
{
    public class JournalEntryViewModel
    {
        public string Category { get; set; }
        public string ClientId { get; set; }
        public string CurrencyCode { get; set; }
        public string Description { get; set; }
        public bool IsUseUnit { get; set; }
        public List<JournalEntryDetailViewModel> JournalEntryDetailInfo { get; set; }
        public string ProgramCode { get; set; }
        public string ProjectNumber { get; set; }
        public string RecordNumber { get; set; }
        public string Reference { get; set; }
        public int Revision { get; set; }
        public string Status { get; set; }
        public int SystemId { get; set; }
        public string Type { get; set; }
        public DateTimeOffset? _CreateDate { get; set; }
        public string _CurrencyName { get; set; }
        public string _LastUpdateBy { get; set; }
        public DateTimeOffset? _LastUpdateDate { get; set; }
        public decimal _NetAmount { get; set; }
        public string _ProgramName { get; set; }
        public string _ProjectName { get; set; }
    }
}
