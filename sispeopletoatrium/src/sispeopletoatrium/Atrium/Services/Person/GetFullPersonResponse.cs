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
            public List<Demographic> demographics { get; set; }
            public List<Address> addresses { get; set; }
            public List<Phone> phones { get; set; }
            public List<Email> emails { get; set; }
            public List<Card> cards { get; set; }
            public List<Account> accounts { get; set; }
            public List<Tag> tags { get; set; }
            public List<Label> labels { get; set; }
            public bool photo { get; set; }
        }

        public class Person
        {
            public int id { get; set; }
            public string preferred_name { get; set; }
            public string first_name { get; set; }
            public string middle_init { get; set; }
            public string last_name { get; set; }
            public string identifier { get; set; }
            public int status_id { get; set; }
            public string status { get; set; }
            public string timezone { get; set; }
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
            public string account_type { get; set; }
            public string name { get; set; }
            public string status { get; set; }
            public string currency { get; set; }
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
            public string state { get; set; }
            public string country { get; set; }
            public string address1 { get; set; }
            public string address2 { get; set; }
            public string city { get; set; }
            public int zip { get; set; }
        }

        /// <summary>
        /// card for response
        /// </summary>
        internal class Card
        {
            public int id { get; set; }
            public int card_type_id { get; set; }
            public string type { get; set; }
            public int? mobile_credential_type_id { get; set; }
            public string mobile_credential_type { get; set; }
            public string mobile_platform { get; set; } 
            public string number { get; set; }
            public DateTime? activation_date { get; set; } = null;
            public DateTime? expiration_date { get; set; } = null;
            public int status_id { get; set; }
            public string status { get; set; } = null;
            public string dynamic_barcode { get; set; } = null;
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
            public string type_name { get; set; }
            public string email_address { get; set; }
        }

        /// <summary>
        /// a label
        /// </summary>
        public class Label
        {
            public int id { get; set; }
            public int type { get; set; }
            public string type_name { get; set; }
            public string label_name { get; set; }
        }

    /// <summary>
    /// a phone
    /// </summary>
    public class Phone
        {
            public string type { get; set; }
            public string type_name { get; set; }
            public string number { get; set; }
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


