using EA.FileIO.Attributes;
using System.ComponentModel;

namespace wdstutowusmfusion.Models
{
    public class WarningMessage
    {
        [ColumnOrder(0)]
        public string UniversalID { get; set; } = string.Empty;
        
        [ColumnOrder(1)]
        public string Level { get; set; } = string.Empty;
        
        [ColumnOrder(2)]
        public string Message { get; set; } = string.Empty;
        
        [ColumnOrder(3)]
        public string WhatToDo { get; set; } = string.Empty;

    }
}
