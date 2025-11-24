using EA.Atrium.Model;
using System;
using System.Collections.Generic;

namespace EA.Atrium.Services.Person
{

    /// <summary>
    /// request to get a full person
    /// </summary>
    internal class CreateOrUpdatePersonRequest : BaseRequest
    {
        /// <summary>
        /// use factory
        /// </summary>
        public CreateOrUpdatePersonRequest(int wupeopleId)
        {
            campus_id = wupeopleId.ToString();
        }

        public string campus_id { get; set; }
        public Person person { get; set; } = new Person();
        internal class Person
        {
            public Information information { get; set; } = new Information();
            public List<Label> labels { get; set; } = new List<Label>();
            public List<Demographic> demographics { get; set; } = new List<Demographic>();
            public List<Address> addresses { get; set; } = new List<Address>();
            public List<Card> cards { get; set; } = new List<Card>();
            public List<Email> emails { get; set; } = new List<Email>();
            public List<Phone> phones { get; set; } = new List<Phone>();
            public List<Tag> tags { get; set; } = new List<Tag>();
        }

        /// <summary>
        /// information about the person
        /// </summary>
        public class Information
        {
            public string first_name { get; set; }
            public object middle_init { get; set; }
            public string last_name { get; set; }
            public DateTime? dob { get; set; }
            public DateTime? deactivation_date { get; set; }
            public string preferred_name { get; set; }
            public string prefix { get; set; }
            public string suffix { get; set; }
            public int status { get; set; }
        }

        /// <summary>
        /// address
        /// </summary>
        internal class Address
        {
            public int type { get; set; }
            public string state { get; set; }
            public string country { get; set; }
            public string address1 { get; set; }
            public string address2 { get; set; }
            public string city { get; set; }
            public int zip { get; set; }
        }

        /// <summary>
        /// card for request
        /// </summary>
        internal class Card
        {
            public int type { get; set; }
            public int status { get; set; }
            public string number { get; set; }
            public DateTime? expiration_date { get; set; } = null;
        }

        /// <summary>
        /// demographic
        /// </summary>
        internal class Demographic
        {
            public int demographic { get; set; }
            public int? option { get; set; }
        }

        /// <summary>
        /// email
        /// </summary>
        internal class Email
        {
            public int type { get; set; }
            public string email_address { get; set; }
        }

        /// <summary>
        /// a label
        /// </summary>
        public class Label
        {
            public int? id { get; set; }
            public int type { get; set; }
            public string name { get; set; }

            /// <summary>
            /// only serialize amount if not null;
            /// </summary>
            /// <remarks>
            /// See https://www.newtonsoft.com/json/help/html/ConditionalProperties.htm
            /// </remarks>
            public bool ShouldSerializeid()
            {
                return id.HasValue;
            }
        }

        /// <summary>
        /// a phone
        /// </summary>
        public class Phone
        {
            public int type { get; set; }
            public string number { get; set; }
        }

        /// <summary>
        /// a tag
        /// </summary>
        public class Tag
        {
            public int tag { get; set; }
        }

    }
}


