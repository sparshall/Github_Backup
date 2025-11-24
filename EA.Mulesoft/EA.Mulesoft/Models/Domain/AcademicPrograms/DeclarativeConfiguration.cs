using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPrograms
{
    [Table("DeclarativeConfigurations", Schema = AcademicProgram.SCHEMA)]
    public class DeclarativeConfiguration : BaseModel
    {
        public bool RequiresDeclaration { get; set; }
        public IList<EligibilityRule> EligibilityRules { get; set; }
    }
}
