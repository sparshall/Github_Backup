using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Mail;

namespace wdstutobmhubccureathdoor.Models
{
    [Table("pdht_athletic_team_membership")]

    public class AthleticTeamMembershipModel
    {
        public AthleticTeamMembershipModel() { }

        public AthleticTeamMembershipModel(FileInputModel fileInputModel)
        {
            Student = fileInputModel.Student;

            AcademicRecordStatus = fileInputModel.Academic_Record_Status;

            FirstName = fileInputModel.firstName;

            LastName = fileInputModel.lastName;

            StudentID = fileInputModel.Student_ID;

            EmailAddress = fileInputModel.Email_Address;

            ClassStanding = fileInputModel.Class_Standing;

            Snapshot = fileInputModel.Snapshot;

            AthleticTeamMembershipEvent = fileInputModel.Athletic_Team_Membership_Event;

            AthleticTeam = fileInputModel.Athletic_Team;

            EffectiveMoment = fileInputModel.Effective_Moment;

            AcademicPeriods = fileInputModel.Academic_Periods;

            Active = fileInputModel.Active;

            TeamActive = fileInputModel.Team_Active;

            AthleticStatus = fileInputModel.Athletic_Status;

            NCAACode = fileInputModel.NCAA_Code;

        }

        [Key] public int ID { get; set; }

        public string Student { get; set; } = string.Empty;

        public string AcademicRecordStatus { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string StudentID { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;

        public string ClassStanding { get; set; } = string.Empty;

        public string Snapshot { get; set; } = string.Empty;

        public string AthleticTeamMembershipEvent { get; set; } = string.Empty;

        public string AthleticTeam { get; set; } = string.Empty;

        public string EffectiveMoment { get; set; } = string.Empty;

        public string AcademicPeriods { get; set; } = string.Empty;

        public string Active { get; set; } = string.Empty;

        public string TeamActive { get; set; } = string.Empty;

        public string AthleticStatus { get; set; } = string.Empty;

        public string NCAACode { get; set; } = string.Empty;
    }
}

