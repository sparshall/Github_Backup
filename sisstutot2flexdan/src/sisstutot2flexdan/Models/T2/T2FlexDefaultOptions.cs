using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sisstutot2flexdan.Models.T2
{
    public class T2FlexDefaultOptions
    {
        public int PAGE_SIZE { get; set; }
        public string T2_Default_SubClassificationGroup { get; set; }

        public string T2_Default_TYPE { get; set; }
        public string T2_Default_ADDRESSTYPE { get; set; }
        public string T2_Default_SECONDARYID { get; set; }
        public string T2_Default_TERTIARYID { get; set; }
        public string T2_Default_ADDRESSSTARTDATE { get; set; }
        public string T2_Default_EMAILADDRESSTYPE { get; set; }
        public string T2_Default_EMAILSTARTDATE { get; set; }
        public string T2_Default_CAMPUS { get; set; }
        public string T2_Default_LOCALADDRESSTYPE { get; set; }
        public string T2_Default_HOMEADDRESSTYPE { get; set; }

        public Dictionary<string, string> ValidCampusLookup { get; set; }
        public Dictionary<string, string> ValidEnrollmentStatusLookup { get; set; }
        public Dictionary<string, string> ValidNameSuffixLookup { get; set; }
        public Dictionary<string, string> ValidStudentTypeLookup { get; set; }
    }
}
