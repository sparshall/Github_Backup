using EA.FileIO.Attributes;
using System.ComponentModel;

namespace cardprodqueuetosisbmtable.Models
{
    public class CustomEmailWarningMessageModel
    {
 
        [ColumnOrder(0)]
        [DisplayName("CardId")]
        public string CardId { get; set; } = string.Empty;

        [ColumnOrder(1)]
        [DisplayName("Message")]
        public string Message { get; set; } = string.Empty;

        [ColumnOrder(2)]
        [DisplayName("Fix")]
        public string WhatToDo { get; set; } = string.Empty;

    }
}