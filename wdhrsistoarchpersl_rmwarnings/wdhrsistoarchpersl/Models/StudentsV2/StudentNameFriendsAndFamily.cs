using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("NameFriendsAndFamily", Schema = StudentV2.SCHEMA)]
    public class StudentNameFriendsAndFamily : BaseModel
    {
        public string Prefix { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string SecondaryLastName { get; set; }
        public string TertiaryLastName { get; set; }
        public string Suffix { get; set; }
        public string AcademicSuffix { get; set; }
        public string HereditarySuffix { get; set; }
        public string HonorarySuffix { get; set; }
        public string ProfessionalSuffix { get; set; }
        public string ReligiousSuffix { get; set; }
        public string RoyalSuffix { get; set; }
        public LocalNameDetail LocalNameDetail { get; set; }
        public string FullNameforSingaporeandMalaysia { get; set; }
    }
}
