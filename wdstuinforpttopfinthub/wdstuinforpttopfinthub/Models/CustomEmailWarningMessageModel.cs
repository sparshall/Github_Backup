using EA.FileIO.Attributes;
using System.ComponentModel;

namespace wdstuinforpttopfinthub.Models
{
    public class CustomEmailWarningMessageModel
    {
        [ColumnOrder(0)]
        [DisplayName("Identifier")]
        public string ID { get; set; } = string.Empty;

        [ColumnOrder(1)]
        [DisplayName("Message")]
        public string Message { get; set; } = string.Empty;

    }
}