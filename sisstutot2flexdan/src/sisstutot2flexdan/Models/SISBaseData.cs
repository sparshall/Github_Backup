using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sisstutot2flexdan.Models
{
    public class SISBaseData 
    {
        public string year_code { get; set; }
        public int sisId { get; set; }
        public string grad_undergrad { get; set; }
        public string isWashuHousing { get; set; }
        public string isLoftsHousing { get; set; }
        public string complexName { get; set; }
        public string isFreshman { get; set; }
    }
}
