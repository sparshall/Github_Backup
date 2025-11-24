using System;
using System.Collections.Generic;

namespace EA.Atrium.Services.Person
{

    /// <summary>
    /// request to assign an account
    /// </summary>
    internal class AssignAccountRequest : BaseRequest
    {
        public string campus_id { get; set; }
        public class Account
        {
            public int account_definition_id { get; set; }
            public int? credit_limit { get; set; }
            public int? amount { get; set; }
            public DateTime? activation_date { get; set; }
            public DateTime? expiration_date { get; set; }

            /// <summary>
            /// only serialize amount if not null; otherwise atrium will create an $0 opening balance transaction
            /// </summary>
            /// <remarks>
            /// See https://www.newtonsoft.com/json/help/html/ConditionalProperties.htm
            /// </remarks>
            public bool ShouldSerializeamount()
            {
                return amount.HasValue;
            }


        }
        public List<Account> accounts { get; set; } = new();
    }
}


