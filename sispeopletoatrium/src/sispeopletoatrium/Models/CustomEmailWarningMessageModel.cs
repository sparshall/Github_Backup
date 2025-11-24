using EA.Email.Attributes;
using System.ComponentModel;

namespace sispeopletoatrium.Models
{
    public class CustomEmailWarningMessageModel
    {
        [ColumnOrder(0)]
        [DisplayName("WuPeopleID")]
        public string WuPeopleID { get; set; } = string.Empty;

        [ColumnOrder(1)]
        [DisplayName("Name")]
        public string PersonName { get; set; } = string.Empty;

        [ColumnOrder(2)]
        [DisplayName("EmployeeID")]
        public string EmployeeID { get; set; } = string.Empty;

        [ColumnOrder(3)]
        [DisplayName("StudentID")]
        public string StudentID { get; set; } = string.Empty;

        [ColumnOrder(4)]
        [DisplayName("Level")]
        public string Level { get; set; } = string.Empty;

        [ColumnOrder(5)]
        [DisplayName("Message")]
        public string Message { get; set; } = string.Empty;

        [ColumnOrder(6)]
        [DisplayName("Fix")]
        public string WhatToDo { get; set; } = string.Empty;

        [ColumnOrder(7)]
        [DisplayName("Multiple Badge List")]
        public string MultipleBadgeList { get; set; } = string.Empty;

    }
}
