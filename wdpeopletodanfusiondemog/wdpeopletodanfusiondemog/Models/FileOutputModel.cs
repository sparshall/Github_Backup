using EA.FileIO.Attributes;
using System.ComponentModel;

namespace wdpeopletodanfusiondemog.Models
{
    public class FileOutputModel
    {
        [ColumnOrder(1)]
        [DisplayName("Identification")]
        public int ID { get; set; }

        [ColumnOrder(3)]
        [DisplayName("Name")]
        public string City { get; set; } = string.Empty;

        [ColumnOrder(2)]
        [DisplayName("Code")]
        public string Code { get; set; } = string.Empty;
    }
}