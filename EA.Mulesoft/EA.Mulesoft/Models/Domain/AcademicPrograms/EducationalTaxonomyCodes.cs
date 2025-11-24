using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPrograms
{
    [Table("EducationalTaxonomyCodes", Schema = AcademicProgram.SCHEMA)]
    public class EducationalTaxonomyCodes : BaseModel
    {
        public string EducationalTaxonomyCode { get; set; }
    }
}
