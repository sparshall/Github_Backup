using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Mail;

namespace wdstutobmhubccureathdoor.Models
{
    [Table("AthleticTeamMembership")]

    [Keyless]
    public class FileInputModel
    {
        public string Student { get; set; } = string.Empty;

        public string Academic_Record_Status { get; set; } = string.Empty;

        public string firstName { get; set; } = string.Empty;

        public string lastName { get; set; } = string.Empty;

        public string Student_ID { get; set; } = string.Empty;
        public string Email_Address { get; set; } = string.Empty;

        public string Class_Standing { get; set; } = string.Empty;

        public string Snapshot { get; set; } = string.Empty;

        public string Athletic_Team_Membership_Event { get; set; } = string.Empty;

        public string Athletic_Team { get; set; } = string.Empty;

        public string Effective_Moment { get; set; } = string.Empty;

        public string Academic_Periods { get; set; } = string.Empty;

        public string Active { get; set; } = string.Empty;

        public string Team_Active { get; set; } = string.Empty;

        public string Athletic_Status { get; set; } = string.Empty;

        public string NCAA_Code { get; set; } = string.Empty;
    }
}

