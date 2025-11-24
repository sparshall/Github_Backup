using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace persidstocardprod.Models
{
    [Table("bgt_idt_workday_worker_core_stage")]
    public class IdtWorkdayWorkerCoreStage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string Worker_Id { get; set; } = string.Empty;
        public string? Universal_Id { get; set; } = string.Empty;
        public string? Legacy_Employee_Id { get; set; } = string.Empty;
        public string? NamePrefix { get; set; } = string.Empty;
        public string? FirstName { get; set; } = string.Empty;
        public string? PreferredFirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; } = string.Empty;
        public string? LastName { get; set; } = string.Empty;
        public string? NameSuffix { get; set; } = string.Empty;
        public string? ReportingName { get; set; } = string.Empty;
        public string? SSN { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string? WorkerType { get; set; } = string.Empty;
        public string? WorkerStatus { get; set; } = string.Empty;
        public string? WorkerPrimaryPositionType { get; set; } = string.Empty;
        public string? EmployeeType { get; set; } = string.Empty;
        public bool? RetireeIndicator { get; set; }
        public bool? SuppressExchange { get; set; }
        public bool? OptOutTotalDirectoryInfo { get; set; }
        public bool? OptOutEmailVisibleDirectory { get; set; }
        public string? EmailAddress { get; set; } = string.Empty;
        public string? EmailRoutingAddress { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } = string.Empty;
        public string? FaxNumber { get; set; } = string.Empty;
        public string? Campus { get; set; } = string.Empty;
        public string? CampusMailstop { get; set; } = string.Empty;
        public string? ManagerWorkerId { get; set; } = string.Empty;
        public string? SupervisoryOrganizationId { get; set; } = string.Empty;
        public string? SupervisoryOrganizationName { get; set; } = string.Empty;
        public string? JobCode { get; set; } = string.Empty;
        public string? JobStatus { get; set; } = string.Empty; //only null data
        public DateTime? JobEffectiveDate { get; set; }
        public DateTime? JobEndDate { get; set; }
        public string? BusinessTitle { get; set; } = string.Empty;
        public string? JobTitle { get; set; } = string.Empty;
        public string? BuildingNumber { get; set; } = string.Empty;
        public string? BuildingName { get; set; } = string.Empty;
        public string? FloorNumber { get; set; } = string.Empty;
        public string? RoomNumber { get; set; } = string.Empty;
        public string? AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; } = string.Empty;
        public string? AddressLine3 { get; set; } = string.Empty;
        public string? AddressLine4 { get; set; } = string.Empty;
        public string? City { get; set; } = string.Empty;
        public string? StateProvinceCode { get; set; } = string.Empty;
        public string? PostalCode { get; set; } = string.Empty;
        public string? CountryCode { get; set; } = string.Empty;
        public bool? isCurrentEmployee { get; set; } //changed to bit
        public bool? isEmeritus { get; set; } //changed to bit
        public string? CostCenterHierarchyRollup { get; set; } = string.Empty;
        public string? AcademicUnit_ID { get; set; } = string.Empty;
        public string? AppointmentIdentifier { get; set; } = string.Empty;
        public string? TrackType { get; set; } = string.Empty;
        public decimal? TotalFTE { get; set; }
        public bool? isManager { get; set; }
        public string? SupOrgArray { get; set; } = string.Empty;
        public string? Former_ManagerWorkerId { get; set; } = string.Empty;
        public string? Former_CCHRU { get; set; } = string.Empty;
        public string? Former_AU { get; set; } = string.Empty;
        public DateTime? NonCurrentEmployeeDate { get; set; }
        public string? CampusAffiliation { get; set; } = string.Empty;
        public string? SchoolAffiliation { get; set; } = string.Empty;
        public string? DepartmentAffiliation { get; set; } = string.Empty;
    }
}
