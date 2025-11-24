using EA.Email.Attributes;
using System.ComponentModel;

namespace sisstutot2flexdan.Models.Error
{
    public class EmailMessageListItem
    {
        [DisplayName("WUID")]
        [ColumnOrder(1)]
        public string WustlEduId { get; set; }

        [DisplayName("StudentID")]
        [ColumnOrder(2)]
        public string StudentID { get; set; }

        [DisplayName("Name")]
        [ColumnOrder(3)]
        public string Name { get; set; }

        [ColumnOrder(4)]
        [DisplayName("Message")]
        public string Error { get; set; }

        [ColumnOrder(5)]
        [DisplayName("SubClass")]
        public string SubClass { get; set; }

        [ColumnOrder(6)]
        [DisplayName("AddressType")]
        public string AddressType { get; set; }
    }
}
