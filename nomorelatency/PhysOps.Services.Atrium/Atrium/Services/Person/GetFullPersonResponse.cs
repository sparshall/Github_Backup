using EA.Atrium.Model;
using System;
using System.Collections.Generic;

namespace EA.Atrium.Services.Person
{
    internal class GetFullPersonSuccessResponse : BaseResponse
    {
        public Data data { get; set; }
        internal class Data
        {
            public Person person { get; set; }
            public List<Demographic> demographics { get; set; } = new();
            public List<Address> addresses { get; set; } = new();
            public List<Phone> phones { get; set; } = new();
            public List<Email> emails { get; set; } = new();
            public List<Card> cards { get; set; } = new();
            public List<Account> accounts { get; set; } = new();
            public List<Tag> tags { get; set; } = new();
            public List<Label> labels { get; set; } = new();
            public bool photo { get; set; }
        }

        public class Person
        {
            public int id { get; set; }
            public string preferred_name { get; set; } = string.Empty;
            public string first_name { get; set; } = string.Empty;
            public string middle_init { get; set; } = string.Empty;
            public string last_name { get; set; } = string.Empty;
            public string identifier { get; set; } = string.Empty;
            public int status_id { get; set; }
            public string status { get; set; } = string.Empty;
            public string timezone { get; set; } = string.Empty;
            public DateTime? dob { get; set; }
            public DateTime? deactivation_date { get; set; }
            public object photo_update { get; set; }
            public DateTime? date_of_card_issuance { get; set; }
        }

        /// <summary>
        /// an account
        /// </summary>
        internal class Account
        {
            public int account_id { get; set; }
            public int account_definition_id { get; set; }
            public string account_type { get; set; } = string.Empty;
            public string name { get; set; } = string.Empty;
            public string status { get; set; } = string.Empty;
            public string currency { get; set; } = string.Empty;
            public int? balance { get; set; }
            public int? online_credit_limit { get; set; }
            public int? offline_credit_limit { get; set; }
            public DateTime? activation_date { get; set; }
            public DateTime? expiration_date { get; set; }
            public DateTime? last_used { get; set; }
        }

        /// <summary>
        /// address
        /// </summary>
        internal class Address
        {
            public int type { get; set; }
            public string state { get; set; } = string.Empty;
            public string country { get; set; } = string.Empty;
            public string address1 { get; set; } = string.Empty;
            public string address2 { get; set; } = string.Empty;
            public string city { get; set; } = string.Empty;
            public int zip { get; set; }
        }

        /// <summary>
        /// card for response
        /// </summary>
        internal class Card
        {
            public int id { get; set; }
            public int card_type_id { get; set; }
            public string type { get; set; } = string.Empty;
            public int? mobile_credential_type_id { get; set; }
            public string mobile_credential_type { get; set; } = string.Empty;
            public string mobile_platform { get; set; } = string.Empty;
            public string number { get; set; } = string.Empty;
            public DateTime? activation_date { get; set; } = null;
            public DateTime? expiration_date { get; set; } = null;
            public int status_id { get; set; }
            public string status { get; set; } = string.Empty;
            public string dynamic_barcode { get; set; } = string.Empty;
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
            public string type_name { get; set; } = string.Empty;
            public string email_address { get; set; } = string.Empty;
        }

        /// <summary>
        /// a label
        /// </summary>
        public class Label
        {
            public int id { get; set; }
            public int type { get; set; }
            public string type_name { get; set; } = string.Empty;
            public string label_name { get; set; } = string.Empty;
        }

    /// <summary>
    /// a phone
    /// </summary>
    public class Phone
        {
            public string type { get; set; } = string.Empty;
            public string type_name { get; set; } = string.Empty;
            public string number { get; set; } = string.Empty;
        }

        /// <summary>
        /// a tag
        /// </summary>
        public class Tag
        {
            public int tag_id { get; set; }
        }
    }

    /// <summary>
    /// error response
    /// </summary>
    internal class GetFullPersonErrorResponse : BaseResponse
    {
    }

}


