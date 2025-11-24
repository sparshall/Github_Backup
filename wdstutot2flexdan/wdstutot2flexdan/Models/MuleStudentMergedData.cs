using sisstutot2flexdan.Models.T2;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace sisstutot2flexdan.Models
{
    [Table("MuleStudentMergedData")]
    public class MuleStudentMergedData : T2FlexFileFormat
    {
        public int Id { get; set; }

        public MuleStudentMergedData CreateStudentFromSISandMuleMergedData(MuleStudentMergedData z, T2FlexSISMapping t)
        {
            z.SISID = t.sisId.ToString();
            z.YearCode = t.year_code;
            z.GRADUNDERGRAD = t.grad_undergrad;
            z.ISWASHUHOUSING = t.isWashuHousing;
            z.ISLOFTHOUSING = t.isLoftsHousing;
            z.COMPLEXNAME = t.complexName;
            z.ISFRESHMAN = t.isFreshman;
            return z;
        }
    }
}
