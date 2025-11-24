using EA.Email.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace wdjrnltopmw.Data
{
    public class CustomEmail
    {
        [PropertyIgnore]
        [DisplayName("ID")]
        [ColumnOrder(1)]
        public string ID { get; set; }

        [DisplayName("Message")]
        [ColumnOrder(5)]
        public string Message { get; set; }

        //[DisplayName("Calling Method")]
        //[ColumnOrder(6)]
        //public string CallingClass { get; set; }

        //[DisplayName("Identifier ID")]
        //[ColumnOrder(4)]
        //public string IdentifierID { get; set; }

        [DisplayName("Operational Transaction")]
        [ColumnOrder(3)]
        public string OperationalTransaction { get; set; }

        [PropertyIgnore]
        [DisplayName("Identifier")]
        [ColumnOrder(2)]
        public string Identifier { get; set; }

        [DisplayName("Source")]
        [ColumnOrder(4)]
        public string Source { get; set; }

        [DisplayName("Action")]
        [ColumnOrder(6)]
        public string Action { get; set; }
    }
}
