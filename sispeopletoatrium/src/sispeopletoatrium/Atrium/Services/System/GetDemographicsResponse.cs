using System.Collections.Generic;

namespace EA.Atrium.Services.System
{
    internal class GetDemographicsResponse : BaseResponse
    {
        public class Demographic
        {
            public int demographic { get; set; }
            public string demographic_name { get; set; }
            public bool deleted { get; set; }
            public List<Option> options { get; set; }
        }

        public class Option
        {
            public int option { get; set; }
            public string option_name { get; set; }
            public bool deleted { get; set; }
        }

        public List<Demographic> data { get; set; }

    }
}


