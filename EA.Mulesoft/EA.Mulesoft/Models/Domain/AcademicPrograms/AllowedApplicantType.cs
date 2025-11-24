using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPrograms
{
    [Table("AllowedApplicantTypes", Schema = AcademicProgram.SCHEMA)]
    public class AllowedApplicantType : BaseModel
    {
        [JsonProperty("TenantedStudentApplicantType_id")]
        public string TenantedStudentApplicantTypeId { get; set; }
    }
}
