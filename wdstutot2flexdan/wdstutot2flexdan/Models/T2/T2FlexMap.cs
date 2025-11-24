using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace sisstutot2flexdan.Models.T2
{
    [Table("StudentMergedData")]
    public class T2FlexMap : T2FlexMapping
    {
        public int Id { get; set; }
    }
}
