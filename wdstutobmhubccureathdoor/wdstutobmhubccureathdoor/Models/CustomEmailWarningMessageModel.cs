using EA.FileIO.Attributes;
using System.ComponentModel;

namespace wdstutobmhubccureathdoor.Models
{
    public class CustomEmailWarningMessageModel
    {
        [ColumnOrder(0)]
        [DisplayName("Identifier")]
        public string ID { get; set; } = string.Empty;
        [ColumnOrder(1)]
        [DisplayName("Level")]
        public string Level { get; set; } = string.Empty;
        [ColumnOrder(2)]
        [DisplayName("Message")]
        public string Message { get; set; } = string.Empty;
        [ColumnOrder(3)]
        [DisplayName("Fix")]
        public string WhatToDo { get; set; } = string.Empty;

    }
}