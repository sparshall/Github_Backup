using EA.FileIO.Attributes;
using System.ComponentModel;

namespace persidstocardprod.Models
{
    public class CustomEmailWarningMessageModel
    {
        /// <summary>
        /// the validation generating the warning (e.g. 'Check For Duplicate WUPeopleIDs')
        /// </summary>
        [ColumnOrder(0)]
        [DisplayName("Validation")]
        public string Validation { get; set; } = string.Empty;

        [ColumnOrder(1)]
        [DisplayName("WuPeopleId")]
        public string WuPeopleId { get; set; } = string.Empty;

        [ColumnOrder(2)]
        [DisplayName("StudentId")]
        public string StudentId { get; set; } = string.Empty;

        [ColumnOrder(3)]
        [DisplayName("EmployeeId")]
        public string EmployeeId { get; set; } = string.Empty;

        [ColumnOrder(4)]
        [DisplayName("ADISId")]
        public string AdisId { get; set; } = string.Empty;

        [ColumnOrder(5)]
        [DisplayName("Message")]
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// source of the data (e.g. WUpeople.WUpeople.dbo.wpv_ent_wupeopleid_x_primaryRole_hrId_sisId_adisId )
        /// </summary>
        [ColumnOrder(6)]
        [DisplayName("Source of the Data")]
        public string Source { get; set; } = string.Empty;

        /// <summary>
        /// what to do (e.g. 'eliminate duplicates in the source')
        /// </summary>
        [ColumnOrder(7)]
        [DisplayName("Recommended Fix")]
        public string WhatToDo { get; set; } = string.Empty;

    }
}