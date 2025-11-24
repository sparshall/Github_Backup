using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace sisstutot2flexdan.Models.T2
{
    public class T2FlexMapping : T2FlexFileFormat
    {
        [Key]
        public int RowNumber { get; set; }
        public bool ValidRow { get { return ValidationErrors.Count == 0; } set { } }
        [NotMapped]
        public List<string> ValidationErrors { get; set; }
        public string ValidationMessages { get; set; }
        public T2FlexMapping()
        {

        }
    }
}
