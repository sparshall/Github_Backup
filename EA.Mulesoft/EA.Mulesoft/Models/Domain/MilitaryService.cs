using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain
{
    public class MilitaryService : BaseModel
    {
        public string MilitaryServiceStatus { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? MilitaryDischargeDate { get; set; }

        public string MilitaryServiceDischargeType { get; set; }
    }
}
