using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("EmploymentPosition", Schema = Worker.SCHEMA)]
    public class EmploymentPosition : BaseModel
    {
        [JsonProperty("Position_id")]
        public string PositionId { get; set; }

        public int? PrimaryJobIndicator { get; set; }

        public string EmployeeType { get; set; }

        public string JobCode { get; set; }

        public string JobTitle { get; set; }

        public string JobClassificationGroup { get; set; }

        public string BusinessTitle { get; set; }

        public string JobActiveIndicator { get; set; }

        public string JobStatus { get; set; }

        public string JobBenefitsActiveIndicator { get; set; }

        public string Manager { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? JobEffectiveDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? JobEndDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? ExpectedJobEndDate { get; set; }

        public string BuildingNumber { get; set; }

        public string BuildingName { get; set; }

        public string RoomNumber { get; set; }

        public string FloorNumber { get; set; }

        public IList<Organization> Organization { get; set; }

        public string TimeType { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? JobFTE { get; set; }

        public string PayGroup { get; set; }

        public string TerminationReason { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        [JsonProperty("Annual_Work_Period_Start_Date")]
        public DateTimeOffset? AnnualWorkPeriodStartDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        [JsonProperty("Annual_Work_Period_End_Date")]
        public DateTimeOffset? AnnualWorkPeriodEndDate { get; set; }

        public int? WorkPeriodPercentOfYear { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        [JsonProperty("Disbursement_Plan_Period_Start_Date")]
        public DateTimeOffset? DisbursementPlanPeriodStartDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        [JsonProperty("Disbursement_Plan_Period_End_Date")]
        public DateTimeOffset? DisbursementPlanPeriodEndDate { get; set; }

        public string PayType { get; set; }
        public string CampusAffiliation { get; set; }
        public string SchoolAffiliation { get; set; }
        public string DepartmentOrAdministrativeFunctionalAreaAffiliation { get; set; }
    }
}
