using System;
using System.Collections.Generic;

namespace EA.Atrium.Services.Person
{

    /// <summary>
    /// request to update an account
    /// </summary>
    internal class UpdateAccountsRequest : BaseRequest
    {
        public string campus_id { get; set; }
        public class Account
        {
            public int account_definition_id { get; set; }
            public int status { get; set; }
            public DateTime? activation_date { get; set; }
            public DateTime? expiration_date { get; set; }
        }
        public List<Account> accounts { get; set; }
    }
}


