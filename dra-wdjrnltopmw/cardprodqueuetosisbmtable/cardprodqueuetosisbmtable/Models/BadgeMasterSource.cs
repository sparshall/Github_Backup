using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Intrinsics.Arm;

namespace cardprodqueuetosisbmtable.Models
{
    [Table("BadgeMaster", Schema = "dbo")]
    public class BadgeMasterSource
    {
        public int IdentNo { get; set; } 

        [Key]
        public string? CardId { get; set; } = string.Empty; 

        public string? LastName { get; set; } = string.Empty; 
        public string? FirstName { get; set; } = string.Empty;
        public string? Title { get; set; } = string.Empty;
        public string? CardType { get; set; } = string.Empty;
        public string? CardStatus { get; set; } = string.Empty;
        public int? LostCardCode { get; set; }
        public DateTime? LCCChangeDate { get; set; } = null;
        public DateTime? RecordCreateDate { get; set; } = null;
        public DateTime? BatchMaintDate { get; set; } = null;
        public DateTime? OnLineMaintDate { get; set; } = null;
        public string? ChangedBy { get; set; } = string.Empty;
        public DateTime? CardCreateDate { get; set; } = null;
        public DateTime? ExpirationDate { get; set; } = null;
        public string? OriginalStudentId { get; set; } = string.Empty;
        public string? TypeStudent { get; set; } = string.Empty;
        public int? StudentId { get; set; }
        public string? StudentStatus { get; set; } = string.Empty;
        public string? StudentPrimeDiv { get; set; } = string.Empty;
        public string? TypeEmployee { get; set; } = string.Empty;
        public string? EmployeeStatus { get; set; } = string.Empty;
        public string? FacultyStaffDept { get; set; } = string.Empty;
        public string? Affiliation { get; set; } = string.Empty;
        public string? PictureFileName { get; set; } = string.Empty;
        public string? Flag1 { get; set; } = string.Empty;
        public string? Flag2 { get; set; } = string.Empty;
        public string? Flag3 { get; set; } = string.Empty;
        public int? EmpID { get; set; }
        public string? IDonCard { get; set; } = string.Empty;
        public int? LCConCard { get; set; }
        public string? PrimaryRole { get; set; } = string.Empty;
        public string? NationalID { get; set; } = string.Empty;
        public string? BadgeMasterID { get; set; } = string.Empty;
        public string? UsingBMID { get; set; } = string.Empty;
        public DateTime? CardIDChangeDt { get; set; } = null;
        public DateTime? NameChangeDt { get; set; } = null;
        public DateTime? ADISIDChangeDt { get; set; } = null;
        public DateTime? EmpIDChangeDt { get; set; } = null;
        public DateTime? StudentIdChangeDt { get; set; } = null;
        public DateTime? BMSyncDate { get; set; } = null;
        public string? BMSyncStatus { get; set; } = string.Empty;
        public string? BMObsolete { get; set; } = string.Empty;
        public string? BMCardSource { get; set; } = string.Empty;
        public DateTime? IDAChangeDt { get; set; } = null;
        public int? IDAChangeUID { get; set; }
        public int? ADISID { get; set; }
        public string? AltFirstName { get; set; } = string.Empty;
        public string? AltMiddleName { get; set; } = string.Empty;
        public string? ADISRelation { get; set; } = string.Empty;
        public string? MedRecordId { get; set; } = string.Empty;
        public string? BMCardSourceOverride { get; set; } = string.Empty;
        public DateTime? BMCardSourceChangeDt { get; set; } = null;
        public string? EliotFormattedName { get; set; } = string.Empty;
        public DateTime? EliotFormattedNameChangeDt { get; set; } = null;
        public string? Organization { get; set; } = string.Empty;
        public string? Telephone { get; set; } = string.Empty;
        public string? RequestorLastName { get; set; } = string.Empty;
        public string? RequestorFirstName { get; set; } = string.Empty;
        public string? RequestorOrganization { get; set; } = string.Empty;
        public string? RequestorTelephone { get; set; } = string.Empty;
        public string? AccessRequested { get; set; } = string.Empty;
        public DateTime? ExpirationChangeDt { get; set; } = null;
        public DateTime? OrganizationChangeDt { get; set; } = null;
        public string? FirstNamePrefSub { get; set; } = string.Empty;
        public string? FullNameofRecord { get; set; } = string.Empty;
        public string? MedicalBadgeNumber { get; set; } = string.Empty;
        public int? MedicalIssueCount { get; set; } //smallint
        public int? MedicalBadgeEnabled { get; set; } //bit
        public DateTime? MedicalLastChangedDate { get; set; } = null;
        public string? UNCPictureFileName { get; set; } = string.Empty;
        public string? CloudCardDownloadDt { get; set; } = string.Empty;

    }
}


