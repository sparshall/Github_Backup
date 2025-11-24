using System;

namespace EA.Atrium.Services.Person
{

    /// <summary>
    /// request to get a full person
    /// </summary>
    internal class GetFullPersonRequest : BaseRequest
    {
        public string campus_id { get; set; }
        public DateTime start_date { get; set; }
        public string end_date { get; set; }
        public Flags flags { get; set; } = new Flags();

        internal class Flags
        {
            public bool include_person { get; set; }
            public bool include_demographics { get; set; }
            public bool include_contact_info { get; set; }
            public bool include_cards { get; set; }
            public bool include_accounts { get; set; }
            public bool include_tags { get; set; }
            public bool include_labels { get; set; }
            public bool include_transactions { get; set; }
            public bool include_photo { get; set; }
        }

    }
}


