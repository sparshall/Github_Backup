using EA.FileIO.Attributes;
using System.ComponentModel;

namespace wdhrtobmhubpers.Models
{
    public class CustomEmailWarningMessageModel
    {
        [ColumnOrder(0)]
        [DisplayName("Identifier")]
        public int ID { get; set; }

        [ColumnOrder(1)]
        [DisplayName("WorkerId")]
        public int? WorkerId { get; set; } = null;

        [ColumnOrder(2)]
        [DisplayName("Level")]
        public string Level { get; set; } = string.Empty;

        [ColumnOrder(3)]
        [DisplayName("Message")]
        public string Message { get; set; } = string.Empty;

        [ColumnOrder(4)]
        [DisplayName("Fix")]
        public string WhatToDo { get; set; } = string.Empty;

    }
}