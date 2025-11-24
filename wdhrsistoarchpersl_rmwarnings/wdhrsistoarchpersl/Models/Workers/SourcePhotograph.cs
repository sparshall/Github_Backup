using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("SourcePhotograph", Schema = Worker.SCHEMA)]
    public class SourcePhotograph : BaseModel
    {
        public string ImageIdentifier { get; set; }

        public string Photo { get; set; }

        public string PhotoType { get; set; }

        public string PhotoUsage { get; set; }

        public string PhotoUsageRelease { get; set; }
    }
}