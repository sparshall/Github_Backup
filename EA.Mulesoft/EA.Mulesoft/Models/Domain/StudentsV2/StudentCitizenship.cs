using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("Citizenship", Schema = StudentV2.SCHEMA)]
    public class Citizenship : BaseModel
    {
        public string CitizenshipStatusCode { get; set; }
        public string CitizenshipStatus { get; set; }
        public string CitizenshipCountry { get; set; }
        public string CitizenshipCountryCode { get; set; }
    }
}
